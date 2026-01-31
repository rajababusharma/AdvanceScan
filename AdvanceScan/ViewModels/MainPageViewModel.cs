using AdvanceScan.Services;
using AdvanceScan.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvanceScan.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {
        
        [ObservableProperty] public string outPutFileName;

        public MainPageViewModel()
        {
           

        }
        [RelayCommand]
        private async Task NextAsync()
        {
            if(String.IsNullOrEmpty(OutPutFileName))
            {
                await Shell.Current.DisplayAlert("Alert", "Please enter output file name first", "Ok");
                return;
            }
            // storing output file name in secure storage
            await SecureStorageService.SaveAsync<string>(Constants.AppConstants.Output_file_name, OutPutFileName);
            // navigating to Scanning Page
            await Shell.Current.GoToAsync(nameof(ScanningPage));
        }
    }
}
