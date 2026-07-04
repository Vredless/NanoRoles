using Exiled.API.Features;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using MEC;
using PlayerRoles;
using System.Collections.Generic;

namespace NanoRoles.Resources
{
    public abstract class CustomRoleBase : CustomRole
    {
        public abstract string Clearance { get; }
        public abstract string Class { get; }
        public virtual NanoRoleFlag CustomRoleFlags => NanoRoleFlag.None;
        public virtual string Prefix { get; set; } = "";
        public virtual List<uint> Ci_ids { get; set; } = new List<uint>();

        private static readonly System.Random random = new System.Random();

        protected override void RoleAdded(Player player)
        {
            base.RoleAdded(player);
            Timing.CallDelayed(0.5f, () =>
            {
                // + Hud
                if (player == null) return;
                string[] firstNames = { "Матвей", "Артём", "Алексей", "Александр", "Тимофей", "Дмитрий", "Руслан", "Виктор", "Денис" };
                string[] lastNames = { "Шмидт", "Немцев", "Волков", "Столяров", "Краев", "Караванов", "Разумов", "Каштанов", "Кудрев" };
                string[] callsigns = { "Never", "Noise", "Ark", "Spartanian", "Seal", "Storm", "Rubicon", "Ambush", "Defender" };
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
                        player.DisplayNickname = $"{prefix} {randomCallsign}";
                        break;

                    default:
                        break;
                }

                foreach (uint ci_id in Ci_ids)
                {
                    if (CustomItem.TryGet(ci_id, out CustomItem item))
                    {
                        item.Give(player);
                    }
                    else
                    {
                        Log.Warn($"[CustomRoleBase] Не удалось найти CustomItem с ID: {ci_id}");
                    }
                }
            });
        }

        protected override void RoleRemoved(Player player)
        {
            player.DisplayNickname = null;
            player.CustomInfo = null;
            base.RoleRemoved(player);
        }
    }
}
