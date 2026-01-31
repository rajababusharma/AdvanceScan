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
}