using AdvanceScan.Views;

namespace AdvanceScan
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
          //  MainPage = new AppShell();
            MainPage = new NavigationPage(new LoginPage());
        }
    }
}