using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

namespace PsPatch
{
    class WormNutGeneratorEntityBehavior : WormBaseBehavior
    {
        internal static readonly string BehaviorName = "worm-nut-generator";
        public WormNutGeneratorEntityBehavior(Entity entity) : base(entity)
        {
        }
        public override string PropertyName()
        {
            return BehaviorName;
        }

        protected override void InternalTick(float dt)
        {
            var belowPos = entity.Pos.XYZ.AsBlockPos;
            var blockBelow = entity.World.BlockAccessor.GetBlock(belowPos, BlockLayersAccess.Default);
            {
                if (blockBelow.FirstCodePart() == "farmland")
                {
                    //Debug.WriteLine("firstblock:" + blockBelow.FirstCodePart());
                    if (entity.World.BlockAccessor.GetBlockEntity(belowPos) is BlockEntityFarmland befarmland)
                    {
                        if (entity.Api.Side.IsServer())
                        {
                            {
                                // no idea how this next line can fail, but it can
                                // https://www.vintagestory.at/forums/topic/2399-primitive-survival/?page=20#comment-45545
                                befarmland?.WaterFarmland(0.3f); //aerate
                                var tree = new TreeAttribute();
                                befarmland?.ToTreeAttributes(tree);

                                if (tree != null)
                                {
                                    var slowN = tree.GetFloat("slowN");
                                    var slowK = tree.GetFloat("slowK");
                                    var slowP = tree.GetFloat("slowP");
                                    if (slowN <= 150)
                                    { slowN += ModConfig.Loaded.WormBonusNutPerSeconds * dt; }//props.N;
                                    if (slowK <= 150)
                                    { slowK += ModConfig.Loaded.WormBonusNutPerSeconds * dt; } //props.K;
                                    if (slowP <= 150)
                                    { slowP += ModConfig.Loaded.WormBonusNutPerSeconds * dt; } //props.P;

                                    if (slowN < 150 && slowK < 150 && slowP < 150)
                                    {
                                        tree.SetFloat("slowN", slowN);
                                        tree.SetFloat("slowK", slowK);
                                        tree.SetFloat("slowP", slowP);
                                        befarmland?.FromTreeAttributes(tree, entity.World);
                                        befarmland?.MarkDirty();
                                        entity.World.BlockAccessor.MarkBlockEntityDirty(belowPos);
                                    }
                                    else
                                    {
                                        var block = entity.World.BlockAccessor.GetBlock(new AssetLocation("primitivesurvival:earthwormcastings"));
                                        entity.World.BlockAccessor.SetBlock(block.BlockId, belowPos);
                                    }
                                }
                            }
                        }
                    }
                }
            }

        }

    }

}
