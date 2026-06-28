using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using AlmacenesApp.Views;

namespace AlmacenesApp.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _usuario;
        private string _contrasena;
        private string _mensajeError;
        private bool _hayError;

        public string Usuario
        {
            get => _usuario;
            set => SetProperty(ref _usuario, value);
        }

        public string Contrasena
        {
            get => _contrasena;
            set => SetProperty(ref _contrasena, value);
        }

        public string MensajeError
        {
            get => _mensajeError;
            set => SetProperty(ref _mensajeError, value);
        }

        public bool HayError
        {
            get => _hayError;
            set => SetProperty(ref _hayError, value);
        }

        public ICommand IniciarSesionCommand { get; }

        // Usuarios válidos simulados
        private readonly Dictionary<string, string> _usuariosValidos = new()
        {
            { "admin", "1234" },
            { "empleado1", "abcd" },
            { "supervisor", "pass" }
        };

        public LoginViewModel()
        {
            IniciarSesionCommand = new Command(IniciarSesion);
        }

        private async void IniciarSesion()
        {
            HayError = false;
            MensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrWhiteSpace(Contrasena))
            {
                MensajeError = "Por favor ingresa usuario y contraseña.";
                HayError = true;
                return;
            }

            if (_usuariosValidos.TryGetValue(Usuario.ToLower(), out string passValida) && passValida == Contrasena)
            {
                // Login exitoso: navegar al inventario
                await Shell.Current.GoToAsync("//InventarioPage");
            }
            else
            {
                MensajeError = "Usuario o contraseña incorrectos.";
                HayError = true;
            }
        }
    }
}
