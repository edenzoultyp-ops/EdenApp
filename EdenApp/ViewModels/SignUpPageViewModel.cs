using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EdenApp.Helpers;
using EdenApp.Models;
using EdenApp.Services;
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
        private AppUser _newUser;
        private DBMokup _dbMokup;

        INavigation _navigation;
        [ObservableProperty]
        private string? _firstName;  // בשימוש של המשתנה להחליף את השתי תווים הראשונים לאות גדולה(FirstName)

        [ObservableProperty]
        private string? _lastName;

        [ObservableProperty]
        private string? _email;

        [ObservableProperty]
        private string? _password;

        [ObservableProperty]
        private string? _mobile; 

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

            _navigation = navigation;
            _dbMokup = new DBMokup();

        }

        [RelayCommand]
        private void SignUp()
        {
            _newUser = new AppUser(FirstName, LastName, Email, Password, Mobile); //הכנסת משתנה לדאתא בייס
            _dbMokup.AddUser(_newUser); //הוספת המשתמש לדאטאבייס
            (App.Current as App)!.CurrentUser = _newUser; //שמירת המשתמש הנוכחי באפליקציה

            Application.Current.Windows[0].Page = new AppShell();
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
