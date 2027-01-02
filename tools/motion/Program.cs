using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Aetherkin.Motion
{
    /// <summary>Usage: Motion [repository root] [flight | gale | fight | places | water | rest | orders | rides | plants | air | config | species bone first-frame last-frame]. Exit code 1 when a check fails.</summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            string game = Environment.GetEnvironmentVariable("VINTAGE_STORY")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vintagestory");
            AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
            {
                string file = new AssemblyName(e.Name).Name + ".dll";
                foreach (var dir in new[] { game, Path.Combine(game, "Lib"), Path.Combine(game, "Mods") })
                {
                    string p = Path.Combine(dir, file);
                    if (File.Exists(p)) return Assembly.LoadFrom(p);
                }
                return null;
            };
            return Run(args.FirstOrDefault() ?? Directory.GetCurrentDirectory(), args.Skip(1).ToArray());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Run(string root, string[] trace)
        {
            if (trace.Length == 1 && trace[0] == "flight") return Checks.Flying(root);
            if (trace.Length == 1 && trace[0] == "rest") return Checks.Rests(root);
            if (trace.Length == 1 && trace[0] == "orders") return Checks.Reporting(root);
            if (trace.Length == 1 && trace[0] == "plants") return Plants.Run(root, Environment.GetEnvironmentVariable("VINTAGE_STORY") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vintagestory"));
            if (trace.Length == 1 && trace[0] == "rides") return Checks.Riding(root);
            if (trace.Length == 1 && trace[0] == "gale") return Checks.Gales(root);
            if (trace.Length == 1 && trace[0] == "air") return Air.Run();
            if (trace.Length == 1 && trace[0] == "config") return Checks.ConfigAndCombat(root);
            if (trace.Length == 1 && trace[0] == "water") return Checks.Swimming(root);
            if (trace.Length == 1 && trace[0] == "places") return Checks.Placing(root);
            if (trace.Length == 1 && trace[0] == "fight") return Checks.Fighting(root);
            if (trace.Length < 4) return Checks.All(root);
            Checks.Trace(root, trace[0], trace[1], int.Parse(trace[2]), int.Parse(trace[3]));
            return 0;
        }
    }
}
