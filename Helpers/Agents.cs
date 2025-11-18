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
    public partial class Agents : UserControl
    {
        private TicketsTable servicio;
        private bool isLoaded = false;
        public event EventHandler? AgenteEliminado;
        public event EventHandler? AgenteActualizado;
        public Agents()
        {
            InitializeComponent();

            servicio = new TicketsTable();
            servicio.OnEditarAgente += ManejarEditar;
            servicio.OnEliminarAgente += ManejarEliminar;

        }

        private void Agents_Load(object sender, EventArgs e)
        {
            if (isLoaded) return;
            AntdUI.Localization.SetLanguage("es-ES");

            //  Configurar columnas para el modo "agentes"
            servicio.ConfigurarColumnas(table1, "agentes");
            // Configurar eventos
            pagination1.ValueChanged += pagination1_ValueChanged;
            pagination1.ShowTotalChanged += pagination1_ShowTotalChanged;
            checkbox1.CheckedChanged += checkbox1_CheckedChanged;


            try
            {
                pagination1.PageSize = 10;
                using (var db = new AssistifyContext())
                {
                    pagination1.Total = db.Agentes.Count();
                }
                pagination1.Current = 1;

                // Cargar primera página
                servicio.CargarAgentesPaginado(table1, pagination1.Current, pagination1.PageSize);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al configurar paginación: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            isLoaded = true;

            // Cargar la primera página de Agentes
            servicio.CargarAgentesPaginado(table1, pagination1.Current, pagination1.PageSize);
        }

        private void pagination1_ValueChanged(object sender, PagePageEventArgs e)
        {
            if (checkbox1 == null || !checkbox1.Checked)
            {
                // Cargar la página seleccionada de Agentes
                servicio.CargarAgentesPaginado(table1, e.Current, e.PageSize);
            }
        }

        private string pagination1_ShowTotalChanged(object sender, PagePageEventArgs e)
        {
            return $"Total: {e.Total} agentes, {e.PageTotal} páginas";
        }

        private void checkbox1_CheckedChanged(object sender, BoolEventArgs e)
        {
            // Pasa los métodos de carga de Agentes
            TicketsTable.checkbox(e, table1, pagination1,
                servicio.CargarTodosLosAgentes,
                servicio.CargarAgentesPaginado);
        }



        private void table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {
            // 1. e.Record es el objeto de la fila (tu Agente)
            if (e.Record is Agente agente)
            {
                //  e.Btn es el botón en el que se hizo clic.
                // e.Btn.Id es la propiedad que almacena "editar" o "eliminar".

                switch (e.Btn.Id)
                {
                    case "editar":
                        ManejarEditar(agente);
                        break;
                    case "eliminar":
                        ManejarEliminar(agente);
                        break;
                }
            }
        }

        private void ManejarEditar(Agente agente)
        {
            var modalForm = new AgenteModal(agente);
            var config = new Modal.Config(this.FindForm()!, "Editar Agente", modalForm)
            {
                // El 'OnOk' se ejecuta en un subproceso
                OnOk = (modal) => // 'modal' es Modal.Config, NO un control
                {
                    Agente agenteActualizado = null;

                    // OBTENER DATOS (Debe ser en el hilo de UI)
                    // Usamos 'this.Invoke' (refiriéndonos a Agents.cs)
                    this.Invoke(new Action(() =>
                    {
                        modalForm.ValidarYAplicarCambios();
                        agenteActualizado = modalForm.AgenteEditado;
                    }));

                    if (agenteActualizado == null) return false;

                    // GUARDAR EN DB (Se ejecuta en el subproceso)
                    try
                    {
                        using (var db = new AssistifyContext())
                        {
                            db.Agentes.Update(agenteActualizado);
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
                        Notification.success(this.FindForm()!, "Guardado", "Agente actualizado correctamente.");
                        servicio.CargarAgentesPaginado(table1, pagination1.Current, pagination1.PageSize);
                        AgenteActualizado?.Invoke(this, EventArgs.Empty);
                    }));

                    return true; // Cierra el modal
                }
            };
            Modal.open(config);
        }

        private void ManejarEliminar(Agente agente)
        {
            var config = new Modal.Config(this.FindForm()!, $"¿Seguro que deseas eliminar a {agente.Nombre}?", "Confirmar eliminación", TType.Warn)
            {
                OkText = "Eliminar",
                OkType = TTypeMini.Error,
                CancelText = "Cancelar",
                OnOk = (modal) => // 'modal' se ejecutará en un subproceso
                {
                    try
                    {
                        bool tieneTicketsAbiertos = false;
                        int totalAgentes = 0;

                        // LÓGICA DE DB (Se ejecuta en el subproceso)
                        using (var db = new AssistifyContext())
                        {
                            // ... (tu lógica de validación y eliminación de DB) ...
                            string estadoCerrado = "Cerrado";
                            tieneTicketsAbiertos = db.TicketsSoportes
                                .Any(t => t.AgenteAsignado == agente.AgenteId && t.Estado != estadoCerrado);

                            if (!tieneTicketsAbiertos)
                            {
                                var ticketsDelAgente = db.TicketsSoportes
                                    .Where(t => t.AgenteAsignado == agente.AgenteId)
                                    .ToList();
                                if (ticketsDelAgente.Any())
                                {
                                    foreach (var ticket in ticketsDelAgente)
                                    {
                                        ticket.AgenteAsignado = null;
                                    }
                                }
                                var agenteDb = db.Agentes.Find(agente.AgenteId);
                                if (agenteDb != null)
                                {
                                    db.Agentes.Remove(agenteDb);
                                }
                                db.SaveChanges();
                                totalAgentes = db.Agentes.Count();
                            }
                        }

                        // LÓGICA DE UI (Debe ser en el hilo de UI)
                        // Usamos 'this.Invoke' (refiriéndonos a Agents.cs)
                        this.Invoke(new Action(() =>
                        {
                            if (tieneTicketsAbiertos)
                            {
                                Notification.warn(this.FindForm()!, "Eliminación bloqueada", $"{agente.Nombre} aún tiene tickets abiertos y no puede ser eliminado.");
                            }
                            else
                            {
                                Notification.success(this.FindForm()!, "Eliminado", $"{agente.Nombre} ha sido eliminado.");
                                pagination1.Total = totalAgentes;
                                servicio.CargarAgentesPaginado(table1, pagination1.Current, pagination1.PageSize);
                                AgenteEliminado?.Invoke(this, EventArgs.Empty);
                            }
                        }));

                        return !tieneTicketsAbiertos;
                    }
                    catch (Exception ex)
                    {
                        // MOSTRAR ERROR (Debe ser en el hilo de UI)
                        this.Invoke(new Action(() =>
                        {
                            string errorMessage = ex.Message + (ex.InnerException != null ? $"\n\nInnerException: {ex.InnerException.Message}" : "");
                            Notification.error(this.FindForm()!, "Error", $"No se pudo eliminar. {errorMessage}");
                        }));
                        return false;
                    }
                }
            };
            Modal.open(config);
        }
        private void table1_RowPaint(object sender, TablePaintRowEventArgs e)
        {

        }

        private void table1_CellClick(object sender, TableClickEventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Usamos el modal refactorizado, pasando 'null'
            var modalForm = new AgenteModal(null);

            var config = new Modal.Config(this.FindForm()!, "Agregar Agente", modalForm)
            {
                OnOk = (modal) =>
                {
                    Agente nuevoAgente = null;
                    bool validacionExitosa = false;

                    this.Invoke(new Action(() =>
                    {
                        // Usamos el nuevo método de validación
                        if (modalForm.ValidarYAplicarCambios())
                        {
                            nuevoAgente = modalForm.AgenteEditado;
                            validacionExitosa = true;
                        }
                    }));

                    if (!validacionExitosa) return false; // Detener si la validación falló

                    try
                    {
                        // Lógica de DB
                        using (var db = new AssistifyContext())
                        {
                            db.Agentes.Add(nuevoAgente); // Guardar Agente
                            db.SaveChanges();
                        }
                    }
                    catch (Exception ex)
                    {
                        this.Invoke(new Action(() =>
                        {
                            // Manejo de errores (ej. Usuario duplicado)
                            Notification.error(this.FindForm()!, "Error", $"No se pudo agregar: {ex.Message}");
                        }));
                        return false;
                    }

                    // Lógica de UI (Éxito)
                    this.Invoke(new Action(() =>
                    {
                        Notification.success(this.FindForm()!, "Agregado", "Agente agregado correctamente.");

                        int paginaActual = pagination1.Current;
                        int totalPaginasAntes = pagination1.PageTotal;

                        // Actualizar paginación
                        pagination1.Total += 1;

                        int ultimaPaginaNueva = pagination1.PageTotal;

                        if (paginaActual == totalPaginasAntes && ultimaPaginaNueva > totalPaginasAntes)
                        {
                            // Si estábamos en la última página y se creó una nueva, ir a ella
                            pagination1.Current = ultimaPaginaNueva;
                        }
                        else
                        {
                            // Si no, solo recargar la página actual
                            servicio.CargarAgentesPaginado(table1, pagination1.Current, pagination1.PageSize);
                        }

                        // Disparar evento por si otra parte de la UI necesita saber del nuevo agente
                        AgenteActualizado?.Invoke(this, EventArgs.Empty);
                    }));

                    return true;
                }
            };

            Modal.open(config);
        }
    }
}
