using AdvanceScan.Services;
using AdvanceScan.ViewModels;
using AdvanceScan.Views;
using System.Threading.Tasks;

namespace AdvanceScan
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel viewModel)
        {
            BindingContext = viewModel;
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is MainPageViewModel vm)
            {
                Task.Run(async () =>
                {
                    vm.OutPutFileName = await SecureStorageService.GetAsync<string>(Constants.AppConstants.Output_file_name);
                });
            }
        }

       protected override bool OnBackButtonPressed()
        {
            Application.Current.MainPage = new NavigationPage(new LoginPage());
            // Disable back button
            return false;
        }

    }
}
