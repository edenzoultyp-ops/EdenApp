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
            var navage = new NavigationPage(new SignUpPage());
            return new Window(navage);
        }
    }
}