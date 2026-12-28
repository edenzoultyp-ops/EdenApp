using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EdenApp.Helpers;
using EdenApp.Models;
using EdenApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EdenApp.ViewModels
{
    public partial class SignUpPageViewModel : ObservableObject
    {
        INavigation _navigation;
        [ObservableProperty]
        private string? _firstName;

        [ObservableProperty]
        private string? _lastName;

        [ObservableProperty]
        private string? _email;

        [ObservableProperty]
        private string? _password;

        [ObservableProperty]
        private string? _mobile;

        [ObservableProperty]
        private AppUser? _newUser;


        [ObservableProperty]
        private bool _entryAsPassword;

        [ObservableProperty]
        private string? _passwordIconCode;

        [ObservableProperty]
        private string? _errorMessage;

        // Commands
        public ICommand ShowPasswordCommand { get; }

        public SignUpPageViewModel(INavigation navigation)
        {
            EntryAsPassword = true;
            PasswordIconCode = FontHelper.OPEN_EYE_ICON;

            ShowPasswordCommand = new Command(() =>
            {
                if (EntryAsPassword)
                    PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
                else
                    PasswordIconCode = FontHelper.OPEN_EYE_ICON;
                EntryAsPassword = !EntryAsPassword;
            });

            _navigation = navigation;///

        }

        [RelayCommand]
        private void SignUp()
        {
            AppUser _newUser = new AppUser(_firstName, _lastName, _email, _password, _mobile); //הכנסת משתנה לדאתא בייס
        }

        [RelayCommand]
        private async void GoToSignIn() //מעבר לSignInPage
        {
            await _navigation.PushAsync(new SignInPage());
        }

       
        private bool Validate()
        {
            return true;
        }
    }
}
