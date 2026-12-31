using System;
using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using Verse;

namespace BetterMortarManning.Testing;

public static partial class ManningUtilityTests
{
    private const string LogPrefix = "[BetterMortarManning]";
    
#if DEBUG
    [DebugAction(
        category: "Better Mortar Manning",
        name: "Run ManningUtility Tests",
        actionType = DebugActionType.Action,
        allowedGameStates = AllowedGameStates.PlayingOnMap)]
    public static void RunAllTestsAction()
    {
        RunAllTests();
    }
#endif
    
    private static void RunAllTests()
    {
        var map = Find.CurrentMap;
        if (map == null)
        {
            Log.Error($"{LogPrefix} No active map found.");
            return;
        }

        int passed = 0, failed = 0;

        using (var fixture = new Fixture(map))
        {
            var mannable = fixture.Mortar.TryGetComp<CompMannable>();
            if (mannable == null)
            {
                Log.Error($"{LogPrefix} Turret_Mortar has no CompMannable.");
                return;
            }

            foreach (var test in BuildTestCases())
            {
                try
                {
                    var pawn = test.Arrange(fixture);
                    bool actual = ManningUtility.PawnCanManTurret(pawn, mannable);
                    if (actual == test.Expected)
                    {
                        passed++;
                        Log.Message($"{LogPrefix} PASS {test.Name} -> {actual}");
                    }
                    else
                    {
                        failed++;
                        Log.Error($"{LogPrefix} FAIL {test.Name}: expected {test.Expected}, got {actual}");
                    }
                }
                catch (Exception ex)
                {
                    failed++;
                    Log.Error($"{LogPrefix} EXCEPTION {test.Name}: {ex}");
                }
                finally
                {
                    // Also releases reservations and stops berserkers affecting later cases.
                    fixture.Reset();
                }
            }
        }

        Log.Message($"{LogPrefix} Tests finished: {passed} passed, {failed} failed.");
    }

    private static IEnumerable<TestCase> BuildTestCases()
    {
        yield return new("Healthy adult colonist", true, f => f.SpawnColonist());
        yield return new("Non-violent colonist", false, NonViolentColonist);
        yield return new("Berserk colonist", false, f => MentalStateColonist(f, MentalStateDefOf.Berserk));
        yield return new("Panic fleeing colonist", false, f => MentalStateColonist(f, MentalStateDefOf.PanicFlee));
        yield return new("Sad wandering colonist", false, f => MentalStateColonist(f, MentalStateDefOf.Wander_Sad));
        yield return new("Anesthetized colonist", false, AnesthetizedColonist);
        yield return new("Both legs removed (downed)", false, f => MissingPartsColonist(f, BodyPartDefOf.Leg));
        yield return new("Both arms removed", true, f => MissingPartsColonist(f, BodyPartDefOf.Arm));
        yield return new("Both eyes removed", true, f => MissingPartsColonist(f, BodyPartDefOf.Eye));
        yield return new("Non-player-faction guest", false, Guest);
        yield return new("Restricted to distant area", true, RestrictedColonist);
        yield return new("Unreachable mortar", false, UnreachableColonist);
        yield return new("Drafted colonist", true, DraftedColonist);
        yield return new("Already manning this mortar", true, ManningColonist);
        yield return new("Forming a caravan", true, CaravanColonist);
        yield return new("Prisoner", false, Prisoner);
        yield return new("Colony animal", false, ColonyAnimal);

        if (ModsConfig.BiotechActive)
        {
            yield return new("Child (age 8)", true, f => f.SpawnColonist(age: 8f));
            yield return new("Baby (age 0.5)", false,
                f => f.SpawnPawn(PawnKindDefOf.Colonist, Faction.OfPlayer, age: 0.5f));
            yield return new("Deathresting sanguophage", false, DeathrestingSanguophage);
            yield return new("Colony mech", false, ColonyMech);
        }

        if (ModsConfig.IdeologyActive)
        {
            yield return new("Slave", true, Slave);
        }

        if (ModsConfig.AnomalyActive)
        {
            yield return new("Ghoul", false, Ghoul);
            yield return new("Shambler", false, Shambler);
        }
    }
}