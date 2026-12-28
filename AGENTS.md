# Working on Aetherkin

Read [WORKFLOW.md](WORKFLOW.md) and [PROJECT-ADAPTER.md](PROJECT-ADAPTER.md) before work and on resume.
Use [Project 78](https://github.com/users/KennyG1990/projects/78) for roadmap drafts, individual bug issues, claims, evidence, and AARs. Pass `--as <agent>` on every `ghboard` command.

- Build target: `dotnet build AetherkinMod.csproj -c Release` (`0` warnings, `0` errors) + `ModDoctor` (`0` findings). Never commit auto-generated `Aetherkin.csproj`.
- Keep each creature/flora entry in its own `compendium/` file following `FAUNA_TEMPLATE.md` / `FLORA_TEMPLATE.md` with dynamic size/weight ranges; sync to the Wiki via `tools/sync_wiki.py`.
- Respect [docs/specs/SOCIETY_SIM_BOUNDARY.md](docs/specs/SOCIETY_SIM_BOUNDARY.md) — never build Society Sim macro-simulation features (multi-season migration planners, village rumor engines, long-term relationship graphs) inside Aetherkin.
- Verify real gameplay in isolated headless VS `1.22.8` worlds (both standalone and co-enabled with Fang & Forge + Kin & Craft) including positive, negative, and save/reload checks before claiming `VERIFIED`.
