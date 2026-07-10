using Exiled.API.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles
{
    public class Config : IConfig
    {
        [Description("BASIC CFGs")]
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        [Description("VANILLA ROLES OVERRIDE CHANCE")]
        public int UniqueClassDChance { get; set; } = 20;
        public int UniqueSciChance { get; set; } = 20;
        public int UniqueGuardChance { get; set; } = 20;
    }
}
