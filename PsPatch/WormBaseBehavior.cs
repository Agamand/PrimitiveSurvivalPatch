using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;

namespace PsPatch
{
    abstract class WormBaseBehavior : EntityBehavior
    {
        protected readonly float InitTimer = ModConfig.Loaded.WormTickTimer > 1 ? ModConfig.Loaded.WormTickTimer : 1;
        protected float CurrrentTimer = 0;

        protected WormBaseBehavior(Entity entity) : base(entity)
        {}

        public override void OnGameTick(float dt)
        {

            if (entity.World.Side == EnumAppSide.Client) return;

            if ((CurrrentTimer += dt) >= InitTimer)
            {
                InternalTick(CurrrentTimer);
                CurrrentTimer = 0;
            }
        }
        protected abstract void InternalTick(float dt);
    }
}
