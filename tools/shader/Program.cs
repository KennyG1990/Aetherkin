using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Aetherkin;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

/// <summary>
/// Usage: Shader [folder of another mod's assets/game]. Puts the game's vertex shaders together as the game does, with the lines for moving
/// water in them, and has the driver translate them: with and without the buffers of newer cards, with movement on and off. A mistake there
/// would take away the whole picture, so it is looked for here. Exit code 1 when one of them is refused.
/// </summary>
static class Program
{
    static int Main(string[] args)
    {
        string game = Environment.GetEnvironmentVariable("VINTAGE_STORY") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vintagestory");
        var parts = new Dictionary<string, string>();
        foreach (string from in new[] { Path.Combine(game, "assets", "game") }.Concat(args)) foreach (string kind in new[] { "shaderincludes", "shaders" })
            if (Directory.Exists(Path.Combine(from, kind))) foreach (string f in Directory.GetFiles(Path.Combine(from, kind))) parts[Path.GetFileName(f)] = File.ReadAllText(f);
        const string warp = "vertexwarp.vsh"; string own = parts[warp], with = AetherFlow.Into(own); if (with == null) { Console.WriteLine("FAIL: the lines do not fit into " + warp); return 1; }
        // As WeatherWerks changes the same file
        string turned = with.Replace("uniform float windSpeed;", "uniform float windSpeed;\nuniform vec2 weatherLean = vec2(1.0, 0.0);").Replace("worldPos.x += bend + strength *", "worldPos.xz += bend * weatherLean; worldPos.x += strength *");

        using var window = new NativeWindow(new NativeWindowSettings { ClientSize = new Vector2i(64, 64), StartVisible = false, StartFocused = false, API = ContextAPI.OpenGL, APIVersion = new Version(4, 3), Profile = ContextProfile.Core });
        Console.WriteLine($"{GL.GetString(StringName.Renderer)}, {GL.GetString(StringName.Version)}");
        int good = 0, bad = 0; var users = parts.Where(p => p.Key.EndsWith(".vsh") && p.Key != warp && p.Value.Contains("#include " + warp)).Select(p => p.Key).OrderBy(n => n).ToList();
        foreach (string name in users) foreach (int buffers in new[] { 0, 1 }) foreach (int waves in new[] { 1, 0 })
        {
            if (buffers == 1 && !parts[name].Contains("USESSBO")) continue;
            string Fault(string text) { parts[warp] = text; return Translate(Whole(parts[name], buffers, waves, parts)); }
            // What the driver refuses already without the lines says nothing about them
            if (Fault(own) is { } before) { Console.WriteLine($"  not counted: {name}, buffers {buffers}: refused without the lines too, {before.Split('\n')[0].Trim()}"); continue; }
            foreach (var (what, text) in new[] { ("", with), (" with WeatherWerks", turned) }) if (Fault(text) is { } fault) { bad++; Console.WriteLine($"  FAIL: {name}{what}, buffers {buffers}, movement {waves}: {fault}"); } else good++;
        }
        bool main = users.Contains("chunkopaque.vsh") && good >= 20; string broken = Translate(Whole(parts["chunkopaque.vsh"], 0, 1, new(parts) { [warp] = with.Replace("vec2 go =", "vec3 go =") }));
        if (broken == null) { bad++; Console.WriteLine("  FAIL: a mistake that was put in on purpose is not found"); }
        Console.WriteLine($"{(bad == 0 && main ? "PASS" : "FAIL")}: {good} translated, {bad} refused, {users.Count} shaders of the game move something"); return bad == 0 && main ? 0 : 1;
    }

    static string Whole(string code, int buffers, int waves, Dictionary<string, string> parts)
    {
        var seen = new HashSet<string>();
        string Put(string t) => Regex.Replace(t, @"^#include\s+(.*)", m => { string n = m.Groups[1].Value.Trim().ToLowerInvariant(); return !seen.Add(n) ? "" : parts.TryGetValue(n, out string p) ? Put(p) : "#error no " + n; }, RegexOptions.Multiline);
        code = Put(code); if (buffers > 0) code = Regex.Replace(code, @"#version\s+330\s+core", "#version 430 core");
        string head = $"#define USESSBO {buffers}\n#define WAVINGSTUFF {waves}\n#define FOAMEFFECT 1\n#define SSAOLEVEL 1\n#define NORMALVIEW 0\n#define SHADOWQUALITY 2\n#define DYNLIGHTS 8\n#define MAXANIMATEDELEMENTS 46\n#define MINBRIGHT 0\n#define GODRAYS 1\n#define SHINYEFFECT 1\n#define BLOOM 1\n#define USEOIT 1\n#define FXAA 1\n";
        var first = Regex.Match(code, @"^\s*#version[^\n]*\n"); return first.Success ? code.Insert(first.Length, head) : "#version 330 core\n" + head + code;
    }

    static string Translate(string code)
    {
        int s = GL.CreateShader(ShaderType.VertexShader); GL.ShaderSource(s, code); GL.CompileShader(s); GL.GetShader(s, ShaderParameter.CompileStatus, out int good); string says = GL.GetShaderInfoLog(s); GL.DeleteShader(s); return good != 0 ? null : says == "" ? "refused" : says;
    }
}
