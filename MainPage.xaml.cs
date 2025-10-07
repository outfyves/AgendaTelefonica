using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using Microsoft.Maui.Storage;

namespace AgendaTelefonica;

public partial class MainPage : ContentPage
{
    ObservableCollection<Contacto> contactos = new();
    ObservableCollection<Contacto> filtrados = new();

    public MainPage()
    {
        InitializeComponent();
        ColeccionContactos.ItemsSource = filtrados;
        RefrescarFiltro();
    }

    void RefrescarFiltro(string q = "")
    {
        filtrados.Clear();
        var texto = (q ?? "").Trim().ToLower();
        var lista = string.IsNullOrEmpty(texto)
            ? contactos
            : contactos.Where(c =>
                (c.Nombre ?? "").ToLower().Contains(texto) ||
                (c.Ocupacion ?? "").ToLower().Contains(texto) ||
                (c.Telefono ?? "").Contains(texto));
        foreach (var c in lista) filtrados.Add(c);
        LabelNoData.IsVisible = filtrados.Count == 0;
    }

    private void AlBuscar(object sender, TextChangedEventArgs e) => RefrescarFiltro(e.NewTextValue);

    private void AlMostrarBottomSheet(object sender, EventArgs e)
    {
        LimpiarCamposBottomSheet();
        ContenedorBottomSheet.IsVisible = true;
    }

    private void AlCerrarBottomSheet(object sender, EventArgs e)
    {
        ContenedorBottomSheet.IsVisible = false;
    }

    private void LimpiarCamposBottomSheet()
    {
        EntradaNombre.Text = EntradaOcupacion.Text = EntradaTelefono.Text = EntradaDireccion.Text = EntradaCorreo.Text = string.Empty;
        ValNombre.IsVisible = ValTelefono.IsVisible = ValCorreo.IsVisible = false;
        ImagenPerfil.Source = null;
    }

    private void AlCambiarTelefono(object sender, TextChangedEventArgs e)
    {
        // Eliminar caracteres no numéricos en tiempo real
        var txt = Regex.Replace(e.NewTextValue ?? "", "[^0-9]", "");
        if (txt != e.NewTextValue) EntradaTelefono.Text = txt;
    }

    private async void AlSeleccionarFoto(object sender, EventArgs e)
    {
        var opt = await DisplayActionSheet("Foto", "Cancelar", null, "Cámara", "Galería");
        try
        {
            FileResult resultado = null;
            if (opt == "Cámara")
            {
                if (MediaPicker.Default.IsCaptureSupported) resultado = await MediaPicker.Default.CapturePhotoAsync();
                else { await DisplayAlert("Error", "Cámara no disponible", "OK"); return; }
            }
            else if (opt == "Galería") resultado = await MediaPicker.Default.PickPhotoAsync();

            if (resultado != null)
            {
                var nombre = System.IO.Path.Combine(FileSystem.CacheDirectory, resultado.FileName);
                using (var stream = await resultado.OpenReadAsync())
                using (var newStream = System.IO.File.OpenWrite(nombre)) await stream.CopyToAsync(newStream);
                ImagenPerfil.Source = ImageSource.FromFile(nombre);
            }
        }
        catch (Exception ex) { await DisplayAlert("Error", ex.Message, "OK"); }
    }

    bool ValidarCampos()
    {
        bool ok = true;
        ValNombre.IsVisible = ValTelefono.IsVisible = ValCorreo.IsVisible = false;

        if (string.IsNullOrWhiteSpace(EntradaNombre.Text)) { ValNombre.Text = "Este campo es requerido."; ValNombre.IsVisible = true; ok = false; }
        if (string.IsNullOrWhiteSpace(EntradaTelefono.Text) || !Regex.IsMatch(EntradaTelefono.Text, "^[0-9]{6,15}$")) { ValTelefono.Text = "Teléfono inválido."; ValTelefono.IsVisible = true; ok = false; }
        if (!string.IsNullOrWhiteSpace(EntradaCorreo.Text) && !Regex.IsMatch(EntradaCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { ValCorreo.Text = "Correo inválido."; ValCorreo.IsVisible = true; ok = false; }

        return ok;
    }

    private async void AlGuardarContacto(object sender, EventArgs e)
    {
        if (!ValidarCampos()) return;

        var c = new Contacto
        {
            Nombre = EntradaNombre.Text.Trim(),
            Ocupacion = EntradaOcupacion.Text.Trim(),
            Telefono = EntradaTelefono.Text.Trim(),
            Direccion = EntradaDireccion.Text.Trim(),
            Correo = EntradaCorreo.Text.Trim(),
            RutaFoto = ImagenPerfil.Source is FileImageSource fs ? fs.File : ImagenPerfil.Source?.ToString()
        };

        contactos.Add(c);
        RefrescarFiltro(BarraBusqueda.Text);
        ContenedorBottomSheet.IsVisible = false;
        MostrarToast("Contacto agregado.");
    }

    private async void AlSeleccionarContacto(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection?.FirstOrDefault() is Contacto c)
        {
            await Navigation.PushAsync(new ContactoDetalle(c, OnContactoEditado, OnContactoEliminado));
            ((CollectionView)sender).SelectedItem = null;
        }
    }

    private void OnContactoEditado(Contacto actualizado)
    {
        RefrescarFiltro(BarraBusqueda.Text);
        MostrarToast("Contacto actualizado.");
    }

    private void OnContactoEliminado(Contacto eliminado)
    {
        var item = contactos.FirstOrDefault(x => x.Id == eliminado.Id);
        if (item != null) contactos.Remove(item);
        RefrescarFiltro(BarraBusqueda.Text);
        MostrarToast("Contacto eliminado.");
    }

    private async void AlMenuContacto(object sender, EventArgs e)
    {
        if ((sender as ImageButton).CommandParameter is Contacto c)
        {
            var opt = await DisplayActionSheet(c.Nombre, "Cancelar", null, "Llamar", "Mensaje", "Editar", "Eliminar");
            switch (opt)
            {
                case "Llamar": await Launcher.OpenAsync(new Uri($"tel:{c.Telefono}")); break;
                case "Mensaje": await Launcher.OpenAsync(new Uri($"sms:{c.Telefono}")); break;
                case "Editar": await Navigation.PushAsync(new ContactoEditar(c, OnContactoEditado)); break;
                case "Eliminar":
                    var ok = await DisplayAlert("Eliminar", $"Eliminar {c.Nombre}?", "Sí", "No");
                    if (ok) { contactos.Remove(c); RefrescarFiltro(BarraBusqueda.Text); MostrarToast("Contacto eliminado."); }
                    break;
            }
        }
    }

    // Toast
    private void MostrarToast(string mensaje)
    {
        ToastLabel.Text = mensaje;
        ToastFrame.Opacity = 0;
        ToastFrame.IsVisible = true;
        ToastFrame.FadeTo(1, 200);
        Device.StartTimer(TimeSpan.FromSeconds(2.2), () =>
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await ToastFrame.FadeTo(0, 200);
                ToastFrame.IsVisible = false;
            });
            return false;
        });
    }
}
