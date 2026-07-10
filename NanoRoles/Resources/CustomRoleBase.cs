using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using MEC;
using PlayerRoles;
using System.Collections.Generic;
using System.Text;

namespace NanoRoles.Resources
{
    public abstract class CustomRoleBase : CustomRole
    {
        public abstract string Clearance { get; }
        public abstract string Class { get; }
        public virtual NanoRoleFlag CustomRoleFlags => NanoRoleFlag.None;
        public virtual string Prefix { get; set; } = "";
        public virtual List<uint> Ci_ids { get; set; } = new List<uint>();
        public virtual Dictionary<EffectType,byte> Effects { get; set; } = new Dictionary<EffectType,byte>();

        private static readonly System.Random random = new System.Random();
        public static readonly Dictionary<string, CoroutineHandle> ActiveHudCoroutines = new Dictionary<string, CoroutineHandle>();

        protected override void RoleAdded(Player player)
        {
            base.RoleAdded(player);
            Timing.CallDelayed(0.5f, () =>
            {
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
                        player.DisplayNickname = $"({player.Id}) D-{randnum}";
                        break;

                    case NanoRoleFlag.HasNameAndSurname:
                        string randomFirstName = firstNames[random.Next(firstNames.Length)];
                        string randomLastName = lastNames[random.Next(lastNames.Length)];
                        player.DisplayNickname = $"({player.Id}) {randomFirstName} {randomLastName})";
                        break;

                    case NanoRoleFlag.HasCallsign:
                        string randomCallsign = callsigns[random.Next(callsigns.Length)];
                        player.DisplayNickname = $"({player.Id}) {prefix} {randomCallsign}";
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

                foreach (var effkvp in Effects)
                {
                    player.EnableEffect(effkvp.Key, effkvp.Value);
                }

                StartHud(player, Clearance, Class);
            });
        }

        protected override void RoleRemoved(Player player)
        {
            player.DisplayNickname = null;
            player.CustomInfo = null;
            StopHud(player);
            base.RoleRemoved(player);
        }

        #region HUD

        public void StartHud(Player player, string clearance, string pcls)
        {
            StopHud(player);

            CoroutineHandle handle = Timing.RunCoroutine(HudCoroutine(player, clearance, pcls));
            ActiveHudCoroutines[player.UserId] = handle;
        }

        public static void StopHud(Player player)
        {
            if (player == null) return;

            if (ActiveHudCoroutines.TryGetValue(player.UserId, out CoroutineHandle handle))
            {
                Timing.KillCoroutines(handle);
                ActiveHudCoroutines.Remove(player.UserId);
            }
        }

        private IEnumerator<float> HudCoroutine(Player player, string clearance, string pcls)
        {
            while (player != null && player.IsConnected && player.IsAlive)
            {
                player.ShowHint($"<align=left><voffset=-21em><size=24><b>           <i>{player.DisplayNickname}</i> ({clearance}|{pcls})</b></size></voffset></align>", 2.1f);

                yield return Timing.WaitForSeconds(2f);
            }

            if (player != null)
            {
                ActiveHudCoroutines.Remove(player.UserId);
            }
        }

        #endregion
    }
}
