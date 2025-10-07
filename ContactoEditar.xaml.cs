namespace AgendaTelefonica;


public partial class ContactoEditar : ContentPage
{
    private Contacto contacto;
    private Action<Contacto> onGuardado;


    public ContactoEditar(Contacto contacto, Action<Contacto> onGuardado)
    {
        InitializeComponent();
        this.contacto = contacto;
        this.onGuardado = onGuardado;

        EntradaNombre.Text = contacto.Nombre;
        EntradaOcupacion.Text = contacto.Ocupacion;
        EntradaTelefono.Text = contacto.Telefono;
        EntradaDireccion.Text = contacto.Direccion;
        EntradaCorreo.Text = contacto.Correo;
        FotoContacto.Source = contacto.RutaFoto;
    }


    private async void GuardarEdicion(object sender, EventArgs e)
    {
        contacto.Nombre = EntradaNombre.Text;
        contacto.Ocupacion = EntradaOcupacion.Text;
        contacto.Telefono = EntradaTelefono.Text;
        contacto.Direccion = EntradaDireccion.Text;
        contacto.Correo = EntradaCorreo.Text;

        onGuardado?.Invoke(contacto);
        await DisplayAlert("Éxito", "Contacto actualizado", "OK");
        await Navigation.PopToRootAsync();
    }

    private async void AlEditarFoto(object sender, EventArgs e)
    {
        try
        {
            string opcion = await DisplayActionSheet("Editar foto", "Cancelar", null,
                "Tomar foto", "Elegir de galería");

            FileResult foto = null;

            if (opcion == "Tomar foto")
                foto = await MediaPicker.CapturePhotoAsync();
            else if (opcion == "Elegir de galería")
                foto = await MediaPicker.PickPhotoAsync();

            if (foto != null)
            {
                var ruta = await GuardarFotoAsync(foto);
                contacto.RutaFoto = ruta;
                FotoContacto.Source = ruta;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "No se pudo actualizar la foto: " + ex.Message, "Aceptar");
        }
    }

    private async Task<string> GuardarFotoAsync(FileResult foto)
    {
        var ruta = Path.Combine(FileSystem.AppDataDirectory, $"{Guid.NewGuid()}.jpg");
        using var origen = await foto.OpenReadAsync();
        using var destino = File.Create(ruta);
        await origen.CopyToAsync(destino);
        return ruta;
    }


}