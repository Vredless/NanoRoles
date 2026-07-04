using Exiled.API.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles
{
    public class Plugin : Plugin<Config>
    {
        public override string Name => "NanoCore | Roles | Pre";
        public override string Author => "Vredless";
        public override Version Version => new Version(1,0,0);
        // -
        public static readonly HashSet<int> UsedDNumbers = new HashSet<int>();
        public static Config cfg = new Config();
        public static int dsch = cfg.UniqueClassDChance;
        public static int ssch = cfg.UniqueSciChance;
        public static int gsch = cfg.UniqueGuardChance;
        // -
        public override void OnEnabled()
        {
            Exiled.CustomRoles.API.Features.CustomRole.RegisterRoles(false);
            base.OnEnabled();
        }
        public override void OnDisabled()
        {
            Exiled.CustomRoles.API.Features.CustomRole.UnregisterRoles();
            base.OnDisabled();
        }
    }
}
