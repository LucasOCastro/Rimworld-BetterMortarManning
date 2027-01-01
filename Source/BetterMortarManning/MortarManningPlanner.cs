using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine.Pool;
using Verse;
using Verse.Sound;

namespace BetterMortarManning;

public static class MortarManningPlanner
{
    private static int _lastTick = -1;
    public static void ManSelected()
    {
        // ManSelected might be called by multiple things at the same time
        // so we need to make sure we don't do the same planning more than once
        int currentTick = Find.TickManager.TicksGame;
        if (_lastTick == currentTick)
            return;
        _lastTick = currentTick;
        
        var busyPawns = HashSetPool<Pawn>.Get()!;
        var successfulMortars = ListPool<CompMannable>.Get()!;
        var failedMortars = ListPool<CompMannable>.Get()!;
        var selectedMortars = ListPool<CompMannable>.Get()!;
        
        foreach (var mortar in GetSelectedMortars())
        {
            if (mortar.ManningPawn == null)
                selectedMortars.Add(mortar);
            else
                busyPawns.Add(mortar.ManningPawn);
        }
        
        foreach (var mortar in selectedMortars)
        {
            var pawn = GetClosestFreePawnToMortar(mortar, busyPawns);
            if (pawn == null)
            {
                failedMortars.Add(mortar);
                continue;
            }
            
            successfulMortars.Add(mortar);
            busyPawns.Add(pawn);
            ManningUtility.MakePawnManTurret(pawn, mortar);
        }

        if (successfulMortars.Count > 0)
            NotifySuccess(successfulMortars);
        if (failedMortars.Count > 0)
            NotifyFail(failedMortars);
        if (successfulMortars.Count > 0 || failedMortars.Count > 0)
            PlaySound(successfulMortars.Count > 0);
            
        HashSetPool<Pawn>.Release(busyPawns);
        ListPool<CompMannable>.Release(successfulMortars);
        ListPool<CompMannable>.Release(failedMortars);
        ListPool<CompMannable>.Release(selectedMortars);
    }
    
    private static IEnumerable<CompMannable> GetSelectedMortars() =>
        Find.Selector.SelectedObjects
            .OfType<ThingWithComps>()
            .Where(t => t.Faction == Faction.OfPlayer)
            .Select(t => t.GetComp<CompMannable>())
            .Where(m => m != null);

    private static Pawn? GetClosestFreePawnToMortar(CompMannable mortar, HashSet<Pawn> busy) =>
        mortar.parent.Map.mapPawns.SpawnedPawnsInFaction(mortar.parent.Faction)
            .Where(p => !busy.Contains(p) && ManningUtility.PawnCanManTurret(p, mortar))
            .OrderBy(p => p.Position.DistanceToSquared(mortar.parent.Position))
            .FirstOrDefault();

    private static void PlaySound(bool success)
    {
        var sound = success ? SoundDefOf.Tick_High : SoundDefOf.Crunch;
        sound.PlayOneShotOnCamera();
    }

    private static void NotifySuccess(List<CompMannable> successfulMortars)
    {
        if (successfulMortars.Count == 0)
            return;
        
        var targets = new LookTargets(successfulMortars.Select(m => m.parent));
        string message = successfulMortars.Count == 1
            ? "CrazyMalk_SuccessfullyManned".Translate()
            : "CrazyMalk_SuccessfullyMannedPlural".Translate(successfulMortars.Count);
        Messages.Message(message, targets, MessageTypeDefOf.PositiveEvent, false);
    }
    
    private static void NotifyFail(List<CompMannable> failedMortars)
    {
        if (failedMortars.Count == 0)
            return;

        var targets = new LookTargets(failedMortars.Select(m => m.parent));
        string message = failedMortars.Count == 1
            ? "CrazyMalk_NoFreePawnsToMan".Translate()
            : "CrazyMalk_NoFreePawnsToManPlural".Translate(failedMortars.Count);
        Messages.Message(message, targets, MessageTypeDefOf.RejectInput, false);
    }
}