using AntdUI;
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
    using Assistify.Modelos;
    public partial class AgentCollapseItem : UserControl
    {


        //  La altura del control cuando está CERRADO
        private int closedHeight = 60; 

        //La altura que tendrá el control ABIERTO calculado
        private int openHeight;

        public AgentCollapseItem()
        {
            InitializeComponent();
            this.Height = closedHeight; 
            this.Margin = new Padding(8);
            this.Padding = new Padding(4);
            this.Width = 450;

        }

        private void collapseAgent_ExpandChanged(object sender, AntdUI.CollapseExpandEventArgs e)
        {

        }

        public AgentCollapseItem(VwAgentesRole agente) : this()
        {
            // 
            string labelText = $"Correo: {agente.Correo}\nRol: {agente.NombreDelRol}";
            Font labelFont = new Font("Segoe UI", 10F);

            // El padding (espacio interno) que tendrá el label
            int padding = 10;

            // CALCULAR la altura del Label (El método fiable)

            // Ancho propuesto = Ancho de este UserControl - padding de izq/der
            int proposedWidth = this.Width - (padding * 2);

            // Medir el tamaño exacto que necesitará el texto
            Size labelSize = TextRenderer.MeasureText(
                labelText,
                labelFont,
                new Size(proposedWidth, 0), 
                TextFormatFlags.WordBreak   
            );

            // El alto total del label será el alto de su texto + padding de arriba/abajo
            int labelHeight = labelSize.Height + (padding * 4);

            //  Calcular la altura total del UserControl
            // Altura Abierta = Altura Cerrada + Altura del Label que se calcula
            this.openHeight = this.closedHeight + labelHeight;

            //  Crear el Label
            var lblInfo = new System.Windows.Forms.Label
            {
                Text = labelText,
                Font = labelFont,
                Padding = new Padding(padding),
                BackColor = Color.WhiteSmoke,
                ForeColor = Color.Black,

                // Dock=Fill para que ocupe todo el espacio 
                // que el 'CollapseItem' le dé.
                Dock = DockStyle.Fill,

               
                AutoSize = false
            };

            // Crear y añadir el Item
            var item = new CollapseItem
            {
                Text = agente.Nombre,
                Expand = false
            };
            item.Controls.Add(lblInfo);
            this.collapseAgent.Items.Add(item);

            // Asegurarse de que el control EMPIECE CERRADO
            this.Height = this.closedHeight;
        }




        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void collapseAgent_ExpandChanged_1(object sender, CollapseExpandEventArgs e)
        {
            if (e.Expand)
            {
                // Si se está abriendo, pone la altura abierta
                this.Height = this.openHeight;
            }
            else
            {
                // Si se está cerrando, pone la altura cerrada
                this.Height = this.closedHeight;
            }
        }
    }
}
