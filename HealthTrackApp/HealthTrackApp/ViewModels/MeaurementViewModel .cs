using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthTrackApp.ViewModels
{
    public partial class MeasurementViewModel : ObservableObject
    {
        private readonly HealthDataService service = new();

        [ObservableProperty]
        private string height = string.Empty;

        [ObservableProperty]
        private string weight = string.Empty;

        [ObservableProperty]
        private string message = string.Empty;
        [RelayCommand]
        public async Task<bool> SaveMeasurementAsync()
        {
            bool hasHeight = !string.IsNullOrWhiteSpace(Height);
            bool hasWeight = !string.IsNullOrWhiteSpace(Weight);

            if (!hasHeight && !hasWeight)
            {
                return false;
            }

            double heightValue = 0;
            double weightValue = 0;

            if (hasHeight && (!double.TryParse(Height, out heightValue) ||
                !double.IsFinite(heightValue) || heightValue <= 0))
            {
                Message = "Enter a valid height.";
                return false;
            }

            if (hasWeight && (!double.TryParse(Weight, out weightValue) ||
                !double.IsFinite(weightValue) || weightValue <= 0))
            {
                Message = "Enter a valid weight.";
                return false;
            }

            try
            {
                if (hasHeight)
                {
                    await service.SaveMeasurementAsync(2, heightValue, DateTime.Today);
                }

                if (hasWeight)
                {
                    await service.SaveMeasurementAsync(1, weightValue, DateTime.Today);
                }

                return true;
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                return false;
            }
        }
    }
}
