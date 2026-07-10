using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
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
    }
}
