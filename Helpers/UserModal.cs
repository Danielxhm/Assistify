using AntdUI;
using Assistify.Modelos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Assistify.Helpers
{
    public partial class UserModal : UserControl
    {
        public Usuario UsuarioEditado { get; private set; }
        private readonly bool _modoAgregar;

        public UserModal(Usuario? usuario)
        {
            InitializeComponent();

            _modoAgregar = usuario == null;

            UsuarioEditado = _modoAgregar
                ? new Usuario()
                : ClonarUsuario(usuario!);

            
            CargarDepartamentos();
            CargarDatosUsuario();
        }
        private void CargarDepartamentos()
        {
            using var db = new AssistifyContext();

            // Corregir la ambigüedad especificando el namespace de AntdUI
            var deptos = new AntdUI.BaseCollection();

            foreach (var d in db.Departamentos.OrderBy(x => x.Nombre))
            {
                // Aunque SelectItem probablemente no sea ambiguo, es una buena 
                // práctica calificarlo también si se trabaja con namespaces en conflicto.
                deptos.Add(new AntdUI.SelectItem(d.Nombre, d.DepartamentoId));
            }

            selectDepto.Items = deptos;
        }




        private void CargarDatosUsuario()
        {
            if (_modoAgregar) return;

            inputCarnet.Text = UsuarioEditado.Carnet;
            inputNombre.Text = UsuarioEditado.Nombre;
            inputCorreo.Text = UsuarioEditado.Correo;
            inputTelefono.Text = UsuarioEditado.Telefono ?? "";

            selectDepto.SelectedValue = UsuarioEditado.DepartamentoId;
        }


        public bool ValidarYAplicarCambios()
        {
            if (string.IsNullOrWhiteSpace(inputCarnet.Text) ||
                string.IsNullOrWhiteSpace(inputNombre.Text) ||
                string.IsNullOrWhiteSpace(inputCorreo.Text))
            {
                Notification.warn(this.FindForm()!, "Campos obligatorios",
                    "Carnet, Nombre y Correo son requeridos.");
                return false;
            }

            if (_modoAgregar)
            {
                if (selectDepto.SelectedValue == null)
                {
                    Notification.warn(this.FindForm()!, "Departamento requerido",
                        "Seleccione un departamento.");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(inputPassword.Text))
                {
                    Notification.warn(this.FindForm()!, "Contraseña requerida",
                        "Debe ingresar una contraseña.");
                    return false;
                }
            }

            UsuarioEditado.Carnet = inputCarnet.Text.Trim();
            UsuarioEditado.Nombre = inputNombre.Text.Trim();
            UsuarioEditado.Correo = inputCorreo.Text.Trim();
            UsuarioEditado.Telefono = string.IsNullOrWhiteSpace(inputTelefono.Text)
                ? null
                : inputTelefono.Text.Trim();

            if (_modoAgregar)
                UsuarioEditado.DepartamentoId = int.Parse(selectDepto.SelectedValue!.ToString());

            if (!string.IsNullOrWhiteSpace(inputPassword.Text))
                UsuarioEditado.ContrasenaWhatsapp = inputPassword.Text.Trim();

            return true;
        }

        private Usuario ClonarUsuario(Usuario u)
        {
            return new Usuario
            {
                Carnet = u.Carnet,
                Nombre = u.Nombre,
                Correo = u.Correo,
                Telefono = u.Telefono,
                ContrasenaWhatsapp = u.ContrasenaWhatsapp,
                DepartamentoId = u.DepartamentoId
            };
        }
    

        // ====================== HANDLERS VACÍOS ======================
        private void inputNombre_TextChanged(object sender, EventArgs e) { }
        private void inputPassword_TextChanged(object sender, EventArgs e) { }
        private void inputCorreo_TextChanged(object sender, EventArgs e) { }
        private void inputTelefono_TextChanged(object sender, EventArgs e) { }
        private void inputCarnet_TextChanged(object sender, EventArgs e) { }
    }
}
