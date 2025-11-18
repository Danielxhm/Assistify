namespace Assistify.Helpers
{
    partial class Reports
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new AntdUI.Panel();
            button1 = new AntdUI.Button();
            datePicker2 = new AntdUI.DatePicker();
            datePicker1 = new AntdUI.DatePicker();
            select1 = new AntdUI.Select();
            label1 = new AntdUI.Label();
            panel2 = new AntdUI.Panel();
            label2 = new AntdUI.Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Controls.Add(datePicker2);
            panel1.Controls.Add(datePicker1);
            panel1.Controls.Add(select1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(37, 72);
            panel1.Name = "panel1";
            panel1.Size = new Size(1336, 334);
            panel1.TabIndex = 0;
            panel1.Text = "panel1";
            panel1.Click += panel1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(22, 247);
            button1.Name = "button1";
            button1.Size = new Size(240, 61);
            button1.TabIndex = 4;
            button1.Text = "Generar Reporte";
            // 
            // datePicker2
            // 
            datePicker2.Location = new Point(892, 106);
            datePicker2.Name = "datePicker2";
            datePicker2.Size = new Size(363, 81);
            datePicker2.TabIndex = 3;
            // 
            // datePicker1
            // 
            datePicker1.Location = new Point(492, 106);
            datePicker1.Name = "datePicker1";
            datePicker1.Size = new Size(363, 81);
            datePicker1.TabIndex = 2;
            // 
            // select1
            // 
            select1.Items.AddRange(new object[] { "Rendimiento de agentes", "Volumen de tickets por categoria", "Tiempos de resolucion (SLA)" });
            select1.Location = new Point(22, 106);
            select1.Name = "select1";
            select1.Size = new Size(419, 81);
            select1.TabIndex = 1;
            select1.Text = "Seleccione un tipo de reporte";
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(22, 31);
            label1.Name = "label1";
            label1.Size = new Size(201, 29);
            label1.TabIndex = 0;
            label1.Text = "Generador de Reportes";
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Location = new Point(37, 462);
            panel2.Name = "panel2";
            panel2.Size = new Size(1336, 334);
            panel2.TabIndex = 1;
            panel2.Text = "panel2";
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(22, 32);
            label2.Name = "label2";
            label2.Size = new Size(201, 29);
            label2.TabIndex = 5;
            label2.Text = "Vista Previa del reporte:";
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            MaximumSize = new Size(1650, 900);
            Name = "Reports";
            Size = new Size(1650, 900);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel panel1;
        private AntdUI.Panel panel2;
        private AntdUI.DatePicker datePicker1;
        private AntdUI.Select select1;
        private AntdUI.Label label1;
        private AntdUI.Button button1;
        private AntdUI.DatePicker datePicker2;
        private AntdUI.Label label2;
    }
}
