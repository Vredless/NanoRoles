using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.CustomItems;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace NanoRoles.Resources
{
    public abstract class CustomRoleBase : CustomRole
    {
        public abstract RoleTypeId BaseRole { get; }
        public abstract string Clearance { get; }
        public abstract string Class { get; }
        public virtual NanoRoleFlag CustomRoleFlags => NanoRoleFlag.None;
        public virtual string Prefix { get; set; } = "";
        public virtual List<uint> Ci_ids { get; set; } = new List<uint>();
        // 1 - D-number 2 - Has Name/Surname 3 - Has callsign.

        private static readonly System.Random random = new System.Random();

        protected override void RoleAdded(Player player)
        {
            // Hud

            string[] firstNames = { "John", "Mary", "David", "Emma", "James", "Sarah" };
            string[] lastNames = { "Smith", "Johnson", "Williams", "Brown", "Jones", "Miller" };
            string[] callsigns = { "Thunderbolt", "Chrome", "Arrow", "Spartanian", "Seal" };
            string prefix = Prefix;

            switch (CustomRoleFlags)
            {
                case NanoRoleFlag.D:
                    int randnum;

                    do
                    {
                        randnum = random.Next(1000, 10000);
                    }
                    while (Plugin.UsedDNumbers.Contains(randnum));

                    Plugin.UsedDNumbers.Add(randnum);
                    player.DisplayNickname = $"D-{randnum}";
                    break;

                case NanoRoleFlag.HasNameAndSurname:
                    string randomFirstName = firstNames[random.Next(firstNames.Length)];
                    string randomLastName = lastNames[random.Next(lastNames.Length)];
                    player.DisplayNickname = $"{randomFirstName} {randomLastName}";
                    break;

                case NanoRoleFlag.HasCallsign:
                    string randomCallsign = callsigns[random.Next(callsigns.Length)];
                    player.DisplayNickname = $"{prefix}{randomCallsign}";
                    break;

                default:
                    // Ничего не меняем (None)
                    break;
            }

            foreach (uint ci_id in Ci_ids)
            {
                CustomItem item = CustomItem.Get(ci_id);

                if (item != null)
                {
                    item.Give(player);
                }
            }

            base.RoleAdded(player);
        }

        protected override void RoleRemoved(Player player)
        {
            // -hud
            player.DisplayNickname = null;
            base.RoleRemoved(player);
        }
    }
}
