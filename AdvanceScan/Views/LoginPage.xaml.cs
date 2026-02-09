using AdvanceScan.ViewModels;

namespace AdvanceScan.Views;

public partial class LoginPage : ContentPage
{
    LoginViewModel _viewModel;
    public LoginPage()
	{
		InitializeComponent();
        _viewModel = new LoginViewModel();
        BindingContext = _viewModel;
    }
}