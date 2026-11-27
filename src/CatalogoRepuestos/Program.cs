using CatalogoRepuestos.UI;

namespace CatalogoRepuestos
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormularioPrincipal());
        }
    }
}
