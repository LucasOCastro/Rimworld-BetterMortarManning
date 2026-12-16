using RimWorld;
using Verse;
using BetterMortarManning.Reflection;

namespace BetterMortarManning;

public static class TurretUtility
{
    // This logic is copied from Building_TurretGun.GetGizmos and is sadly not modularized there.
    public static CanShootResult CanShoot(this Building_TurretGun turret)
    {
        if (IsRoofBlocking(turret))
            return CanShootResult.Failed("Roofed".Translate().CapitalizeFirst());
            
        if (IsWeatherBlocking(turret))
            return CanShootResult.Failed(turret.Map.weatherManager.curWeather.LabelCap);
            
        return CanShootResult.Passed;
    }
        
    private static bool IsRoofBlocking(Building_TurretGun turret) => 
        turret.IsMortarOrProjectileFliesOverhead() && turret.Position.Roofed(turret.Map);

    private static bool IsWeatherBlocking(Building_TurretGun turret)
    {
        float weatherMaxRangeCap = turret.Map.weatherManager.CurWeatherMaxRangeCap;
        return weatherMaxRangeCap > 0.0 && weatherMaxRangeCap < turret.AttackVerb.verbProps.minRange;
    }
    
    public record struct CanShootResult(bool Result, string Message)
    {
        public static CanShootResult Passed => new(true, "");
        public static CanShootResult Failed(string reason) => new(false, $"{"CannotFire".Translate()}: {reason}");
        public static implicit operator bool(CanShootResult result) => result.Result;
    }
}