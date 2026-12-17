using RimWorld;
using Verse;

namespace BetterMortarManning.Reflection;

public static class Building_TurretGun_Reflector
{
    private static readonly ReflectedProperty<Building_TurretGun, bool> _canSetForcedTarget = new("CanSetForcedTarget");
    public static bool CanSetForcedTarget(this Building_TurretGun turret) => _canSetForcedTarget.Get(turret);
    
    private static readonly ReflectedProperty<Building_TurretGun, bool> _hideForceTargetGizmo = new("HideForceTargetGizmo");
    public static bool HideForceTargetGizmo(this Building_TurretGun turret) => _hideForceTargetGizmo.Get(turret);
    
    private static readonly ReflectedProperty<Building_TurretGun, bool> _isMortarOrProjectileFliesOverhead
        = new("IsMortarOrProjectileFliesOverhead");
    /// Used to verify if a turret can be blocked by roofs.
    public static bool IsMortarOrProjectileFliesOverhead(this Building_TurretGun turret) =>
        _isMortarOrProjectileFliesOverhead.Get(turret);
}