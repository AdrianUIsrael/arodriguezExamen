using Microsoft.Win32;

namespace arodriguezExamen.Views;

public partial class vLogin : ContentPage
{

    // Matriz 3x2: [usuario, clave]
    readonly string[,] credenciales = new string[3, 2]
    {
        { "estudiante2025", "moviles" },
        { "uisrael", "2025" },
        { "sistemas", "2025_1" }
    };
    public vLogin()
	{
		InitializeComponent();
	}

    private async void BtnLogin_Clicked(object sender, EventArgs e)
    {
        string user = entryUser.Text?.Trim() ?? string.Empty;
        string pass = entryPass.Text?.Trim() ?? string.Empty;


        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            lblMessage.Text = "Ingrese usuario y contraseña.";
            return;
        }


        // Buscar en la matriz
        for (int i = 0; i < credenciales.GetLength(0); i++)
        {
            if (user == credenciales[i, 0] && pass == credenciales[i, 1])
            {
                // Acceso correcto: navegar a Registro y pasar el nombre de usuario
                await Navigation.PushAsync(new Views.vRegistro(user));
                return;
            }
        }


        // Si no coincide
        await DisplayAlert("Error", "Usuario o contraseña incorrectos.", "Aceptar");
    }
}
