using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvanceScan.ViewModels
{
    public partial class LoginViewModel: ObservableObject
    {
        [ObservableProperty] private string userName;
        [ObservableProperty] private string password;
        [ObservableProperty] private bool isBusy;
        [ObservableProperty] private string message;


        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                Message = string.Empty;

                // checking if email and password are not empty
                if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
                {
                    Message = "Please enter both username and password.";
                    return;
                }
                // authenticating user

                //checking credentials either hardcoded
                bool result = UserName == "admin" && Password == "admin";



                if (!result)
                {
                    Message = "Invalid username or password";
                    return;
                }
                //  await Shell.Current.GoToAsync(nameof(NextPage));
                // Switch entire app to Shell
                Application.Current.MainPage = new AppShell();

            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
