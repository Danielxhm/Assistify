using AntdUI;
using Assistify.Services;
using Assistify.Modelos;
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
    public partial class Actions : UserControl
    {
        // Campos 
        private BindingList<HistorialAccione> listaDeAcciones = new BindingList<HistorialAccione>();

        private TicketsTable servicio;
        public Actions()
        {
            InitializeComponent();
            servicio = new TicketsTable();

            checkSortOrder.CheckedChanged -= checkSortOrder_CheckedChanged;
            checkSortOrder.CheckedChanged += checkSortOrder_CheckedChanged;

            checkBordered.CheckedChanged -= checkBordered_CheckedChanged;
            checkBordered.CheckedChanged += checkBordered_CheckedChanged;

            checkbox1.CheckedChanged -= checkbox1_CheckedChanged;
            checkbox1.CheckedChanged += checkbox1_CheckedChanged;

        }

        private void Actions_Load(object sender, EventArgs e)
        {
            AntdUI.Localization.SetLanguage("es-ES");

            servicio.ConfigurarColumnas(table1, "acciones");

            try
            {
                pagination1.PageSize = 11;
                //pagination1.PageSizeOptions = new int[] { 10, 20, 30, 50, 100 };
                using (var db = new AssistifyContext())
                {
                    pagination1.Total = db.HistorialAcciones.Count(); // Asigna el total de tickets
                }
                pagination1.Current = 1;

                // Suscribir los eventos a 'pagination1'
                //    (Hacemos -= primero para evitar suscribir el evento múltiples veces)
                pagination1.ValueChanged -= pagination1_ValueChanged;
                pagination1.ValueChanged += pagination1_ValueChanged;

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
            servicio.CargarHistorialPaginado(table1, pagination1.Current, pagination1.PageSize);
        }
        //Esta seccionn la dejare para el manejo de la paginacion y muestra de datos de la tabla All Tickets Nada mas
        //Este metodo es para mostrar el total de registros y paginas en la paginacion
        private string pagination1_ShowTotalChanged(object sender, PagePageEventArgs e)
        {
            return $"Total: {e.Total} registros, {e.PageTotal} páginas";
        }
        //Este hace el cambio de pagina
        private void pagination1_ValueChanged(object sender, PagePageEventArgs e)
        {
            // Solo cambia de página si el checkbox "Cargar Todos" está DESACTIVADO
            if (checkbox1 == null || !checkbox1.Checked)
            {
                servicio.CargarHistorialPaginado(table1, e.Current, e.PageSize);
            }

        }

        private void checkSortOrder_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            // Habilitar/deshabilitar ordenamiento en columnas específicas
            foreach (var columna in table1.Columns)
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
        private void checkbox1_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            TicketsTable.checkbox(e, table1, pagination1, servicio.CargarTodoHistorial, servicio.CargarHistorialPaginado);
        }
        private void checkBordered_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            table1.Bordered = e.Value;
        }
        //Checkbox de filtro ya sea mes dia etc varias ondas
        private void filtro_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            TicketsTable.AplicarFiltros(table1, e.Value);
        }


        private void table1_CellButtonClick(object sender, TableButtonEventArgs e)
        {

           
        }

        private void table1_RowPaint(object sender, TablePaintRowEventArgs e)
        {
           
        }
        private void table1_CellClick(object sender, AntdUI.TableClickEventArgs e) { }

       
    }
}
