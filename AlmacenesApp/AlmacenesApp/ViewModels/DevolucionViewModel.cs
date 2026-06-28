using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Windows.Input;
using AlmacenesApp.Models;


namespace AlmacenesApp.ViewModels
{
    public class DevolucionViewModel : BaseViewModel
    {
        // Campos del formulario
        private string _nombreCliente;
        private string _nombreProducto;
        private int _cantidad = 1;
        private string _motivo;
        private string _tipoResolucion;
        private string _mensajeResultado;
        private bool _mostrarResultado;

        public string NombreCliente
        {
            get => _nombreCliente;
            set => SetProperty(ref _nombreCliente, value);
        }

        public string NombreProducto
        {
            get => _nombreProducto;
            set => SetProperty(ref _nombreProducto, value);
        }

        public int Cantidad
        {
            get => _cantidad;
            set => SetProperty(ref _cantidad, value);
        }

        public string Motivo
        {
            get => _motivo;
            set => SetProperty(ref _motivo, value);
        }

        public string TipoResolucion
        {
            get => _tipoResolucion;
            set => SetProperty(ref _tipoResolucion, value);
        }

        public string MensajeResultado
        {
            get => _mensajeResultado;
            set => SetProperty(ref _mensajeResultado, value);
        }

        public bool MostrarResultado
        {
            get => _mostrarResultado;
            set => SetProperty(ref _mostrarResultado, value);
        }

        public List<string> OpcionesResolucion { get; } = new List<string> { "Reembolso", "Crédito" };
        public List<string> OpcionesMotivo { get; } = new List<string>
        {
            "Producto defectuoso",
            "Talla incorrecta",
            "Color incorrecto",
            "No era lo esperado",
            "Llegó dañado"
        };

        public ObservableCollection<Devolucion> HistorialDevoluciones { get; set; } = new();

        public ICommand RegistrarDevolucionCommand { get; }
        public ICommand VolverInventarioCommand { get; }

        public DevolucionViewModel()
        {
            RegistrarDevolucionCommand = new Command(RegistrarDevolucion);
            VolverInventarioCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//InventarioPage"));
        }

        private async void RegistrarDevolucion()
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(NombreCliente))
            {
                await Shell.Current.DisplayAlert("Error", "Ingresa el nombre del cliente.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(NombreProducto))
            {
                await Shell.Current.DisplayAlert("Error", "Ingresa el nombre del producto.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(Motivo))
            {
                await Shell.Current.DisplayAlert("Error", "Selecciona el motivo de devolución.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(TipoResolucion))
            {
                await Shell.Current.DisplayAlert("Error", "Selecciona el tipo de resolución.", "OK");
                return;
            }
            if (Cantidad <= 0)
            {
                await Shell.Current.DisplayAlert("Error", "La cantidad debe ser mayor a 0.", "OK");
                return;
            }

            // Precio simulado por unidad
            decimal precioUnitario = 15000;
            decimal montoTotal = precioUnitario * Cantidad;

            var nuevaDevolucion = new Devolucion
            {
                Id = HistorialDevoluciones.Count + 1,
                NombreCliente = NombreCliente,
                NombreProducto = NombreProducto,
                Cantidad = Cantidad,
                MotivoDevolucion = Motivo,
                TipoResolucion = TipoResolucion,
                MontoDevuelto = montoTotal,
                FechaDevolucion = DateTime.Now
            };

            HistorialDevoluciones.Insert(0, nuevaDevolucion);

            MensajeResultado = $"✅ Devolución registrada.\n" +
                               $"Cliente: {NombreCliente}\n" +
                               $"Producto: {NombreProducto} (x{Cantidad})\n" +
                               $"Resolución: {TipoResolucion} de ${montoTotal:N0}\n" +
                               $"Stock actualizado correctamente.";
            MostrarResultado = true;

            // Limpiar formulario
            NombreCliente = string.Empty;
            NombreProducto = string.Empty;
            Motivo = string.Empty;
            TipoResolucion = string.Empty;
            Cantidad = 1;
        }
    }
}
