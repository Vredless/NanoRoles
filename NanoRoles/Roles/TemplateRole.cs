using NanoRoles.Resources;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles.Roles
{
    public class TemplateRole : CustomRoleBase
    {
        public override uint Id { get; set; } = 4; // ci g {Id} - ci g 4
        public override string Name { get; set; } = "Бунтарь"; // ci l r >> Бунтарь - 0 D
        public override string Description { get; set; } = "0 D";

        public override RoleTypeId BaseRole { get; } = RoleTypeId.ClassD; // Role: ClassD

        public override List<string> Inventory { get; set; } = new List<string>()
        {
            ItemType.GunCOM15.ToString() // Or just "GunCOM15"
        };

        public override string CustomInfo { get; set; } = "<color=red>Бунтарь</color>"; // Will be shown to the player who will rotate his camera to owner of this role. I guess...
        public override int MaxHealth { get; set; } = 120; // Sets maximal value of health
        public override string Clearance => "0"; // Nanoranker's hud important field. It is also can be modified by Unity RTT v1.0 (Even <rotate>) (Maybe) (Yeah) (Bruh) (Why I'm still writing it?)
        public override string Class => "D"; // {HP BAR} {NICKNAME} | УД: 0 | Класс персонала: D | Id: {PlayerId}
        public override NanoRoleFlag CustomRoleFlags => NanoRoleFlag.D; // Just get ur fackinh ass up to the CustomRoleBase.cs and read all there, moron :P
    }
}
