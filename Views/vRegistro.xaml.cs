
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
namespace arodriguezExamen.Views;

public partial class vRegistro : ContentPage
{
    string usuarioConectado;
    // Valores por defecto
    const double baseValor = 300.0;
    public vRegistro(string usuario)
	{
		InitializeComponent();
        usuarioConectado = usuario;
        lblUsuarioConectado.Text = $"Usuario conectado: {usuarioConectado}";


        // Inicializamos campos calculados
        var montoInicial = baseValor * 0.15; // 300 * 15%
        entryMontoInicial.Text = montoInicial.ToString("0.00");
        entryCuotaMensual.Text = string.Empty;
    }


    private void Button_Clicked(object sender, EventArgs e)
    {
        // monto inicial = 300 * 15%
        double montoInicial = baseValor * 0.15;


        // cuota mensual = (300 - (300*15%)) + (300*5%)
        double cuota = ((baseValor - montoInicial)/3) + (baseValor * 0.05);


        entryMontoInicial.Text = montoInicial.ToString("0.00");
        entryCuotaMensual.Text = cuota.ToString("0.00");

    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        // Validar que los campos esenciales estén llenos
        string nombre = entryNombre.Text?.Trim() ?? string.Empty;
        string apellido = entryApellido.Text?.Trim() ?? string.Empty;
        string volt = pickerVolt.SelectedItem?.ToString() ?? string.Empty;
        string fecha = datePicker.Date.ToString("yyyy-MM-dd");
        string ciudad = pickerCiudad.SelectedItem?.ToString() ?? string.Empty;


        // Calculos
        double montoInicial = double.TryParse(entryMontoInicial.Text, out double m) ? m : (baseValor * 0.15);
        double cuota = double.TryParse(entryCuotaMensual.Text, out double c) ? c : ((baseValor - (baseValor * 0.15)) + (baseValor * 0.05));


        // Navegar a Resumen pasando datos
        await Navigation.PushAsync(new Views.vResumen(usuarioConectado, nombre, apellido, volt, fecha, ciudad, montoInicial, cuota));

    }
}