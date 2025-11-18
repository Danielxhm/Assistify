using Assistify.Modelos;
using Assistify.Services;
using Assistify.Views;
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


    public partial class AllTicketsAgente : UserControl
    {
        // Campos 
        private BindingList<TicketsSoporte> listaDeTickets = new BindingList<TicketsSoporte>();
        private TicketsTableAgent servicio;
        private readonly int _agenteId;
        public AllTicketsAgente(int agenteId)
        {
            InitializeComponent();
            this._agenteId = agenteId; // Guardamos el ID
            servicio = new TicketsTableAgent();

            // Suscripción de eventos (Evitando duplicados con -=)
            if (checkSortOrder != null)
            {
                checkSortOrder.CheckedChanged -= checkSortOrder_CheckedChanged;
                checkSortOrder.CheckedChanged += checkSortOrder_CheckedChanged;
            }

            if (checkBordered != null)
            {
                checkBordered.CheckedChanged -= checkBordered_CheckedChanged;
                checkBordered.CheckedChanged += checkBordered_CheckedChanged;
            }

            if (checkbox1 != null)
            {
                checkbox1.CheckedChanged -= checkbox1_CheckedChanged;
                checkbox1.CheckedChanged += checkbox1_CheckedChanged;
            }
        }

        private void AllTicketsAgente_Load(object sender, EventArgs e)
        {
            AntdUI.Localization.SetLanguage("es-ES");

            // Configuramos columnas con "detallado" para que entre en el ELSE de tu configuración
            servicio.ConfigurarColumnas(table2, "detallado");

            try
            {
                pagination1.PageSize = 11;

                using (var db = new AssistifyContext())
                {
                    // Filtramos el total SOLO para este agente
                    pagination1.Total = db.TicketsSoportes.Count(t => t.AgenteAsignado == _agenteId);
                }
                pagination1.Current = 1;

                // Suscribir eventos de paginación
                pagination1.ValueChanged -= pagination1_ValueChanged;
                pagination1.ValueChanged += pagination1_ValueChanged;

                pagination1.ShowTotalChanged -= pagination1_ShowTotalChanged;
                pagination1.ShowTotalChanged += pagination1_ShowTotalChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error configurando paginación: " + ex.Message);
                return;
            }

            // Carga inicial pasando el ID del agente
            servicio.DatosPaginadosAgent(table2, pagination1.Current, pagination1.PageSize, _agenteId);
        }

        public void RefrescarDatos()
        {
            if (servicio != null && pagination1 != null)
            {
                // Recargar datos paginados con el ID
                servicio.DatosPaginadosAgent(table2, pagination1.Current, pagination1.PageSize, _agenteId);

                try
                {
                    using (var db = new AssistifyContext())
                    {
                        // Actualizar conteo total
                        pagination1.Total = db.TicketsSoportes.Count(t => t.AgenteAsignado == _agenteId);
                    }
                }
                catch { }
            }
        }

        private void pagination1_ValueChanged(object sender, AntdUI.PagePageEventArgs e)
        {
            // Solo paginar si NO estamos viendo "Todos"
            if (checkbox1 == null || !checkbox1.Checked)
            {
                servicio.DatosPaginadosAgent(table2, e.Current, e.PageSize, _agenteId);
            }
        }

        private string pagination1_ShowTotalChanged(object sender, AntdUI.PagePageEventArgs e)
        {
            return $"Total: {e.Total} registros, {e.PageTotal} páginas";
        }

        private void checkbox1_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            TicketsTableAgent.checkboxAgent(
                e,
                table2,
                pagination1,
                (t) => servicio.TodosLosDatosAgent(t, _agenteId),          // Cargar todos
                (t, p, s) => servicio.DatosPaginadosAgent(t, p, s, _agenteId) // Cargar paginados
            );
        }

        private void filtro_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            TicketsTable.AplicarFiltros(table2, e.Value);
        }

        private void checkSortOrder_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            foreach (var columna in table2.Columns)
            {
                // Ajusta estas claves según tus columnas reales del modo "detallado"
                switch (columna.Key)
                {
                    case "FechaCreacion":
                    case "Categoria":
                    case "EstadoBadge":
                    case "GravedadBadge":
                        columna.SortOrder = e.Value;
                        break;
                }
            }
        }

        private void checkBordered_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            table2.Bordered = e.Value;
        }

        // --- Acciones de la Tabla (Borrar / Cerrar) ---

        private void CerrarTicket(TicketsSoporte ticket)
        {
            using (var db = new AssistifyContext())
            {
                var ticketDb = db.TicketsSoportes.FirstOrDefault(t => t.IdTicket == ticket.IdTicket);
                if (ticketDb != null)
                {
                    ticketDb.Estado = "Cerrado";
                    ticketDb.FechaCierre = DateTime.Now;
                    db.SaveChanges();
                }
            }
            ticket.Estado = "Cerrado";
            ticket.FechaCierre = DateTime.Now;
            table2.Refresh();
            ActualizarDashboardPadre();
        }

        private void BorrarTicket(TicketsSoporte ticket)
        {
            using (var db = new AssistifyContext())
            {
                var ticketDb = db.TicketsSoportes.FirstOrDefault(t => t.IdTicket == ticket.IdTicket);
                if (ticketDb == null) return;

                try
                {
                    db.TicketsSoportes.Remove(ticketDb);
                    db.SaveChanges();

                    // Refrescar la tabla visualmente
                    // Si está activado "Ver todos", recargamos todo, si no, la página
                    if (checkbox1.Checked)
                        servicio.TodosLosDatosAgent(table2, _agenteId);
                    else
                        servicio.DatosPaginadosAgent(table2, pagination1.Current, pagination1.PageSize, _agenteId);

                    // Actualizar contadores del dashboard principal
                    ActualizarDashboardPadre();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al borrar: {ex.Message}\n\nDetalle: {ex.InnerException?.Message}");
                }
            }
        }

        // Helper para actualizar la ventana principal (Agentes.cs)
        private void ActualizarDashboardPadre()
        {
            // Buscamos la ventana 'Agentes' en lugar de 'Admin'
            var agentesVentana = Application.OpenForms.OfType<Agentes>().FirstOrDefault();
            if (agentesVentana != null)
            {
                agentesVentana.ConteoPendientes();
                agentesVentana.ConteoResueltos();
                agentesVentana.TicktNuevos();
            }
        }

        private void table2_CellButtonClick(object sender, AntdUI.TableButtonEventArgs e)
        {
            // Llamamos al helper genérico, pasando los métodos locales
            TicketsTableAgent.BotonesTable<TicketsSoporte>(table2, e, cerrarTicket: CerrarTicket, borrarTicket: BorrarTicket);

            // Lógica de descarga
            if (e.Record is TicketsSoporte ticket && e.Btn.Id == "download")
            {
                e.Btn.Enabled = false;
                UIAnimations.EjecutarAnimacionDescarga(table2, e.RowIndex, () =>
                {
                    e.Btn.Enabled = true;
                    // DescargarAdjuntos(ticket); // Tu lógica aquí
                    AntdUI.Message.success(this.FindForm(), "Descarga completada");
                });
            }
        }

        private void table2_RowPaint(object sender, AntdUI.TablePaintRowEventArgs e)
        {
            UIAnimations.PintarProgreso(table2, e);
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            var seleccion = select1.Text;
            var btn = sender as AntdUI.Button;
            if (btn != null) btn.Loading = true;

            try
            {
                switch (seleccion)
                {
                    case "Rendimiento de agentes":
                        await ReportServices.GenerarReporteRendimientoAgentesAsync();
                        break;

                    case "Volumen de tickets por categoria":
                        await ReportServices.GenerarReporteVolumenCategoriaAsync();
                        break;

                    default:
                        AntdUI.Message.warn(this.FindForm()!, "Por favor seleccione un tipo de reporte válido.");
                        break;
                }
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this.FindForm()!, "Error generando reporte: " + ex.Message);
            }

            if (btn != null) btn.Loading = false;
        }
    }
    
}
