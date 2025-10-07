using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AgendaTelefonica
{
    public class Contacto : INotifyPropertyChanged
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        string _nombre;
        public string Nombre { get => _nombre; set { _nombre = value; OnPropertyChanged(); } }

        string _ocupacion;
        public string Ocupacion { get => _ocupacion; set { _ocupacion = value; OnPropertyChanged(); } }

        string _telefono;
        public string Telefono { get => _telefono; set { _telefono = value; OnPropertyChanged(); } }

        string _direccion;
        public string Direccion { get => _direccion; set { _direccion = value; OnPropertyChanged(); } }

        string _correo;
        public string Correo { get => _correo; set { _correo = value; OnPropertyChanged(); } }

        string _rutaFoto;
        public string RutaFoto { get => _rutaFoto; set { _rutaFoto = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }


}
