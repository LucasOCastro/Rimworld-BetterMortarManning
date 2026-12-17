using System.Collections.Generic;
using RimWorld;
using Verse;
using BetterMortarManning.Reflection;

namespace BetterMortarManning.Comps;

public class CompAreaTarget : ThingComp
{
    private static readonly CachedTexture _icon = new("UI/Commands/Attack");
        
    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        foreach (var gizmo in base.CompGetGizmosExtra())
            yield return gizmo;

        if (ShouldMakeGizmo())
            yield return MakeGizmo();
    }

    private bool ShouldMakeGizmo() =>
        parent.Faction == Faction.OfPlayer
        && parent is Building_TurretGun turret
        && turret.CanSetForcedTarget()
        && !turret.HideForceTargetGizmo();

    private Gizmo MakeGizmo()
    {
        var turret = (Building_TurretGun)parent;
        var command = new Command_VerbAreaTarget
        {
            icon = _icon.Texture,
            defaultLabel = "CrazyMalk_CommandAttackArea".Translate(),
            defaultDesc = "CrazyMalk_CommandAttackAreaDesc".Translate(),
            verb = turret.AttackVerb,
            drawRadius = false,
            requiresAvailableVerb = false
        };

        (bool canShoot, string message) = turret.CanShoot();
        if (!canShoot)
            command.Disable(message);

        return command;
    }
}