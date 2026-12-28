"""Compiles the entire Aetherkin compendium/ Bestiary & Herbarium into native Vintage Story 1.22+
in-game Handbook guide pages (`assets/aetherkin/config/handbook/ak-*.json`) and matching VTML
lang entries (`aetherkin:hb-*-title` / `aetherkin:hb-*-text` in `assets/aetherkin/lang/en.json`).

Enforces strict VS 1.22.8 VtmlParser + TranslationService safety:
  - Escapes `<` -> `&lt;`, `>` -> `&gt;`, `{` -> `{{`, `}` -> `}}` (does NOT turn `&` into `&amp;` since VtmlParser leaves `&amp;` literal!)
  - Protects backtick code spans with placeholders before bold/italic transforms so wildcards like `game:tallgrass-*` never mis-nest tags!
  - Validates every compiled VTML string with a strict tag-nesting stack AND C# string.Format brace checker!

Usage:
  python tools/compile_handbook.py
"""
import json
import re
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
COMPENDIUM = REPO / "compendium"
HB_DIR = REPO / "assets" / "aetherkin" / "config" / "handbook"
LANG_PATH = REPO / "assets" / "aetherkin" / "lang" / "en.json"

ALLOWED_TAGS = {"br", "i", "strong", "font", "a", "hk", "hotkey", "icon", "itemstack", "clear", "code", "left", "right", "center", "justify"}
VOID_TAGS = {"br", "clear", "icon", "itemstack"}


def escape_vtml(s: str) -> str:
    # VtmlParser only unescapes &lt;, &gt;, &nbsp; (NOT &amp;!), while Lang.Get runs string.Format on { / }!
    return (
        s.replace("<", "&lt;")
         .replace(">", "&gt;")
         .replace("{", "{{")
         .replace("}", "}}")
    )


def inline_md_to_vtml(line: str) -> str:
    # Strip markdown links [label](url) -> label
    line = re.sub(r"\[([^\]]+)\]\([^)]+\)", r"\1", line)

    # Protect inline code spans FIRST so wildcards (*) inside `...` can NEVER trigger bold/italic!
    code_spans = []

    def _stash_code(m):
        idx = len(code_spans)
        code_spans.append(f'<font color="#9cd6ff">{escape_vtml(m.group(1))}</font>')
        return f"\x00CODE{idx}\x00"

    line = re.sub(r"`([^`]+)`", _stash_code, line)
    line = escape_vtml(line)

    # Bold **...** -> <strong>...</strong>
    line = re.sub(r"\*\*([^*]+)\*\*", r"<strong>\1</strong>", line)
    # Italic *...* -> <i>...</i> (only match non-empty spans not crossing control placeholders)
    line = re.sub(r"(?<!\*)\*([^*\x00]+)\*(?!\*)", r"<i>\1</i>", line)

    # Restore protected code spans
    for idx, html in enumerate(code_spans):
        line = line.replace(f"\x00CODE{idx}\x00", html)
    return line


def validate_vtml_and_braces(key: str, text: str):
    # 1. Strict C# string.Format brace parity check (every { must be {{ and every } must be }})
    i = 0
    n = len(text)
    while i < n:
        ch = text[i]
        if ch == "{":
            if i + 1 < n and text[i + 1] == "{":
                i += 2
                continue
            raise ValueError(f"Unescaped '{{' in {key} at pos {i}: {text[max(0,i-20):i+25]!r}")
        if ch == "}":
            if i + 1 < n and text[i + 1] == "}":
                i += 2
                continue
            raise ValueError(f"Unescaped '}}' in {key} at pos {i}: {text[max(0,i-20):i+25]!r}")
        i += 1

    # 2. Check no stray &amp; literal
    if "&amp;" in text:
        raise ValueError(f"Literal '&amp;' found in {key} (VtmlParser does not unescape &amp;)")

    # 3. Strict stack-based VTML tag validator matching VtmlParser.cs
    stack = []
    for m in re.finditer(r"<(/?)([a-zA-Z]+)(?:\s+[^>]*)?(/?)>", text):
        is_close = m.group(1) == "/"
        tag = m.group(2).lower()
        self_close = m.group(3) == "/"
        if tag not in ALLOWED_TAGS:
            raise ValueError(f"Unsupported VTML tag <{tag}> in {key}")
        if tag in VOID_TAGS or self_close:
            continue
        if not is_close:
            stack.append(tag)
        else:
            if not stack or stack[-1] != tag:
                raise ValueError(f"Mismatched closing tag </{tag}> in {key} at pos {m.start()} (open stack={stack}): {text[max(0,m.start()-30):m.end()+30]!r}")
            stack.pop()
    if stack:
        raise ValueError(f"Unclosed VTML tags {stack} in {key}")


def md_to_vtml(raw: str) -> tuple[str, str]:
    body = raw
    if body.startswith("---"):
        parts = body.split("---", 2)
        if len(parts) == 3:
            body = parts[2].lstrip()

    title = "Aetherkin Field Entry"
    out_lines = []
    in_table = False

    for ln in body.splitlines():
        s = ln.strip()
        if not s:
            if out_lines and out_lines[-1] != "":
                out_lines.append("")
            in_table = False
            continue
        if s == "---":
            continue
        if s.startswith("# "):
            title = re.sub(r"\*+", "", s[2:].strip())
            continue
        if s.startswith("## "):
            hdr = inline_md_to_vtml(s[3:].strip())
            out_lines.append(f'<br><font color="#f5d27a"><strong>{hdr}</strong></font>')
            continue
        if s.startswith("### "):
            hdr = inline_md_to_vtml(s[4:].strip())
            out_lines.append(f'<strong>{hdr}</strong>')
            continue
        if s.startswith("> "):
            q = inline_md_to_vtml(s[2:].strip())
            out_lines.append(f'<i>{q}</i>')
            continue
        if s.startswith("|"):
            cells = [c.strip() for c in s.strip("|").split("|")]
            if all(re.fullmatch(r":?-+:?", c) for c in cells if c):
                continue
            if not in_table:
                in_table = True
                if len(cells) >= 2 and cells[0].lower() in ("field", "family", "species"):
                    continue
            if len(cells) >= 2:
                k = inline_md_to_vtml(cells[0])
                v = inline_md_to_vtml(" — ".join(c for c in cells[1:] if c))
                out_lines.append(f"• {k}: {v}")
            continue
        if s.startswith("- ") or s.startswith("* "):
            out_lines.append(f"• {inline_md_to_vtml(s[2:].strip())}")
            continue
        if re.match(r"^\d+\.\s+", s):
            out_lines.append(inline_md_to_vtml(s))
            continue
        out_lines.append(inline_md_to_vtml(s))

    vtml_parts = []
    for ln in out_lines:
        if ln == "":
            if vtml_parts and vtml_parts[-1] != "<br>":
                vtml_parts.append("<br>")
        else:
            vtml_parts.append(ln + "<br>")
    vtml = "".join(vtml_parts).strip()
    while vtml.startswith("<br>"):
        vtml = vtml[4:]
    while vtml.endswith("<br><br>"):
        vtml = vtml[:-4]
    return title, vtml


def collect_pages():
    pages = []
    core = [
        ("00-index", "Aetherkin Bestiary — Master Registry", COMPENDIUM / "INDEX.md"),
        ("01-world-lore", "Aetherkin — World Lore & Resonance", COMPENDIUM / "WORLD_LORE.md"),
        ("02-society", "Aetherkin — Kin & Craft Integration", COMPENDIUM / "SOCIETY_INTEGRATION.md"),
    ]
    for slug, fallback_title, path in core:
        if path.is_file():
            pages.append((slug, fallback_title, path))

    idx = 10
    for fp in sorted((COMPENDIUM / "fauna").glob("*.md")):
        pages.append((f"{idx:02d}-fauna-{fp.stem}", f"Aetherkin Fauna: {fp.stem}", fp))
        idx += 1

    for fp in sorted((COMPENDIUM / "flora").glob("*.md")):
        pages.append((f"{idx:02d}-flora-{fp.stem}", f"Aetherkin Flora: {fp.stem}", fp))
        idx += 1

    return pages


def main():
    HB_DIR.mkdir(parents=True, exist_ok=True)
    for old in HB_DIR.glob("ak-*.json"):
        old.unlink()

    lang = json.loads(LANG_PATH.read_text(encoding="utf-8-sig"))
    for k in [k for k in lang.keys() if k.startswith("hb-")]:
        del lang[k]

    pages = collect_pages()
    for slug, fallback_title, md_path in pages:
        raw = md_path.read_text(encoding="utf-8-sig")
        parsed_title, vtml = md_to_vtml(raw)
        clean_title = f"Aetherkin: {parsed_title}" if not parsed_title.lower().startswith("aetherkin") else parsed_title
        if len(clean_title) > 96:
            clean_title = clean_title[:93] + "..."

        key_base = f"hb-{slug}"
        validate_vtml_and_braces(f"{key_base}-title", clean_title)
        validate_vtml_and_braces(f"{key_base}-text", vtml)

        lang[f"{key_base}-title"] = clean_title
        lang[f"{key_base}-text"] = vtml

        page_doc = {
            "pageCode": f"aetherkin:{slug}",
            "title": f"aetherkin:{key_base}-title",
            "text": f"aetherkin:{key_base}-text",
            "categoryCode": "guide",
        }
        (HB_DIR / f"ak-{slug}.json").write_text(json.dumps(page_doc, indent=2) + "\n", encoding="utf-8")

    LANG_PATH.write_text(json.dumps(lang, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"HANDBOOK_COMPILED_OK: {len(pages)} native VS Handbook guides (0 VTML/brace errors) -> {HB_DIR}")


if __name__ == "__main__":
    main()
