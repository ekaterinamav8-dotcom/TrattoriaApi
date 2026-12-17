using TrattoriaMaui.Pages;

namespace TrattoriaMaui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            return new Window(
                new NavigationPage(new RoleSelectionPage())
            );
        }
    }
}