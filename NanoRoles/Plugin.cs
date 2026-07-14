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
        public override string Name => "NanoCore | Roles | v1";
        public override string Author => "Vredless";
        public override Version Version => new Version(1,0,0);
        // -
        public static readonly HashSet<int> UsedDNumbers = new HashSet<int>();
        public static Config cfg = new Config();
        public static int dsch = cfg.UniqueClassDChance;
        public static int ssch = cfg.UniqueSciChance;
        public static int gsch = cfg.UniqueGuardChance;
        public static bool cptblock = false;
        // -
        public override void OnEnabled()
        {
            Handler h = new Handler();
            Exiled.CustomRoles.API.Features.CustomRole.RegisterRoles(false);
            Exiled.Events.Handlers.Player.Spawned += h.SpawnHandler;
            Exiled.Events.Handlers.Server.RespawnedTeam += h.WaveHandler;
            Exiled.Events.Handlers.Server.RoundStarted += h.Culler;
            Exiled.Events.Handlers.Cassie.SendingCassieMessage += h.CassieHandler;
            base.OnEnabled();
        }
        public override void OnDisabled()
        {
            Handler h = null;
            Exiled.CustomRoles.API.Features.CustomRole.UnregisterRoles();
            Exiled.Events.Handlers.Player.Spawned -= h.SpawnHandler;
            Exiled.Events.Handlers.Server.RespawnedTeam -= h.WaveHandler;
            Exiled.Events.Handlers.Server.RoundStarted -= h.Culler;
            Exiled.Events.Handlers.Cassie.SendingCassieMessage -= h.CassieHandler;
            base.OnDisabled();
        }
    }
}
