using Exiled.API.Enums;
using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.Roles
{
    public class SecurityCpt : CustomRoleBase
    {
        public override uint Id { get; set; } = 13;
        public override string Name { get; set; } = "Лейтенант СБ";
        public override string Description { get; set; } = "4 B";
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardMTFOperative.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Adrenaline.ToString(),
            ItemType.Radio.ToString(),
            ItemType.ArmorHeavy.ToString(),
            ItemType.GunE11SR.ToString(),
            ItemType.GrenadeFlash.ToString()
        };
        public override List<uint> Ci_ids { get; set; } = new List<uint>()
        {
            1 // GBS-32
        };
        public override string CustomInfo { get; set; } = "Лейтенант СБ";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "4";
        public override string Class => "B";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasCallsign;
        public override string Prefix { get; set; } = "Агент";
        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
        {
            { AmmoType.Nato556, 90 }
        };
    }
}
