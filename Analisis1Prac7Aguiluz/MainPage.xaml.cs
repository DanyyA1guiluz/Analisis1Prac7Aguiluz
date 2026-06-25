namespace Analisis1Prac7Aguiluz;

public partial class MainPage : ContentPage
{
    // CAMBIA ESTO: Si quieres probar con foto, pon el nombre de la imagen aquí (ej: "mi_foto.png"). 
    // Si lo dejas vacío "", mostrará las iniciales automáticamente.
    private string rutaFoto = "";

    public MainPage()
    {
        InitializeComponent();

        // Valores iniciales
        txtNombre.Text = "Carlos Aguiluz";
        txtDireccion.Text = "San Salvador, El Salvador";
        txtTelefono.Text = "7000-0000";
        txtCorreo.Text = "tu_correo@estudiante.edu.sv";

        // Evaluar si se usa foto o iniciales al arrancar la app
        ActualizarAvatar();
    }

    // Método para decidir si mostrar la foto o las iniciales
    private void ActualizarAvatar()
    {
        if (string.IsNullOrWhiteSpace(rutaFoto))
        {
            // No hay foto: muestra iniciales, oculta imagen
            lblIniciales.IsVisible = true;
            imgPerfil.IsVisible = false;
            CalcularIniciales(txtNombre.Text);
        }
        else
        {
            // Sí hay foto: muestra imagen, oculta iniciales
            imgPerfil.Source = rutaFoto;
            imgPerfil.IsVisible = true;
            lblIniciales.IsVisible = false;
        }
    }

    // Lógica para obtener la primera letra del nombre y del primer apellido
    private void CalcularIniciales(string nombreCompleto)
    {
        if (string.IsNullOrWhiteSpace(nombreCompleto))
        {
            lblIniciales.Text = "??";
            return;
        }

        // Dividir el texto por espacios vacíos
        var partes = nombreCompleto.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (partes.Length == 1)
        {
            // Si solo escribió un nombre
            lblIniciales.Text = partes[0][0].ToString().ToUpper();
        }
        else if (partes.Length >= 2)
        {
            // Toma la inicial del primer elemento (nombre) y del segundo (apellido)
            string inicialNombre = partes[0][0].ToString().ToUpper();
            string inicialApellido = partes[1][0].ToString().ToUpper();
            lblIniciales.Text = inicialNombre + inicialApellido;
        }
    }

    // Este evento se ejecuta cada vez que el usuario borra o escribe en el campo Nombre
    private void OnNombreTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(rutaFoto))
        {
            CalcularIniciales(e.NewTextValue);
        }
    }

    // Alerta de guardado
    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Éxito", "Guardado correctamente", "OK");
    }
}