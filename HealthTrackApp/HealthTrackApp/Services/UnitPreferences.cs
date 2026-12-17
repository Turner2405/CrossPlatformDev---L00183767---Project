using Microsoft.Maui.Storage;

namespace HealthTrackApp.Services;

public static class UnitPreferences
{
    public static int WeightUnitIndex
    {
        get => Preferences.Default.Get("WeightUnitIndex", 0);
        set => Preferences.Default.Set("WeightUnitIndex", value);
    }

    public static string WeightUnit =>
        WeightUnitIndex == 1 ? "lbs" : "kg";

    public static double ConvertWeight(double kilograms)
    {
        return WeightUnitIndex == 1
            ? kilograms * 2.20462262
            : kilograms;
    }
}