using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.Roles
{
    public class Scientist : CustomRoleBase
    {
        public override uint Id { get; set; } = 6;
        public override string Name { get; set; } = "Научный сотрудник";
        public override string Description { get; set; } = "2 C";
        public override RoleTypeId BaseRole { get; } = RoleTypeId.Scientist;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardScientist.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Radio.ToString()
        };

        public override string CustomInfo { get; set; } = "<color=yellow>Научный сотрудник</color>";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "2";
        public override string Class => "C";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasNameAndSurname;
    }
}
