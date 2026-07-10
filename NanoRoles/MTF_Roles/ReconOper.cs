using Exiled.API.Enums;
using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.MTF_Roles
{
    public class ReconOper : CustomRoleBase
    {
        public override uint Id { get; set; } = 24;
        public override string Name { get; set; } = "Оперативник РО";
        public override string Description { get; set; } = "2 ?";
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardMTFOperative.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Radio.ToString(),
            ItemType.ArmorCombat.ToString(),
            ItemType.GunFSP9.ToString(),
            ItemType.GrenadeFlash.ToString()
        };
        public override string CustomInfo { get; set; } = "Опер РО";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "2";
        public override string Class => "?";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasCallsign;
        public override string Prefix { get; set; } = "RCN";
        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
        {
            { AmmoType.Nato556, 90 }
        };
    }
}
