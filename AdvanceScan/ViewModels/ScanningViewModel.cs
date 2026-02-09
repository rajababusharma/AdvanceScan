using AdvanceScan.Models;
using AdvanceScan.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdvanceScan.Views;

#if ANDROID
using AdvanceScan.Platforms.Android;
#endif

namespace AdvanceScan.ViewModels
{
    public partial class ScanningViewModel : ObservableObject
    {// Entry where scanner types barcode
        [ObservableProperty]
        private string scannedInput;

        // Second Entry showing processed/scanned data
        [ObservableProperty]
        private string scannedResult;

        [ObservableProperty]
        private string totalCount;

        private readonly DatabaseService _databaseService;
        private readonly ExportService _exportService;
        public ScanningViewModel(DatabaseService databaseService, ExportService exportService)
        {
            _databaseService = databaseService;
            _exportService = exportService;
            GetTotalCount();
        }

        [RelayCommand]
        private async Task ExportCsv()
        {
            if (TotalCount == "0")
            {
                await Shell.Current.DisplayAlert("Alert", "No Data", "OK");
                return;
            }
            var path = await _exportService.ExportToCsvAsync();
            await ShareFile(path);
        }

        [RelayCommand]
        private async Task ExportTxt()
        {
            if (TotalCount == "0")
            {
                await Shell.Current.DisplayAlert("Alert", "No Data", "OK");
                return;
            }
            var path = await _exportService.ExportToTxtAsync();
            await ShareFile(path);
        }

        private async Task ShareFile(string filePath)
        {
           
            await Share.RequestAsync(new ShareFileRequest
            {
                Title = "Export Scan Data",
                File = new ShareFile(filePath)
            });
        }

        partial void OnScannedInputChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            // When scanner sends Enter key after scan, this gets triggered
            ProcessScanCommand.Execute(null);
        }

        private async Task GetTotalCount()
        {
            var scandata =await _databaseService.GetScansAsync();
            TotalCount = scandata.Count.ToString();
        }

        [RelayCommand]
        private async Task ProcessScan()
        {
            if (string.IsNullOrWhiteSpace(ScannedInput))
                return;

            // Show scanned value in second entry
            ScannedResult = ScannedInput;

            // Save to SQLite
            var item = new ScanItem
            {
                Barcode = ScannedInput,
              //  ScanTime = DateTime.Now
            };

            await _databaseService.SaveScanAsync(item);
           await GetTotalCount();
            // Clear first entry for next scan
            ScannedInput = string.Empty;
        }

        [RelayCommand]
        private async Task ExportCsv1()
        {
            if (TotalCount == "0")
            {
                await Shell.Current.DisplayAlert("Alert", "No Data", "OK");
                return;
            }
            var content = await _exportService.GenerateCsvContentAsync();
           // var fileName = $"Scans_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            var fileName = await SecureStorageService.GetAsync<string>(Constants.AppConstants.Output_file_name);


#if ANDROID
    await AndroidFileSaver.SaveCsvFileToDownloadsAsync(fileName, content);
#endif

            await Application.Current.MainPage.DisplayAlert("Success", "CSV saved to Downloads", "OK");
        }

        [RelayCommand]
        private async Task ExportTxt1()
        {
            if(TotalCount=="0")
            {
                await Shell.Current.DisplayAlert("Alert", "No Data", "OK");
                return;
            }
            var content = await _exportService.GenerateTxtContentAsync();
          //  var fileName = $"Scans_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            var fileName = await SecureStorageService.GetAsync<string>(Constants.AppConstants.Output_file_name);

#if ANDROID
    await AndroidFileSaver.SaveTextFileToDownloadsAsync(fileName, content);
#endif

            await Application.Current.MainPage.DisplayAlert("Success", "TXT saved to Downloads", "OK");
        }

        [RelayCommand]
        private async Task ResetDataAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert(
            "Logout",
            "Do you really want to delete data?",
            "Yes",
            "No");

            if (confirm)
            {
                var status = await _databaseService.DeleteAllAsync();
                if (status > 0)
                {
                    await Shell.Current.DisplayAlert("Success", "Data has been cleared sucessfully", "OK");
                    // await GetTotalCount();
                }
                await GetTotalCount();
            }

           
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Logout",
                "Do you really want to logout?",
                "Yes",
                "No"
            );

            if (confirm)
            {
                // Logout logic
                Application.Current.MainPage = new NavigationPage(new LoginPage());
            }

           
        }

        [RelayCommand]
        private async Task BackAsync()
        {
            // Put your custom logic here, e.g., show a confirmation dialog
            bool yes = await Shell.Current.DisplayAlert("Confirm", "Do you want to download output file now?", "Yes", "Later");
            if (yes)
            {
                ExportTxt1Command.Execute(null);
                // Perform the actual navigation
              
            }
            await Shell.Current.GoToAsync("..");
        }
    }
}
