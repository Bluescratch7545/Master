using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterNMSPC
{
    public class SaveStateSettings
    {
        // Can be 0, 1, 2 or 3
        public int SaveStateMasterType { get; set; } = 0;

        public bool AttackEnemyHPSet { get; set;  } = false;
    }
}
