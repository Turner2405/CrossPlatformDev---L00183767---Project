using CommunityToolkit.Mvvm.ComponentModel;
using HealthTrackApp.Services;

namespace HealthTrackApp.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty]
    public partial int WeightUnitIndex { get; set; }
        = UnitPreferences.WeightUnitIndex;

    partial void OnWeightUnitIndexChanged(int value)
    {
        UnitPreferences.WeightUnitIndex = value;
    }
}