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
    enum ETempFlag{
        OK = 0,
        TOO_COLD=1,
        TOO_HOT=2
    }
    class WormEscapeEntityBehavior : WormBaseBehavior
    {
        private int EscapeChance = ModConfig.Loaded.WormEscapeChance > 0 ? (int)Math.Floor(1 / Math.Min(ModConfig.Loaded.WormEscapeChance,1)) : 0;
        private static readonly Random Rnd = new Random();
        internal static readonly string BehaviorName = "worm-escape";
        public float SurvivalTime { get; private set; }
        public float Health
        {
            get
            {
                return entity.WatchedAttributes.GetFloat("currenthealth");
            }
            set
            {
                entity.WatchedAttributes.SetFloat("currenthealth", value);
                entity.WatchedAttributes.MarkPathDirty("currenthealth");
            }
        }

        public int TempFlag
        {
            get
            {
                return entity.WatchedAttributes.GetInt("tempflag");
            }
            set
            {
                entity.WatchedAttributes.SetInt("tempflag", value);
                entity.WatchedAttributes.MarkPathDirty("tempflag");
            }
        }


        public WormEscapeEntityBehavior(Entity entity) : base(entity)
        {}

        public override void Initialize(EntityProperties properties, JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            Health = ModConfig.Loaded.WormHP;
            TempFlag = ((int)ETempFlag.OK);
        }

        public override string PropertyName()
        {
            return BehaviorName;
        }

        protected override void InternalTick(float dt)
        {
            SurvivalTime += dt;
            var belowPos = entity.Pos.XYZ.AsBlockPos;
            var conds = entity.World.BlockAccessor.GetClimateAt(belowPos, EnumGetClimateMode.NowValues); //small aside - get the temperature and kill the worm if necessary
            Room room = entity.Api.ModLoader.GetModSystem<RoomRegistry>().GetRoomForPosition(belowPos);
            var wormtemp = conds.Temperature;
            if (room != null)
            {
                if (room.ExitCount == 0)
                {
                    if (wormtemp <= 0)
                    { wormtemp += 5; }
                    else if (wormtemp >= 35)
                    { wormtemp -= 5; }
                }
            }
            var escaped = EscapeChance > 0 ? Rnd.Next(EscapeChance) : 1;
            if (escaped < 1)
            {
                Health -= dt * ModConfig.Loaded.WormHP * ModConfig.Loaded.WormEscapeDamagePercentPerSeconds;
            }
            if (wormtemp <= ModConfig.Loaded.WormMinTemp || wormtemp >= ModConfig.Loaded.WormMaxTemp)
            {
                Health -= dt * ModConfig.Loaded.WormHP * ModConfig.Loaded.WormTempDamagePercentPerSeconds;
                TempFlag = wormtemp >=35 ?  ((int)ETempFlag.TOO_HOT): ((int)ETempFlag.TOO_COLD);
            }
            else TempFlag = ((int)ETempFlag.OK); 
            if (Health <= 0)
            {
                entity.Die();
                entity.Api.Logger.VerboseDebug($"Worm escape/die after {SurvivalTime.ToString("0.00")}s");
            } //too cold or hot or the worm just left
        }
        public override void GetInfoText(StringBuilder infotext)
        {
            base.GetInfoText(infotext);
            infotext.AppendLine($"HP {Health.ToString("0.00")}/{ModConfig.Loaded.WormHP}");
            switch (TempFlag)
            {
                case (int)ETempFlag.TOO_HOT:
                    infotext.AppendLine("<font color=\"#ff0000\">it's too hot, worm will soon die !</font>");
                    break;
                case (int)ETempFlag.TOO_COLD:
                    infotext.AppendLine("<font color=\"#0000ff\">it's too cold, worm will soon die !</font>");
                    break;
            }
        }
    }
}
