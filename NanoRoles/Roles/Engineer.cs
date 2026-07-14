using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.Roles
{
    public class Engineer : CustomRoleBase
    {
        public override uint Id { get; set; } = 15;
        public override string Name { get; set; } = "Инженер";
        public override string Description { get; set; } = "1 C";
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardJanitor.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Flashlight.ToString(),
            ItemType.Radio.ToString()
        };

        public override string CustomInfo { get; set; } = "Инженер";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "1";
        public override string Class => "C";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasNameAndSurname;
    }
}
