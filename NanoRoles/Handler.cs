using Exiled.Events.EventArgs.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NanoRoles
{
    public class Handler
    {
        public void SpawnHandler(SpawnedEventArgs ev)
        {
            if (ev.Reason == Exiled.API.Enums.SpawnReason.RoundStart)
            {
                if (ev.Player.Role.Type == PlayerRoles.RoleTypeId.ClassD)
                {
                    Random rnd = new Random();
                }
            }
        }
    }
}
