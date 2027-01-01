using System.Linq;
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
        var optionLabel = "OrderManThing".Translate(turret.parent.LabelShort, turret.parent);
        var option = turret.CompFloatMenuOptions(pawn).FirstOrDefault(x => x.Label == optionLabel);
        return option is { Disabled: false };
    }

    public static void MakePawnManTurret(Pawn pawn, CompMannable turret)
    {
        var job = JobMaker.MakeJob(JobDefOf.ManTurret, turret.parent);
        pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
    }
}