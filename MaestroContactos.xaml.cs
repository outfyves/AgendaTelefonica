namespace AgendaTelefonica;

public partial class MaestroContactos : ContentPage
{
    private List<Contacto> contactos = new();
    public MaestroContactos()
	{
		InitializeComponent();
        CargarContactos();
    }
    private void CargarContactos()
    {
        contactos = new List<Contacto>
{
new Contacto { Nombre = "Ana Pérez", Telefono = "3001234567", Ocupacion = "Diseñadora" },
new Contacto { Nombre = "Carlos Gómez", Telefono = "3019876543", Ocupacion = "Ingeniero" }
};


        ListaContactos.ItemsSource = contactos;
    }


    private void AlBuscar(object sender, TextChangedEventArgs e)
    {
        var texto = e.NewTextValue.ToLower();
        ListaContactos.ItemsSource = string.IsNullOrWhiteSpace(texto)
        ? contactos
        : contactos.Where(c => c.Nombre.ToLower().Contains(texto));
    }


    private async void AlAgregarContacto(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ContactoNuevo());
    }


    private async void AlSeleccionarContacto(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Contacto contacto)
        {
            await Navigation.PushAsync(new ContactoDetalle(contacto, OnContactoEditado, OnContactoEliminado));ListaContactos.SelectedItem = null;
        }
    }

    private void OnContactoEditado(Contacto actualizado)
    {
        MainThread.BeginInvokeOnMainThread(async () => await DisplayAlert("", "Contacto actualizado.", "Aceptar"));
    }

    private void OnContactoEliminado(Contacto eliminado)
    {
        var item = contactos.FirstOrDefault(x => x.Id == eliminado.Id);
        if (item != null)
        {
            contactos.Remove(item);
        }
        MainThread.BeginInvokeOnMainThread(async () => await DisplayAlert("", "Contacto eliminado.", "Aceptar"));
    }

}