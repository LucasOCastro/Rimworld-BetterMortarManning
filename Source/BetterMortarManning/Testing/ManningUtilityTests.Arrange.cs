using System;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI;
using static BetterMortarManning.Testing.TestAssert;

namespace BetterMortarManning.Testing;

public static partial class ManningUtilityTests
{
    private const int IsolationDistance = 15;
    private const int RestrictedAreaDistance = 30;

    private static Pawn NonViolentColonist(Fixture f)
    {
        var backstory = Require(DefDatabase<BackstoryDef>.AllDefsListForReading
                .FirstOrDefault(b => b.slot == BackstorySlot.Childhood
                                     && (b.workDisables & WorkTags.Violent) != 0),
            "required non-violent childhood backstory not found");

        var pawn = f.SpawnColonist();
        pawn.story.Childhood = backstory;
        pawn.Notify_DisabledWorkTypesChanged();
        return pawn;
    }

    private static Pawn AnesthetizedColonist(Fixture f)
    {
        var pawn = f.SpawnColonist();
        pawn.health.AddHediff(HediffDefOf.Anesthetic);
        return pawn;
    }

    private static Pawn MissingPartsColonist(Fixture f, BodyPartDef partDef)
    {
        var pawn = f.SpawnColonist();
        var parts = pawn.health.hediffSet.GetNotMissingParts().Where(p => p.def == partDef).ToList();
        foreach (var part in parts)
            pawn.health.AddHediff(HediffDefOf.MissingBodyPart, part);
        return pawn;
    }

    private static Pawn MentalStateColonist(Fixture f, MentalStateDef state)
    {
        var pawn = f.SpawnColonist();
        Require(pawn.mindState.mentalStateHandler.TryStartMentalState(state, forceWake: true),
            $"could not start {state.defName} state");
        Require(pawn.MentalStateDef == state, $"colonist is not in {state.defName} state");
        return pawn;
    }

    private static Pawn Guest(Fixture f)
    {
        var pawn = f.SpawnColonist(faction: Faction.OfEmpire);
        pawn.guest.SetGuestStatus(Faction.OfPlayer);
        Require(pawn.Faction != Faction.OfPlayer && pawn.guest.HostFaction == Faction.OfPlayer,
            "pawn is not a non-player guest");
        return pawn;
    }

    private static Pawn DraftedColonist(Fixture f)
    {
        var pawn = f.SpawnColonist();
        pawn.drafter.Drafted = true;
        Require(pawn.Drafted, "colonist was not drafted");
        return pawn;
    }

    private static Pawn RestrictedColonist(Fixture f)
    {
        var pawn = f.SpawnColonist();
        var map = f.Map;
        var cell = map.AllCells.Where(c => c.Standable(map) &&
            c.DistanceToSquared(f.Mortar.Position) >= RestrictedAreaDistance * RestrictedAreaDistance).Select(c => (IntVec3?)c).FirstOrDefault();
        Require(cell.HasValue,
            "no distant standable cell found for allowed area");
        var area = f.CreateArea();
        area[cell!.Value] = true;
        pawn.playerSettings.AreaRestrictionInPawnCurrentMap = area;
        Require(pawn.playerSettings.AreaRestrictionInPawnCurrentMap == area && !area[f.Mortar.Position],
            "colonist is not restricted away from the mortar");
        return pawn;
    }

    private static Pawn UnreachableColonist(Fixture f)
    {
        var pawn = f.SpawnColonist();
        Require(pawn.CanReach(f.Mortar, PathEndMode.InteractionCell, Danger.Deadly),
            "control pawn cannot reach the mortar");
        var map = f.Map;
        var cell = map.AllCells.Where(c => c.DistanceToSquared(f.Mortar.Position) >= IsolationDistance * IsolationDistance &&
            GenAdj.AdjacentCellsAndInside.All(offset =>
            {
                var target = c + offset;
                return target.InBounds(map) && target.Standable(map) && target.GetThingList(map).Count == 0;
            })).Select(c => (IntVec3?)c).FirstOrDefault();
        Require(cell.HasValue, "no empty area for an unreachable pawn");
        pawn.DeSpawn();
        GenSpawn.Spawn(pawn, cell!.Value, map);
        foreach (var offset in GenAdj.AdjacentCells)
            f.SpawnWall(cell.Value + offset);
        Require(!pawn.CanReach(f.Mortar, PathEndMode.InteractionCell, Danger.Deadly),
            "pawn can still reach the mortar");
        return pawn;
    }

    private static Pawn CaravanColonist(Fixture f)
    {
        var pawn = f.SpawnColonist();
        var map = f.Map;
        CaravanFormingUtility.StartFormingCaravan([pawn], [], Faction.OfPlayer, [], pawn.Position,
            pawn.Position, map.Tile, map.Tile);
        Require(pawn.IsFormingCaravan(), "colonist is not forming a caravan");
        return pawn;
    }

    private static Pawn ManningColonist(Fixture f)
    {
        var pawn = f.SpawnColonist();
        pawn.DeSpawn();
        GenSpawn.Spawn(pawn, f.Mortar.InteractionCell, f.Map);
        pawn.jobs.StartJob(JobMaker.MakeJob(JobDefOf.ManTurret, f.Mortar));
        Require(pawn.CurJobDef == JobDefOf.ManTurret && pawn.CurJob.targetA.Thing == f.Mortar,
            "colonist did not take the man turret job");

        var mannable = f.Mortar.TryGetComp<CompMannable>();
        mannable.ManForATick(pawn);
        Require(mannable.ManningPawn == pawn,
            "test mortar does not report the colonist as its operator");
        
        return pawn;
    }

    private static Pawn Prisoner(Fixture f)
    {
        var pawn = f.SpawnColonist(faction: Faction.OfAncientsHostile);
        pawn.guest.SetGuestStatus(Faction.OfPlayer, GuestStatus.Prisoner);
        return pawn;
    }

    private static Pawn Slave(Fixture f)
    {
        var pawn = f.SpawnColonist(faction: Faction.OfAncientsHostile);
        pawn.guest.SetGuestStatus(Faction.OfPlayer, GuestStatus.Slave);
        return pawn;
    }

    private static Pawn ColonyAnimal(Fixture f) =>
        SpawnFirstKind(f, k => k.RaceProps.Animal, "colony animal");

    private static Pawn ColonyMech(Fixture f) =>
        SpawnFirstKind(f, k => k.RaceProps.IsMechanoid, "colony mech");

    private static Pawn DeathrestingSanguophage(Fixture f)
    {
        var xenotype = Require(DefDatabase<XenotypeDef>.GetNamedSilentFail("Sanguophage"),
            "Sanguophage xenotype not found");

        var pawn = f.SpawnColonist();
        var genes = Require(pawn.genes, "spawned colonist has no gene tracker");

        genes.SetXenotype(xenotype);
        pawn.health.AddHediff(HediffDefOf.Deathrest);
        return pawn;
    }

    private static Pawn Ghoul(Fixture f)
    {
        var kind = Require(DefDatabase<PawnKindDef>.GetNamedSilentFail("Ghoul"),
            "Ghoul pawn kind not found");
        return f.SpawnPawn(kind, Faction.OfPlayer);
    }

    private static Pawn Shambler(Fixture f)
    {
        var kind = Require(DefDatabase<PawnKindDef>.GetNamedSilentFail("ShamblerSwarmer"),
            "Shambler pawn kind not found");
        var pawn = f.SpawnPawn(kind, Faction.OfPlayer);
        Require(pawn.mutant != null, "spawned pawn is not a mutant");
        return pawn;
    }

    private static Pawn SpawnFirstKind(Fixture f, Func<PawnKindDef, bool> match, string kindDescription)
    {
        var kind = Require(DefDatabase<PawnKindDef>.AllDefsListForReading.FirstOrDefault(match),
            $"required {kindDescription} pawn kind not found");
        return f.SpawnPawn(kind, Faction.OfPlayer);
    }
}