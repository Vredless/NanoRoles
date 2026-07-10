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
    public class ReconCom : CustomRoleBase
    {
        public override uint Id { get; set; } = 23;
        public override string Name { get; set; } = "Командир РО";
        public override string Description { get; set; } = "3 ?";
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardMTFCaptain.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Radio.ToString(),
            ItemType.ArmorHeavy.ToString(),
            ItemType.GunE11SR.ToString(),
            ItemType.GrenadeHE.ToString()
        };
        public override string CustomInfo { get; set; } = "Командир РО";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "3";
        public override string Class => "?";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasCallsign;
        public override string Prefix { get; set; } = "RCN";
        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
        {
            { AmmoType.Nato556, 90 }
        };
    }
}
