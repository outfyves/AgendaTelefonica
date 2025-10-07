namespace AgendaTelefonica;

public partial class ContactoDetalle : ContentPage
{
    Contacto contacto;
    Action<Contacto> callbackEditado;
    Action<Contacto> callbackEliminado;


    public ContactoDetalle(Contacto contacto, Action<Contacto> editado, Action<Contacto> eliminado)
    {
        InitializeComponent();
        this.contacto = contacto;
        callbackEditado = editado;
        callbackEliminado = eliminado;
        CargarDatos();


        // Toolbar
        ToolbarItems.Add(new ToolbarItem("Mas", "more.png", async () =>
        {
            var opt = await DisplayActionSheet("Opciones", "Cancelar", null, "Editar", "Eliminar");
            if (opt == "Editar") await Navigation.PushAsync(new ContactoEditar(contacto, (c) => { callbackEditado.Invoke(c); }));
            if (opt == "Eliminar")
            {
                var ok = await DisplayAlert("Eliminar", $"Eliminar {contacto.Nombre}?", "Sí", "No");
                if (ok) { callbackEliminado?.Invoke(contacto); await Navigation.PopAsync(); }
            }
        }));
    }


    void CargarDatos()
    {
        ImagenPerfil.Source = contacto.RutaFoto;
        LblNombre.Text = contacto.Nombre;
        LblOcupacion.Text = contacto.Ocupacion;
        LblTelefono.Text = contacto.Telefono;
        LblDireccion.Text = contacto.Direccion;
        LblCorreo.Text = contacto.Correo;
    }


    private async void AlLlamar(object sender, EventArgs e) => await Launcher.OpenAsync(new Uri($"tel:{contacto.Telefono}"));
    private async void AlMensajear(object sender, EventArgs e) => await Launcher.OpenAsync(new Uri($"sms:{contacto.Telefono}"));
    private async void AlVideo(object sender, EventArgs e) => await Launcher.OpenAsync(new Uri($"https://wa.me/{contacto.Telefono}"));
}