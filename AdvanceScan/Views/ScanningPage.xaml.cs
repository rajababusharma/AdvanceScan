using AdvanceScan.ViewModels;

namespace AdvanceScan.Views;

public partial class ScanningPage : ContentPage
{
	public ScanningPage(ScanningViewModel viewModel)
	{
		BindingContext = viewModel;
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Small delay ensures keyboard + focus works on Android
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(300);
            ScannerEntry.Focus();
        });
    }

   protected override bool OnBackButtonPressed()
    {
        if (BindingContext is ScanningViewModel viewModel)
        {
            //// Put your custom logic here, e.g., show a confirmation dialog
            //MainThread.BeginInvokeOnMainThread(async () =>
            //{
            //    bool yes = await Shell.Current.DisplayAlert("Confirm", "Do you want to download output file now?", "Yes", "Later");
            //    if (yes)
            //    {
            //        viewModel.ExportTxt1Command.Execute(null);
            //        // Perform the actual navigation

            //    }
            //});
            // Always cancel the default back action first
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                bool yes = await Shell.Current.DisplayAlert(
                    "Confirm",
                    "Do you want to download output file now?",
                    "Yes",
                    "Later");

                if (yes)
                {
                    viewModel.ExportTxt1Command.Execute(null);
                }

                // After handling, go back manually
                await Shell.Current.GoToAsync("..");
            });

           // return true; // We handled it ourselves



        }
        // Disable back button
       // Shell.Current.GoToAsync("//MainPage");
        return true;
    }
}