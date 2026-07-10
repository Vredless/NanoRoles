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
    public class SecurityLeut : CustomRoleBase
    {
        public override uint Id { get; set; } = 12;
        public override string Name { get; set; } = "Лейтенант СБ";
        public override string Description { get; set; } = "3 C";
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardMTFPrivate.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Painkillers.ToString(),
            ItemType.Radio.ToString(),
            ItemType.ArmorCombat.ToString(),
            ItemType.GunCrossvec.ToString(),
            ItemType.GrenadeFlash.ToString()
        };
        public override List<uint> Ci_ids { get; set; } = new List<uint>()
        {
            1 // GBS-32
        };
        public override string CustomInfo { get; set; } = "Лейтенант СБ";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "3";
        public override string Class => "C";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasCallsign;
        public override string Prefix { get; set; } = "Офицер";
        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
        {
            { AmmoType.Nato9, 90 }
        };
    }
}
