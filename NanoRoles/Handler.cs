using Exiled.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Cassie;
using Exiled.Events.EventArgs.Player;
using MEC;
using NanoRoles.CI_Roles;
using NanoRoles.MTF_Roles;
using NanoRoles.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles
{
    public class Handler
    {
        public static int mtfwaves = 0;
        public static bool ishacked = false;
        public void SpawnHandler(SpawnedEventArgs ev)
        {
            if (ev.Reason == Exiled.API.Enums.SpawnReason.RoundStart)
            {
                Random rnd = new Random();
                if (ev.Player.Role.Type == PlayerRoles.RoleTypeId.ClassD)
                {
                    if (rnd.Next(100) > Plugin.dsch)
                    {
                        ClassD defrole = new ClassD();
                        defrole.AddRole(ev.Player);
                        return;
                    }

                    uint[] roleIds = { 2, 3, 4 };

                    List<CustomRole> availableRoles = CustomRole.Registered
                        .Where(role => roleIds.Contains(role.Id))
                        .ToList();

                    if (availableRoles.Count > 0)
                    {
                        CustomRole randomRole = availableRoles[rnd.Next(availableRoles.Count)];
                        randomRole.AddRole(ev.Player);
                    }
                }
                if (ev.Player.Role.Type == PlayerRoles.RoleTypeId.Scientist)
                {
                    if (rnd.Next(100) > Plugin.ssch)
                    {
                        Scientist defrole = new Scientist();
                        defrole.AddRole(ev.Player);
                        return;
                    }

                    uint[] roleIds = { 5, 7, 8, 14, 15 };

                    List<CustomRole> availableRoles = CustomRole.Registered
                        .Where(role => roleIds.Contains(role.Id))
                        .ToList();

                    if (availableRoles.Count > 0)
                    {
                        CustomRole randomRole = availableRoles[rnd.Next(availableRoles.Count)];
                        randomRole.AddRole(ev.Player);
                    }
                }
                if (ev.Player.Role.Type == PlayerRoles.RoleTypeId.FacilityGuard)
                {
                    if (rnd.Next(100) > Plugin.gsch)
                    {
                        SecurityPvt defrole = new SecurityPvt();
                        defrole.AddRole(ev.Player);
                        return;
                    }

                    uint[] roleIds = { 9, 11, 12 };

                    List<CustomRole> availableRoles = CustomRole.Registered
                        .Where(role => roleIds.Contains(role.Id))
                        .ToList();

                    if (availableRoles.Count > 0)
                    {
                        CustomRole randomRole = availableRoles[rnd.Next(availableRoles.Count)];

                        if (!Plugin.cptblock)
                        {
                            SecurityCpt cap = new SecurityCpt();
                            cap.AddRole(ev.Player);
                            Plugin.cptblock = true;
                        }
                        randomRole.AddRole(ev.Player);
                    }
                }
            }
        }
        public void WaveHandler(Exiled.Events.EventArgs.Server.RespawningTeamEventArgs ev)
        {
            ev.IsAllowed = false;
            Timing.CallDelayed(0.1f, () =>
            {
                #region Chaos Insurgency
                if (ev.Wave.Team == PlayerRoles.Team.ChaosInsurgency)
                {
                    int T3 = 1;
                    int T2 = 2;
                    foreach (Player p in ev.Players)
                    {
                        if (T3 > 0)
                        {
                            Gamma tgrole = new Gamma();
                            tgrole.AddRole(p);
                            T3--;
                        }

                        if (T2 > 0 && p.Role.Type != PlayerRoles.RoleTypeId.ChaosRepressor)
                        {
                            Beta tgrole = new Beta();
                            tgrole.AddRole(p);
                            T2--;
                        }

                        if (p.Role.Type != PlayerRoles.RoleTypeId.ChaosRepressor && p.Role.Type != PlayerRoles.RoleTypeId.ChaosMarauder)
                        {
                            Alpha tgrole = new Alpha();
                            tgrole.AddRole(p);
                        }
                    }
                    if (!ishacked)
                    {
                        Exiled.API.Features.Cassie.Clear();
                        Exiled.API.Features.Cassie.MessageTranslated(Plugin.cfg.ChaosCassie, Plugin.cfg.ChaosCassieT);
                    }
                    else
                    {
                        Exiled.API.Features.Cassie.Clear();
                        Exiled.API.Features.Cassie.MessageTranslated(Plugin.cfg.ChaosLikeMTFCassie, Plugin.cfg.ChaosLikeMTFCassieT);
                    }
                }
                #endregion
                #region Mobile Task Forces
                if (ev.Wave.Team == PlayerRoles.Team.FoundationForces)
                {
                    if (mtfwaves == 0)
                    {
                        int T3 = 1;
                        foreach (Player p in ev.Players)
                        {
                            if (T3 > 0)
                            {
                                ReconCom tgrole = new ReconCom();
                                tgrole.AddRole(p);
                                T3--;
                            }
                            if (p.Role.Type != PlayerRoles.RoleTypeId.NtfCaptain)
                            {
                                ReconOper tgrole = new ReconOper();
                                tgrole.AddRole(p);
                            }
                            
                        }
                        Exiled.API.Features.Cassie.Clear();
                        Exiled.API.Features.Cassie.MessageTranslated(Plugin.cfg.ReconCassie, Plugin.cfg.ReconCassieT);
                    }
                    if (mtfwaves > 0)
                    {
                        int T3 = 1;
                        int T2 = 2;
                        foreach (Player p in ev.Players)
                        {
                            if (T3 > 0)
                            {
                                Capt tgrole = new Capt();
                                tgrole.AddRole(p);
                                T3--;
                            }
                            if (T2 > 0 && p.Role.Type != PlayerRoles.RoleTypeId.NtfCaptain)
                            {
                                Srg tgrole = new Srg();
                                tgrole.AddRole(p);
                                T2--;
                            }
                            if (p.Role.Type != PlayerRoles.RoleTypeId.NtfCaptain && p.Role.Type != PlayerRoles.RoleTypeId.NtfSergeant)
                            {
                                Pvt tgrole = new Pvt();
                                tgrole.AddRole(p);
                            }
                        }
                        Exiled.API.Features.Cassie.Clear();
                        Exiled.API.Features.Cassie.MessageTranslated(Plugin.cfg.E11Cassie, Plugin.cfg.E11CassieT);
                    }
                }
                mtfwaves++;
                #endregion
            });
        }
        public void Culler()
        {
            mtfwaves = 0;
            ishacked = false;
        }
    }
}