using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.Roles
{
    public class SenSci : CustomRoleBase
    {
        public override uint Id { get; set; } = 7;
        public override string Name { get; set; } = "Ст. Н.С.";
        public override string Description { get; set; } = "3 C";
        public override RoleTypeId BaseRole { get; } = RoleTypeId.Scientist;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardResearchCoordinator.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Radio.ToString()
        };

        public override string CustomInfo { get; set; } = "<color=white>Ст. Научный сотрудник</color>";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "3";
        public override string Class => "C";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasNameAndSurname;
    }
}
