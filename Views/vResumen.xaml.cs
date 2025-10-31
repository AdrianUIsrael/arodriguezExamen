
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Application = Microsoft.Maui.Controls.Application;
using NavigationPage = Microsoft.Maui.Controls.NavigationPage;
namespace arodriguezExamen.Views;

public partial class vResumen : ContentPage
{
    string usuarioConectado;
    public vResumen(string usuario, string nombre, string apellido, string volt, string fecha, string ciudad, double montoInicial, double cuota)
	{
		InitializeComponent();
        usuarioConectado = usuario;

        // Mostrar usuario conectado
        lblUsuarioConectado.Text = $"Usuario conectado: {usuarioConectado}";

        // Asignar datos recibidos
        lblNombre.Text = nombre;
        lblApellido.Text = apellido;
        lblVolt.Text = volt;
        lblFecha.Text = fecha;
        lblCiudad.Text = ciudad;
        lblMontoInicial.Text = montoInicial.ToString("0.00");
        lblCuotaMensual.Text = cuota.ToString("0.00");

        // Calcular pago total
        double pagoTotal = montoInicial + (cuota * 3);
        lblPagoTotal.Text = pagoTotal.ToString("0.00");
    }

    private async void BtnCerrarSesion_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Cerrar sesión", "¿Desea salir de la sesión actual?", "Sí", "No");
        if (confirmar)
        {
            // Regresar al Login (limpia la pila de navegación)
            Application.Current.MainPage = new NavigationPage(new Views.vLogin());
        }
    }
}