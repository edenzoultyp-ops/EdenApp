using EdenApp.Helpers;
using EdenApp.ViewModels;
using System.Windows.Input;

namespace EdenApp.Views;

public partial class SignUpPage : ContentPage
{

    public SignUpPage()
    {
        InitializeComponent();
        BindingContext = new SignUpPageViewModel(this.Navigation);
        
    }

}