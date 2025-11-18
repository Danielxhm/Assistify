using AntdUI;
using Assistify.Modelos;
using System;
using System.Linq;
using System.Security.Cryptography; // Necesario para el Hashing
using System.Text; // Necesario para el Hashing
using System.Windows.Forms;

namespace Assistify.Helpers
{
    public partial class AgenteModal : UserControl
    {
        public Agente AgenteEditado { get; private set; }
        private readonly bool _modoAgregar;

        // 1. Constructor actualizado para aceptar un agente nulo
        public AgenteModal(Agente? agente)
        {
            InitializeComponent();

            _modoAgregar = agente == null;

            AgenteEditado = _modoAgregar
                ? new Agente() // Modo Agregar: crea un agente nuevo
                : ClonarAgente(agente!); // Modo Editar: clona el existente

            CargarRoles();
            CargarDatosAgente();
        }

        // 2. Cargar Roles (Asumiendo que tiene un control 'selectRol')
        private void CargarRoles()
        {
            try
            {
                using var db = new AssistifyContext();
                var roles = new AntdUI.BaseCollection();

                foreach (var rol in db.RolesAgentes.OrderBy(r => r.Nombre))
                {
                    roles.Add(new AntdUI.SelectItem(rol.Nombre, rol.RolId));
                }
                selectRol.Items = roles;
            }
            catch (Exception ex)
            {
                Notification.error(this.FindForm()!, "Error de DB", "No se pudieron cargar los roles: " + ex.Message);
            }
        }

        // 3. Cargar datos (solo en modo Editar)
        private void CargarDatosAgente()
        {
            if (_modoAgregar)
            {
                // En modo agregar, deshabilitamos la edición de rol 
                // si el usuario no tiene permisos, o lo dejamos habilitado.
                // Por ahora, lo dejamos habilitado.
                selectRol.Enabled = true;
                return;
            }

            // Modo Editar
            inputNombre.Text = AgenteEditado.Nombre;
            inputCorreo.Text = AgenteEditado.Correo;
            inputTelefono.Text = AgenteEditado.Telefono ?? "";
            inputNombre.Text = AgenteEditado.Usuario;

            // Asignamos el rol
            selectRol.SelectedValue = AgenteEditado.RolId;

            // En modo editar, no permitimos cambiar el usuario o el rol (generalmente)
            inputNombre.Enabled = false;
            selectRol.Enabled = false; // Opcional: decida si el rol se puede editar.

            // El campo de contraseña solo se usa para *cambiar* la contraseña
            inputPassword.PlaceholderText = "Dejar en blanco para no cambiar";
        }

        // 4. Método de Validación y Aplicación
        public bool ValidarYAplicarCambios()
        {
            // Validaciones comunes
            if (string.IsNullOrWhiteSpace(inputNombre.Text) ||
                string.IsNullOrWhiteSpace(inputCorreo.Text) ||
                string.IsNullOrWhiteSpace(inputNombre.Text))
            {
                Notification.warn(this.FindForm()!, "Campos obligatorios",
                    "Nombre, Correo y Usuario son requeridos.");
                return false;
            }

            if (_modoAgregar)
            {
                // Validaciones solo para modo "Agregar"
                if (selectRol.SelectedValue == null)
                {
                    Notification.warn(this.FindForm()!, "Rol requerido", "Debe seleccionar un rol.");
                    return false;
                }
                if (string.IsNullOrWhiteSpace(inputPassword.Text))
                {
                    Notification.warn(this.FindForm()!, "Contraseña requerida", "Debe ingresar una contraseña.");
                    return false;
                }
            }

            // Aplicar cambios
            AgenteEditado.Nombre = inputNombre.Text.Trim();
            AgenteEditado.Correo = inputCorreo.Text.Trim();
            AgenteEditado.Telefono = string.IsNullOrWhiteSpace(inputTelefono.Text) ? null : inputTelefono.Text.Trim();

            if (_modoAgregar)
            {
                AgenteEditado.Usuario = inputNombre.Text.Trim();
                AgenteEditado.RolId = (int)selectRol.SelectedValue!;
                AgenteEditado.ContrasenaHash = HashPassword(inputPassword.Text); // Hashing
                AgenteEditado.Activo = true; // Valor por defecto al crear
            }

            // Si se escribió algo en el password (en modo editar), actualizarlo
            if (!_modoAgregar && !string.IsNullOrWhiteSpace(inputPassword.Text))
            {
                AgenteEditado.ContrasenaHash = HashPassword(inputPassword.Text); // Hashing
            }

            return true;
        }

        // 5. Helper para Clonar
        private Agente ClonarAgente(Agente a)
        {
            return new Agente
            {
                AgenteId = a.AgenteId,
                Nombre = a.Nombre,
                Correo = a.Correo,
                Telefono = a.Telefono,
                RolId = a.RolId,
                Activo = a.Activo,
                Foto = a.Foto,
                Usuario = a.Usuario,
                ContrasenaHash = a.ContrasenaHash,
                // No clonamos las colecciones de navegación (Tickets, etc.)
            };
        }

        // 6. Helper de Hashing (¡IMPORTANTE PARA SEGURIDAD!)
        private string HashPassword(string password)
        {
            // Esta es una implementación simple de SHA256. 
            // En un entorno de producción, debería usar "salting" (salt).
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Dejé este handler vacío, pero puede eliminarlo si no lo usa.
        private void inputNombre_TextChanged(object sender, EventArgs e) { }
    }
}