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
    public class Nu7SquadCom : CustomRoleBase
    {
        public override uint Id { get; set; } = 25;
        public override string Name { get; set; } = "Капитан МОГ NU-7";
        public override string Description { get; set; } = "4 ?";
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardMTFCaptain.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Adrenaline.ToString(),
            ItemType.Radio.ToString(),
            ItemType.ArmorHeavy.ToString(),
            ItemType.GunFRMG0.ToString(),
            ItemType.GrenadeHE.ToString()
        };
        public override List<uint> Ci_ids { get; set; } = new List<uint>()
        {
            4 // FR-SR
        };
        public override string CustomInfo { get; set; } = "Капитан NU-7";
        public override int MaxHealth { get; set; } = 150;
        public override string Clearance => "4";
        public override string Class => "?";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasCallsign;
        public override string Prefix { get; set; } = "NU-7-CPT";
        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
        {
            { AmmoType.Nato556, 150 },
            { AmmoType.Nato9, 30}
        };
        public override Dictionary<EffectType, byte> Effects { get; set; } = new Dictionary<EffectType, byte>()
        {
            { EffectType.Scp1853, 2 }
        };
    }
}
