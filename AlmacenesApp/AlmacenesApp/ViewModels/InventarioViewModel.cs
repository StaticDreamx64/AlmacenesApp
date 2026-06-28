using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Windows.Input;
using AlmacenesApp.Models;


namespace AlmacenesApp.ViewModels
{
    public class InventarioViewModel : BaseViewModel
    {
        private string _textoBusqueda;
        private ObservableCollection<Producto> _productosFiltrados;

        public ObservableCollection<Producto> Productos { get; set; }

        public ObservableCollection<Producto> ProductosFiltrados
        {
            get => _productosFiltrados;
            set => SetProperty(ref _productosFiltrados, value);
        }

        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                SetProperty(ref _textoBusqueda, value);
                FiltrarProductos();
            }
        }

        public ICommand IrADevolucionesCommand { get; }

        public InventarioViewModel()
        {
            IrADevolucionesCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//DevolucionPage"));

            CargarProductos();
            ProductosFiltrados = new ObservableCollection<Producto>(Productos);
        }

        private void CargarProductos()
        {
            Productos = new ObservableCollection<Producto>
            {
                new Producto { Id = 1, Nombre = "Polera Básica", Talla = "M", Color = "Blanco", Precio = 9990, Stock = 25, Categoria = "Ropa" },
                new Producto { Id = 2, Nombre = "Polera Básica", Talla = "L", Color = "Negro", Precio = 9990, Stock = 18, Categoria = "Ropa" },
                new Producto { Id = 3, Nombre = "Jeans Slim", Talla = "32", Color = "Azul", Precio = 29990, Stock = 12, Categoria = "Ropa" },
                new Producto { Id = 4, Nombre = "Jeans Slim", Talla = "34", Color = "Negro", Precio = 29990, Stock = 8, Categoria = "Ropa" },
                new Producto { Id = 5, Nombre = "Zapatilla Running", Talla = "42", Color = "Rojo", Precio = 49990, Stock = 5, Categoria = "Calzado" },
                new Producto { Id = 6, Nombre = "Zapatilla Running", Talla = "43", Color = "Blanco", Precio = 49990, Stock = 3, Categoria = "Calzado" },
                new Producto { Id = 7, Nombre = "Chaqueta Invierno", Talla = "S", Color = "Gris", Precio = 59990, Stock = 7, Categoria = "Ropa" },
                new Producto { Id = 8, Nombre = "Gorro Lana", Talla = "Único", Color = "Verde", Precio = 7990, Stock = 30, Categoria = "Accesorios" },
                new Producto { Id = 9, Nombre = "Bufanda", Talla = "Único", Color = "Rojo", Precio = 6990, Stock = 22, Categoria = "Accesorios" },
                new Producto { Id = 10, Nombre = "Pantalón Cargo", Talla = "M", Color = "Beige", Precio = 24990, Stock = 15, Categoria = "Ropa" },
            };
        }

        private void FiltrarProductos()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                ProductosFiltrados = new ObservableCollection<Producto>(Productos);
                return;
            }

            var filtro = TextoBusqueda.ToLower();
            var resultado = Productos.Where(p =>
                p.Nombre.ToLower().Contains(filtro) ||
                p.Color.ToLower().Contains(filtro) ||
                p.Talla.ToLower().Contains(filtro) ||
                p.Categoria.ToLower().Contains(filtro));

            ProductosFiltrados = new ObservableCollection<Producto>(resultado);
        }
    }
}
