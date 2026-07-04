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
    public class Recruit : CustomRoleBase
    {
        public override uint Id { get; set; } = 9;
        public override string Name { get; set; } = "Рекрут СБ";
        public override string Description { get; set; } = "2 C";
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardZoneManager.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Radio.ToString(),
            ItemType.ArmorLight.ToString()
        };
        public override List<uint> Ci_ids { get; set; } = new List<uint>()
        {
            1 // GBS-32
        };
        public override string CustomInfo { get; set; } = "Рекрут СБ";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "2";
        public override string Class => "C";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasCallsign;
        public override string Prefix { get; set; } = "Агент";
        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
        { 
            { AmmoType.Nato9, 10 }
        };
    }
}
