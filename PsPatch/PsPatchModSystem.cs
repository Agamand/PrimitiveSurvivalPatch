using HarmonyLib;
using PrimitiveSurvival;
using PrimitiveSurvival.ModSystem;
using System;
using System.Reflection;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace PsPatch;



public class PsPatchModSystem : ModSystem
{
    private static Harmony harmony;
    private string configId = "ps.patch.v1";
    public override void Start(ICoreAPI api)
    {
        base.Start(api);
        api.RegisterEntityBehaviorClass(WormNutGeneratorEntityBehavior.BehaviorName, typeof(WormNutGeneratorEntityBehavior));
        api.RegisterEntityBehaviorClass(WormEscapeEntityBehavior.BehaviorName, typeof(WormEscapeEntityBehavior));
        if (harmony is null)
        {
            harmony = new Harmony("ps.patch");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }

    public override void Dispose()
    {
        harmony.UnpatchAll(harmony.Id);
        harmony = null;
        //base.Dispose();
    }


    public override void StartPre(ICoreAPI api)
    {
        var cfgFileName = this.configId + ".json";
        try
        {
            ModConfig fromDisk;
            if ((fromDisk = api.LoadModConfig<ModConfig>(cfgFileName)) == null)
            { api.StoreModConfig(ModConfig.Loaded, cfgFileName); }
            else
            { ModConfig.Loaded = fromDisk; }
        }
        catch
        {
            api.StoreModConfig(ModConfig.Loaded, cfgFileName);
        }


        base.StartPre(api);


    }

}
