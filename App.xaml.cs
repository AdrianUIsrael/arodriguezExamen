namespace arodriguezExamen
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Ejecución de la aplicación siempre desde la ventana Login
            return new Window(new NavigationPage (new Views.vLogin()));
        }
    }
}