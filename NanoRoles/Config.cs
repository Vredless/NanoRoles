using Exiled.API.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles
{
    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public int UniqueClassDChance { get; set; } = 20;
        public int UniqueSciChance { get; set; } = 20;
        public int UniqueGuardChance { get; set; } = 20;
    }
}
