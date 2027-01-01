using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using static BetterMortarManning.Testing.TestAssert;

namespace BetterMortarManning.Testing;

internal sealed class Fixture : IDisposable
{
    private readonly IntVec3 _center;
    private readonly List<Thing> _spawned = [];
    private readonly List<Area_Allowed> _areas = [];
    
    public Building Mortar { get; }
    public Map Map { get; }

    public Fixture(Map map)
    {
        Map = map;
        _center = CellFinder.StandableCellNear(map.Center, map, 15);
        
        try
        {
            var thing = ThingMaker.MakeThing(ThingDefOf.Turret_Mortar, ThingDefOf.Steel);
            Mortar = (Building)Spawn(thing, _center);
            Mortar.SetFaction(Faction.OfPlayer);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public Pawn SpawnPawn(
        PawnKindDef kind,
        Faction faction,
        float? age = null,
        bool mustBeViolenceCapable = false)
    {
        var request = new PawnGenerationRequest(
            kind: kind,
            faction: faction,
            context: PawnGenerationContext.NonPlayer,
            forceGenerateNewPawn: true,
            canGeneratePawnRelations: false,
            allowAddictions: false,
            allowDowned: true,
            mustBeCapableOfViolence: mustBeViolenceCapable,
            fixedBiologicalAge: age);

        var pawn = PawnGenerator.GeneratePawn(request);
        Spawn(pawn, CellFinder.StandableCellNear(_center, Map, 8));
        return pawn;
    }

    // A pawn that should be able to man the mortar unless a test changes something.
    public Pawn SpawnColonist(float age = 25f, Faction? faction = null) =>
        SpawnPawn(PawnKindDefOf.Colonist, faction ?? Faction.OfPlayer, age, mustBeViolenceCapable: true);
    
    // Destroys everything but keeps the mortar for the next case.
    public void Reset()
    {
        DestroyWhere(t => t != Mortar);
        foreach (var area in _areas)
            area.Delete();
        _areas.Clear();
    }

    public void Dispose()
    {
        Reset();
        DestroyWhere(t => t == Mortar);
    }

    public Area_Allowed CreateArea()
    {
        Require(Map.areaManager.TryMakeNewAllowed(out var area), "could not create an allowed area");
        
        _areas.Add(area);
        return area;
    }

    public Thing SpawnWall(IntVec3 cell) =>
        Spawn(ThingMaker.MakeThing(ThingDefOf.Wall, ThingDefOf.Steel), cell);

    private Thing Spawn(Thing thing, IntVec3 cell)
    {
        _spawned.Add(thing);
        return GenSpawn.Spawn(thing, cell, Map);
    }

    private void DestroyWhere(Predicate<Thing> match)
    {
        foreach (var thing in _spawned.Where(t => match(t) && !t.Destroyed).ToList())
        {
            thing.Destroy();
        }
        _spawned.RemoveAll(t => t.Destroyed);
    }
}