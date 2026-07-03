using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.Roles
{
    public class ClassD : CustomRoleBase
    {
        public override uint Id { get; set; } = 1;
        public override string Name { get; set; } = "Класс D";
        public override string Description { get; set; } = "0 D";
        public override RoleTypeId BaseRole { get; } = RoleTypeId.ClassD;
        public override List<string> Inventory { get; set; } = new List<string>();
        public override string CustomInfo { get; set; } = "<color=white>Стандартный</color>";
        public override int MaxHealth { get; set; } = 100;
        public override string Clearance => "0";
        public override string Class => "D";
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.D;
    }
}
