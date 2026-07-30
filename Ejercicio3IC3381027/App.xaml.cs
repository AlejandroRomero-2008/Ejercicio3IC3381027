using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio3IC3381027
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Notas());
        }
    }
}