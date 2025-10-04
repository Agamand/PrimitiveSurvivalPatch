using HarmonyLib;
using PrimitiveSurvival.ModSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

namespace PsPatch
{

    //Disable PrimitiveSurvival worm gametick logic
    [HarmonyPatch(typeof(EntityEarthworm))]
    public static class EntityEarthwormPatch
    {
        [HarmonyReversePatch]
        [HarmonyPatch(typeof(EntityAgent), nameof(EntityAgent.OnGameTick))]
        [MethodImpl(MethodImplOptions.NoInlining)]
        static void BaseMethodOnGameTick(EntityAgent instance,float dt) {}

        [HarmonyPrefix]
        [HarmonyPatch("OnGameTick")]
        static bool OnGameTickFix(EntityEarthworm __instance, float dt)
        {
            BaseMethodOnGameTick(__instance,dt);
            return false;
        }

    }
}
