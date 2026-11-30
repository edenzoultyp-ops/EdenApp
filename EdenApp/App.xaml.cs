using EdenApp.Views;

namespace EdenApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            //return new Window(new AppShell());

            var navage = new NavigationPage(new SignInPage());
            return new Window(navage);
        }
    }
}