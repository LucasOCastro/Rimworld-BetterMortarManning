using RimWorld;
using Verse;
using Verse.AI;

namespace BetterMortarManning;

public static class ManningUtility
{
    public static bool PawnCanManTurret(Pawn pawn, CompMannable turret)
    {
        // Already excludes mechs and ghouls, since IsColonist requires Humanlike and not subhuman
        if (!pawn.IsColonistPlayerControlled)
            return false;
        
        // Downed or in medical rest or in Deathrest can't man
        if (pawn.Downed)
            return false;

        if (!CompMannableManTurretConditions(pawn, turret))
            return false;
         
        return true;
    }

    // These are copied straight from CompMannable.CompFloatMenuOptions inline conditions.
    private static bool CompMannableManTurretConditions(Pawn pawn, CompMannable turret)
    {
        if (!pawn.RaceProps.ToolUser)
            return false;

        var workType = turret.Props.manWorkType;
        if (workType != WorkTags.None && pawn.WorkTagIsDisabled(workType)) 
            return false;
        
        var layers = turret.Props.planetLayerWhitelist;
        if (!layers.NullOrEmpty() && !layers.Contains(pawn.Map.Tile.LayerDef))
            return false;

        return pawn.CanReserveAndReach(turret.parent, PathEndMode.InteractionCell, Danger.Deadly);
    }

    public static void MakePawnManTurret(Pawn pawn, CompMannable turret)
    {
        var job = JobMaker.MakeJob(JobDefOf.ManTurret, turret.parent);
        pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
    }
}