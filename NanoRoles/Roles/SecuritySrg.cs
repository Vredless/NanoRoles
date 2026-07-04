using Exiled.API.Enums;
using NanoRoles.Resources;
using PlayerRoles;
using System.Collections.Generic;

namespace NanoRoles.Roles
{
    public class SecuritySrg : CustomRoleBase
    {
        public override uint Id { get; set; } = 11;
        public override string Name { get; set; } = "Сержант СБ";
        public override string Description { get; set; } = "3 C";
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardGuard.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Radio.ToString(),
            ItemType.ArmorCombat.ToString(),
            ItemType.GunFSP9.ToString(),
            ItemType.Painkillers.ToString(),
            ItemType.GrenadeFlash.ToString()
        };
        public override string CustomInfo { get; set; } = "Сержант СБ";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "3";
        public override string Class => "C";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasCallsign;
        public override string Prefix { get; set; } = "Агент";
        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
        {
            { AmmoType.Nato9, 90 }
        };
    }
}
