using AntdUI;
using Assistify.Modelos;
using Assistify.Services;
using Assistify.Views;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Assistify.Helpers
{
    public partial class AllTickets : UserControl
    {
        // Campos 
        private BindingList<TicketsSoporte> listaDeTickets = new BindingList<TicketsSoporte>();

        private TicketsTable servicio;

        public AllTickets()
        {
            InitializeComponent();

            servicio = new TicketsTable();

            checkSortOrder.CheckedChanged -= checkSortOrder_CheckedChanged;
            checkSortOrder.CheckedChanged += checkSortOrder_CheckedChanged;

            checkBordered.CheckedChanged -= checkBordered_CheckedChanged;
            checkBordered.CheckedChanged += checkBordered_CheckedChanged;

            checkbox1.CheckedChanged -= checkbox1_CheckedChanged;
            checkbox1.CheckedChanged += checkbox1_CheckedChanged;

            RefrescarDatos();

        }
        public void RefrescarDatos()
        {
            if (servicio != null && pagination1 != null)
            {
                // Vuelve a cargar los datos de la página actual
                servicio.CargarDatosPaginados(table2, pagination1.Current, pagination1.PageSize);

                // También es buena idea actualizar el conteo total por si acaso
                try
                {
                    using (var db = new AssistifyContext())
                    {
                        pagination1.Total = db.TicketsSoportes.Count();
                    }
                }
                catch (Exception ex)
                {
                    // Manejar error de conteo si es necesario
                    Console.WriteLine("Error al refrescar conteo de tickets: " + ex.Message);
                }
            }
        }
        private void AllTickets_Load(object sender, EventArgs e)
        {
            AntdUI.Localization.SetLanguage("es-ES");

            servicio.ConfigurarColumnas(table2, "todos");

            try
            {
                pagination1.PageSize = 11;
                //pagination1.PageSizeOptions = new int[] { 10, 20, 30, 50, 100 };
                using (var db = new AssistifyContext())
                {
                    pagination1.Total = db.TicketsSoportes.Count(); // Asigna el total de tickets
                }
                pagination1.Current = 1;

                // Suscribir los eventos a 'pagination1'
                //    (Hacemos -= primero para evitar suscribir el evento múltiples veces)
                pagination1.ValueChanged -= pagination1_ValueChanged_1;
                pagination1.ValueChanged += pagination1_ValueChanged_1;

                pagination1.ShowTotalChanged -= pagination1_ShowTotalChanged;
                pagination1.ShowTotalChanged += pagination1_ShowTotalChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: No se encontró el control 'pagination1'. " +
                    "Asegúrate de que exista en el diseñador de Admin.cs. \n\n" + ex.Message,
                    "Error de Configuración", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            servicio.CargarDatosPaginados(table2, pagination1.Current, pagination1.PageSize);
        }
        //Esta seccionn la dejare para el manejo de la paginacion y muestra de datos de la tabla All Tickets Nada mas
        //Este metodo es para mostrar el total de registros y paginas en la paginacion
        private string pagination1_ShowTotalChanged(object sender, PagePageEventArgs e)
        {
            return $"Total: {e.Total} registros, {e.PageTotal} páginas";
        }
        //Este hace el cambio de pagina
        private void pagination1_ValueChanged_1(object sender, PagePageEventArgs e)
        {
            // Solo cambia de página si el checkbox "Cargar Todos" está DESACTIVADO
            if (checkbox1 == null || !checkbox1.Checked)
            {
                servicio.CargarDatosPaginados(table2, e.Current, e.PageSize);
            }
        }

        // Métodos de Opciones (Checkboxes)
        private void checkSortOrder_CheckedChanged(object sender, BoolEventArgs e)
        {
            // Habilitar/deshabilitar ordenamiento en columnas específicas
            foreach (var columna in table2.Columns)
            {
                switch (columna.Key)
                {
                    case "FechaCreacion":
                    case "Categoria":
                    case "EstadoBadge":
                        columna.SortOrder = e.Value;
                        break;
                }
            }
        }
        //Muestra todos es el checkbox que no le puse nombre 
        private void checkbox1_CheckedChanged(object sender, BoolEventArgs e)
        {
            TicketsTable.checkbox(e, table2, pagination1, servicio.CargarTodosLosDatos, servicio.CargarDatosPaginados);

        }

        //Muestra bordes en la tabla filas y columnas
        private void checkBordered_CheckedChanged(object sender, BoolEventArgs e)
        {
            table2.Bordered = e.Value;
        }

        //Checkbox de filtro ya sea mes dia etc varias ondas
        private void filtro_CheckedChanged(object sender, BoolEventArgs e)
        {
            TicketsTable.AplicarFiltros(table2, e.Value);
        }


        // Metodos de Acciones de Tabla 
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

                    db.SaveChanges();
                }
            }
            ticket.Estado = "Cerrado";
            ticket.FechaCierre = DateTime.Now;
            table2.Refresh();
        }

        private void BorrarTicket(TicketsSoporte ticket)
        {
            using (var db = new AssistifyContext())
            {
                var ticketDb = db.TicketsSoportes.FirstOrDefault(t => t.IdTicket == ticket.IdTicket);
                if (ticketDb == null)
                {
                    return;
                }

                try
                {
                    db.TicketsSoportes.Remove(ticketDb);
                    db.SaveChanges();


                    // Nuevo contexto dentro del hilo principal
                    using (var dbRefresco = new AssistifyContext())
                    {
                        var nuevos = dbRefresco.TicketsSoportes.ToList();
                        table2.Binding(new BindingList<TicketsSoporte>(nuevos));
                    }

                    table2.Refresh();
                    //  Actualizar contadores en Admin
                    var adminVentana = Application.OpenForms.OfType<Admin>().FirstOrDefault();
                    if (adminVentana != null)
                    {
                        adminVentana.ConteoPendientes();
                        adminVentana.ConteoResueltos();
                        adminVentana.TicktNuevos();
                    }

                    ;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al borrar: {ex.Message}\n\nDetalle: {ex.InnerException?.Message}");
                }

            }
        }

        //Eventos de Celdas y Filas 

        private void table2_CellButtonClick_1(object sender, TableButtonEventArgs e)
        {
            TicketsTable.BotonesTable<TicketsSoporte>(table2, e, cerrarTicket: CerrarTicket, borrarTicket: BorrarTicket);

            if (e.Record is TicketsSoporte ticket && e.Btn.Id == "download")
            {
                e.Btn.Enabled = false;

                UIAnimations.EjecutarAnimacionDescarga(table2, e.RowIndex, () =>
                {
                    e.Btn.Enabled = true;
                    // Aquí va la lógica real de descarga guardar archivos etc que aun no implemente 
                    // DescargarAdjuntos(ticket);
                });
            }
        }

        private void table2_RowPaint_1(object sender, TablePaintRowEventArgs e)
        {
            UIAnimations.PintarProgreso(table2, e);
        }

        private void table2_CellClick(object sender, TableClickEventArgs e) { }

        private void select1_SelectedIndexChanged(object sender, IntEventArgs e)
        {

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            // hay que obtener el texto seleccionado
            var seleccion = select1.Text; 

            
            var btn = sender as AntdUI.Button;
            if (btn != null) btn.Loading = true;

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

            if (btn != null) btn.Loading = false;
        }
    }
}