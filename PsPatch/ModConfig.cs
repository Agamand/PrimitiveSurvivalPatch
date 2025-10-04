using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsPatch
{
    class ModConfig
    {
        public static ModConfig Loaded { get; set; } = new ModConfig();
        public float WormEscapeDamagePercentPerSeconds { get; set; } = 0.01f;
        public float WormTempDamagePercentPerSeconds { get; set; } = 0.1f;
        public float WormHP { get; set; } = 100;
        public float WormMinTemp  { get; set; } = 0;
        public float WormMaxTemp  { get; set; } = 35;
        public float WormTickTimer { get; set; } = 5; // in seconds
        public float WormBonusNutPerSeconds { get; set; } = 0.1f; // 0.1 nut bonus per seconds
        public float WormEscapeChance { get; set; } = 0.2f; // 20% chance
    }
}
