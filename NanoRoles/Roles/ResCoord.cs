using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.Roles
{
    public class ResCoord : CustomRoleBase
    {
        public override uint Id { get; set; } = 8;
        public override string Name { get; set; } = "Научный руководитель.";
        public override string Description { get; set; } = "4 B";
        public override RoleTypeId BaseRole { get; } = RoleTypeId.Scientist;
        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.KeycardResearchCoordinator.ToString(),
            ItemType.Medkit.ToString(),
            ItemType.Radio.ToString(),
            ItemType.GunCOM15.ToString()
        };

        public override string CustomInfo { get; set; } = "<color=yellow>Научный руководитель</color>";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "4";
        public override string Class => "B";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.HasNameAndSurname;
    }
}
