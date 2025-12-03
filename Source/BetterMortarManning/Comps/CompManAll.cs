using System.Collections.Generic;
using RimWorld;
using Verse;

namespace BetterMortarManning.Comps
{
    public class CompManAll : ThingComp
    {
        private static readonly CachedTexture _icon = new("UI/Commands/SquadAttack");
        
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (var gizmo in base.CompGetGizmosExtra())
                yield return gizmo;

            if (parent.Faction != Faction.OfPlayer)
                yield break;

            var mannable = parent.GetComp<CompMannable>();
            if (!mannable.MannedNow)
                yield return MakeGizmo();
        }

        private static Gizmo MakeGizmo()
        {
            return new Command_Action
            {
                icon = _icon.Texture,
                defaultLabel = "CrazyMalk_CommandManAll".Translate(),
                defaultDesc = "CrazyMalk_CommandManAllDesc".Translate(),
                action = MortarManningPlanner.ManSelected
            };
        }
    }
}