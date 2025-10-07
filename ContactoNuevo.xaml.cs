namespace AgendaTelefonica;

public partial class ContactoNuevo : ContentPage
{
	public ContactoNuevo()
	{
		InitializeComponent();
	}
    private async void AlGuardar(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EntradaNombre.Text) || string.IsNullOrWhiteSpace(EntradaTelefono.Text))
        {
            await DisplayAlert("Error", "Por favor ingresa nombre y teléfono", "Aceptar");
            return;
        }


        var nuevo = new Contacto
        {
            Nombre = EntradaNombre.Text,
            Telefono = EntradaTelefono.Text,
            Correo = EntradaCorreo.Text,
            Direccion = EntradaDireccion.Text
        };


        await DisplayAlert("Éxito", $"Contacto {nuevo.Nombre} agregado", "Aceptar");
        await Navigation.PopAsync();
    }
}