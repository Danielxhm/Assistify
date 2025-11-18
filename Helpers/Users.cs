using AntdUI;
using Assistify.Modelos;
using Assistify.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assistify.Helpers
{
    public partial class Users : UserControl
    {
        private TicketsTable servicio;
        public Users()
        {
            InitializeComponent();
            servicio = new TicketsTable();
        }
        private void Users_Load(object sender, EventArgs e)
        {
            AntdUI.Localization.SetLanguage("es-ES");
            //  Configurar columnas para el modo "usuarios"
            servicio.ConfigurarColumnas(tableUser, "usuarios");
            // Configurar eventos
            pagination1.ValueChanged += pagination1_ValueChanged;
            pagination1.ShowTotalChanged += pagination1_ShowTotalChanged;
            checkbox1.CheckedChanged += checkbox1_CheckedChanged;


            try
            {
                pagination1.PageSize = 10;
                using (var db = new AssistifyContext())
                {
                    pagination1.Total = db.Usuarios.Count();
                }
                pagination1.Current = 1;

                // Cargar primera página
                servicio.CargarUsuariosPaginado(tableUser, pagination1.Current, pagination1.PageSize);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al configurar paginación: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            // Cargar la primera página de Usuarios
            servicio.CargarUsuariosPaginado(tableUser, pagination1.Current, pagination1.PageSize);

        }


        private void tableUser_CellClick(object sender, AntdUI.TableClickEventArgs e)
        {

        }

        private void pagination1_ValueChanged(object sender, AntdUI.PagePageEventArgs e)
        {
            if (checkbox1 == null || !checkbox1.Checked)
            {
                // Cargar la página seleccionada de Agentes
                servicio.CargarUsuariosPaginado(tableUser, e.Current, e.PageSize);
            }
        }

        private string pagination1_ShowTotalChanged(object sender, AntdUI.PagePageEventArgs e)
        {
            return $"Total: {e.Total} usuarios, {e.PageTotal} páginas";
        }

        private void tableUser_CellButtonClick(object sender, AntdUI.TableButtonEventArgs e)
        {
            // 1. e.Record es el objeto de la fila (tu Agente)
            if (e.Record is Usuario usuario)
            {
                //  e.Btn es el botón en el que se hizo clic.
                // e.Btn.Id es la propiedad que almacena "editar" o "eliminar".

                switch (e.Btn.Id)
                {
                    case "editar":
                        ManejarEditar(usuario);
                        break;
                    case "eliminar":
                        ManejarEliminar(usuario);
                        break;
                }
            }
        }

        private void ManejarEditar(Usuario usuario)
        {
            var modalForm = new UserModal(usuario);
            var config = new Modal.Config(this.FindForm()!, "Editar Usuario", modalForm)
            {
                // El 'OnOk' se ejecuta en un subproceso
                OnOk = (modal) => // 'modal' es Modal.Config, NO un control
                {
                    Usuario usuarioActualizado = null;

                    // OBTENER DATOS (Debe ser en el hilo de UI)
                    // Usamos 'this.Invoke' (refiriéndonos a Agents.cs)
                    this.Invoke(new Action(() =>
                    {
                        modalForm.ValidarYAplicarCambios();
                        usuarioActualizado = modalForm.UsuarioEditado;
                    }));

                    if (usuarioActualizado == null) return false;

                    // GUARDAR EN DB (Se ejecuta en el subproceso)
                    try
                    {
                        using (var db = new AssistifyContext())
                        {
                            db.Usuarios.Update(usuarioActualizado);
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        //  MOSTRAR ERROR (Debe ser en el hilo de UI)
                        this.Invoke(new Action(() =>
                        {
                            Notification.error(this.FindForm()!, "Error", $"No se pudo guardar: {ex.Message}");
                        }));
                        return false;
                    }

                    //  MOSTRAR ÉXITO Y REFRESCAR (Debe ser en el hilo de UI)
                    this.Invoke(new Action(() =>
                    {
                        Notification.success(this.FindForm()!, "Guardado", "Usuario actualizado correctamente.");
                        servicio.CargarUsuariosPaginado(tableUser, pagination1.Current, pagination1.PageSize);

                    }));

                    return true; // Cierra el modal
                }
            };
            Modal.open(config);
        }

        private void ManejarEliminar(Usuario usuario)
        {
            // 1. Confirmación (esto se mantiene)
            var config = new Modal.Config(this.FindForm()!, $"¿Seguro que deseas eliminar a {usuario.Nombre}?", "Confirmar eliminación", TType.Warn)
            {
                OkText = "Eliminar",
                OkType = TTypeMini.Error,
                CancelText = "Cancelar",
                OnOk = (modal) => // Se ejecuta en un subproceso
                {
                    try
                    {
                        int totalUsuarios = 0;

                        // LÓGICA DE DB (Subproceso)
                        using (var db = new AssistifyContext())
                        {
                            // --- ¡CORRECCIÓN APLICADA! ---
                            // 1. Buscar y eliminar todos los tickets CREADOS por este usuario,
                            //    usando el NÚMERO DE TELÉFONO como enlace.
                            var ticketsDelUsuario = db.TicketsSoportes
                                .Where(t => t.TelefonoUsuario == usuario.Telefono) // <-- ESTA ES LA LÍNEA CORREGIDA
                                .ToList();

                            if (ticketsDelUsuario.Any())
                            {
                                // Borra todos los tickets encontrados
                                db.TicketsSoportes.RemoveRange(ticketsDelUsuario);
                            }

                            // 2. Buscar y eliminar al Usuario
                            //    (Usamos .Find() porque ya confirmamos que 'Carnet' es la Clave Primaria)
                            var usuarioDb = db.Usuarios.Find(usuario.Carnet);

                            if (usuarioDb != null)
                            {
                                db.Usuarios.Remove(usuarioDb);
                            }
                            else
                            {
                                throw new Exception("El usuario ya no existe en la base de datos.");
                            }

                            // 3. Guardar cambios (borra tickets y usuario)
                            db.SaveChanges();
                            totalUsuarios = db.Usuarios.Count(); // Contar Usuarios
                        }

                        // LÓGICA DE UI (Hilo de UI)
                        this.Invoke(new Action(() =>
                        {
                            // Notificación de éxito
                            Notification.success(this.FindForm()!, "Eliminado", $"{usuario.Nombre} ha sido eliminado y todos sus tickets fueron borrados.");

                            // Actualizar paginación con el total de usuarios
                            pagination1.Total = totalUsuarios;

                            // Asegúrate que este método exista en tu clase 'servicio'
                            servicio.CargarUsuariosPaginado(tableUser, pagination1.Current, pagination1.PageSize);

                        }));

                        return true; // Éxito
                    }
                    catch (Exception ex)
                    {
                        // MOSTRAR ERROR (Hilo de UI)
                        this.Invoke(new Action(() =>
                        {
                            string errorMessage = ex.Message + (ex.InnerException != null ? $"\n\nInnerException: {ex.InnerException.Message}" : "");
                            Notification.error(this.FindForm()!, "Error", $"No se pudo eliminar. {errorMessage}");
                        }));
                        return false; // Fallo
                    }
                }
            };
            Modal.open(config);
        }
        private void checkbox1_CheckedChanged(object sender, BoolEventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var modalForm = new UserModal(null);
            var config = new Modal.Config(this.FindForm()!, "Agregar Usuario", modalForm)
            {
                OnOk = (modal) =>
                {
                    Usuario nuevoUsuario = null;
                    bool validacionExitosa = false; // <-- Variable para rastrear la validación

                    this.Invoke(new Action(() =>
                    {
                        // Validar primero
                        if (modalForm.ValidarYAplicarCambios())
                        {
                            nuevoUsuario = modalForm.UsuarioEditado;
                            validacionExitosa = true;
                        }
                        // Si la validación falla, validacionExitosa es false
                    }));

                    // Si la validación falló en el hilo de UI, detenemos el OnOk
                    if (!validacionExitosa) return false;

                    try
                    {
                        using (var db = new AssistifyContext())
                        {
                            db.Usuarios.Add(nuevoUsuario);
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        this.Invoke(new Action(() =>
                        {
                            Notification.error(this.FindForm()!, "Error", $"No se pudo agregar: {ex.Message}");
                        }));
                        return false;
                    }

                    // =======================================================
                    //                INICIO DE LA SOLUCIÓN
                    // =======================================================
                    this.Invoke(new Action(() =>
                    {
                        Notification.success(this.FindForm()!, "Agregado", "Usuario agregado correctamente.");

                        // 1. Obtenemos la página actual ANTES de actualizar el total
                        int paginaActual = pagination1.Current;
                        int totalPaginasAntes = pagination1.PageTotal;

                        // 2. Actualizamos el conteo total. Esto recalcula PageTotal.
                        pagination1.Total += 1;

                        // 3. Calculamos la nueva última página
                        int ultimaPaginaNueva = pagination1.PageTotal;

                        if (paginaActual == totalPaginasAntes && ultimaPaginaNueva > totalPaginasAntes)
                        {
                            // CASO A: Estábamos en la última página y se creó una nueva.
                            // Navegamos a la nueva última página.
                            // Esto disparará 'pagination1_ValueChanged' automáticamente.
                            pagination1.Current = ultimaPaginaNueva;
                        }
                        else
                        {
                            // CASO B: No estábamos en la última página, o no se creó una página nueva.
                            // Simplemente recargamos la página actual (donde el usuario estaba).
                            // Si usted DESEA ir a la última página SIEMPRE, 
                            // simplemente reemplace esta sección con:
                            // pagination1.Current = ultimaPaginaNueva;
                            // (Pero recargar la actual es menos intrusivo si el usuario no estaba en la última)

                            // Recargamos manualmente la página actual.
                            servicio.CargarUsuariosPaginado(tableUser, pagination1.Current, pagination1.PageSize);
                        }
                    }));
                    // =======================================================
                    //                 FIN DE LA SOLUCIÓN
                    // =======================================================
                    return true;
                }
            };
            Modal.open(config);
        }
    }
}
