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
        private readonly DatabaseService _databaseService;

        public MainPageViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        [RelayCommand]
        private async Task NextAsync()
        {
            int TotalCount = 0;
            if (String.IsNullOrEmpty(OutPutFileName))
            {
                await Shell.Current.DisplayAlert("Alert", "Please enter output file name first", "Ok");
                return;
            }
            Console.WriteLine("Output file name: " + OutPutFileName);
            Console.WriteLine(" Start fetching the total scanned count");
            await Task.Run(async () =>
            {
                var scandata = await _databaseService.GetScansAsync();
                TotalCount = scandata.Count;
            });
            Console.WriteLine(" Stop fetching the total scanned count" + TotalCount);
            Console.WriteLine(" Stop fetching the total scanned count");

            var outputfilename = await SecureStorageService.GetAsync<string>(Constants.AppConstants.Output_file_name);
            Console.WriteLine("Old Output file name: " + outputfilename);

            Console.WriteLine("start Comparing and displaying the alert");
            Console.WriteLine($"Output file name: {OutPutFileName}");
            Console.WriteLine($"Old Output file name: {outputfilename}");
            if (!String.IsNullOrEmpty(outputfilename))
            {
                if (!outputfilename.Equals(OutPutFileName) && TotalCount > 0)
                {
                    bool confirm = await Shell.Current.DisplayAlert(
                            "Alert",
                            "If you change the output file name, the unsaved data will be lost. Please download the data file first.\n Do you want to download the unsaved data first?",
                            "Yes",
                            "No"
                        );

                    if (!confirm)
                    {
                        Console.WriteLine("storing output file name in secure storage");
                        // storing output file name in secure storage
                      //  await SecureStorageService.SaveAsync<string>(Constants.AppConstants.Output_file_name, OutPutFileName);
                        Console.WriteLine("deleting data from sqlite");
                        // deleting data from sqlite
                        var status = await _databaseService.DeleteAllAsync();
                        Console.WriteLine("deleting data done");
                    }
                }
            }
          
            Console.WriteLine("navigating to Scanning Page");
            await SecureStorageService.SaveAsync<string>(Constants.AppConstants.Output_file_name, OutPutFileName);
            // navigating to Scanning Page
            await Shell.Current.GoToAsync(nameof(ScanningPage));
        }
    }
}
