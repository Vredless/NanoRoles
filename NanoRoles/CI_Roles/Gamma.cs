using Exiled.API.Enums;
using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.CI_Roles
{
    public class Gamma : CustomRoleBase
    {
        public override uint Id { get; set; } = 29;
        public override string Name { get; set; } = "Гамма";
        public override string Description { get; set; } = "? ?";
        public override RoleTypeId Role { get; set; } = RoleTypeId.ChaosRepressor;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardChaosInsurgency.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Adrenaline.ToString(),
            ItemType.ArmorHeavy.ToString(),
            ItemType.GunLogicer.ToString(),
            ItemType.GrenadeHE.ToString()
        };
        public override string CustomInfo { get; set; } = "Гамма";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "?";
        public override string Class => "?";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasCallsign;
        public override string Prefix { get; set; } = "Y -";
        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
        {
            { AmmoType.Nato762, 150 }
        };
    }
}
