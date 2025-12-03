using RimWorld;
using Verse;
using Verse.AI;

namespace BetterMortarManning
{
    public static class ManningUtility
    {
        public static bool PawnCanManTurret(Pawn pawn, CompMannable turret)
        {
            // TODO test IsColonistPlayerControlled as a possible alternative to hard coded checks
            
            // Hard coded mechanoid and ghoul check :(
            // These are hardcoded when creating the floating menu in Pawn class, so we copy them here.
            if (pawn.IsColonyMech || pawn.IsGhoul)
                return false;
         
            // The rest of the conditions come from CompMannable. I wish they were their own function, but alas...
            if (!pawn.RaceProps.ToolUser)
                return false;
            
            if (!pawn.CanReserveAndReach(turret.parent, PathEndMode.InteractionCell, Danger.Deadly))
                return false;

            var workType = turret.Props.manWorkType;
            if (workType != WorkTags.None && pawn.WorkTagIsDisabled(workType)) 
                return false;

            return true;
        }

        public static void MakePawnManTurret(Pawn pawn, CompMannable turret)
        {
            var job = JobMaker.MakeJob(JobDefOf.ManTurret, turret.parent);
            pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }
    }
}