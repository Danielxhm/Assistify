namespace Assistify.Helpers
{
    partial class AllTickets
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
            txt_search = new AntdUI.Input();
            checkbox1 = new AntdUI.Checkbox();
            checkBordered = new AntdUI.Checkbox();
            filtro = new AntdUI.Checkbox();
            checkSortOrder = new AntdUI.Checkbox();
            pagination1 = new AntdUI.Pagination();
            tableLayoutPanel1 = new TableLayoutPanel();
            table2 = new AntdUI.Table();
            select1 = new AntdUI.Select();
            button2 = new AntdUI.Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // txt_search
            // 
            txt_search.Location = new Point(14, 14);
            txt_search.Name = "txt_search";
            txt_search.PlaceholderText = "Buscar";
            txt_search.PrefixSvg = "SearchOutlined";
            txt_search.Size = new Size(412, 74);
            txt_search.TabIndex = 10;
            // 
            // checkbox1
            // 
            checkbox1.Location = new Point(435, 94);
            checkbox1.Name = "checkbox1";
            checkbox1.Size = new Size(104, 29);
            checkbox1.TabIndex = 19;
            checkbox1.Text = "Ver todos";
            checkbox1.CheckedChanged += checkbox1_CheckedChanged;
            // 
            // checkBordered
            // 
            checkBordered.Location = new Point(0, 94);
            checkBordered.Name = "checkBordered";
            checkBordered.Size = new Size(89, 29);
            checkBordered.TabIndex = 18;
            checkBordered.Text = "Bordes";
            checkBordered.CheckedChanged += checkBordered_CheckedChanged;
            // 
            // filtro
            // 
            filtro.Location = new Point(301, 94);
            filtro.Name = "filtro";
            filtro.Size = new Size(79, 29);
            filtro.TabIndex = 17;
            filtro.Text = "Filtrar";
            // 
            // checkSortOrder
            // 
            checkSortOrder.Location = new Point(140, 94);
            checkSortOrder.Name = "checkSortOrder";
            checkSortOrder.Size = new Size(98, 29);
            checkSortOrder.TabIndex = 16;
            checkSortOrder.Text = "Ordenar";
            // 
            // pagination1
            // 
            pagination1.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pagination1.Location = new Point(1107, 928);
            pagination1.Name = "pagination1";
            pagination1.Size = new Size(537, 29);
            pagination1.TabIndex = 20;
            pagination1.Text = "pagination1";
            pagination1.ValueChanged += pagination1_ValueChanged_1;
            pagination1.ShowTotalChanged += pagination1_ShowTotalChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(table2, 0, 0);
            tableLayoutPanel1.Location = new Point(0, 145);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1644, 777);
            tableLayoutPanel1.TabIndex = 21;
            // 
            // table2
            // 
            table2.Font = new Font("Microsoft YaHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            table2.Gap = 12;
            table2.Location = new Point(3, 3);
            table2.Name = "table2";
            table2.Radius = 5;
            table2.Size = new Size(1641, 771);
            table2.TabIndex = 2;
            table2.Text = "table2";
            table2.CellClick += table2_CellClick;
            table2.CellButtonClick += table2_CellButtonClick_1;
            table2.RowPaint += table2_RowPaint_1;
            // 
            // select1
            // 
            select1.Items.AddRange(new object[] { "Rendimiento de agentes", "Volumen de tickets por categoria" });
            select1.Location = new Point(1107, 38);
            select1.Name = "select1";
            select1.Size = new Size(240, 61);
            select1.TabIndex = 22;
            select1.Text = "Seleccione un tipo de reporte";
            select1.SelectedIndexChanged += select1_SelectedIndexChanged;
            // 
            // button2
            // 
            button2.Location = new Point(1381, 39);
            button2.Name = "button2";
            button2.Size = new Size(240, 61);
            button2.TabIndex = 23;
            button2.Text = "Generar Reporte";
            button2.Click += button2_Click;
            // 
            // AllTickets
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(button2);
            Controls.Add(select1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pagination1);
            Controls.Add(checkbox1);
            Controls.Add(checkBordered);
            Controls.Add(filtro);
            Controls.Add(checkSortOrder);
            Controls.Add(txt_search);
            MinimumSize = new Size(1650, 900);
            Name = "AllTickets";
            Size = new Size(1650, 960);
            Load += AllTickets_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private AntdUI.Input txt_search;
        private AntdUI.Checkbox checkbox1;
        private AntdUI.Checkbox checkBordered;
        private AntdUI.Checkbox filtro;
        private AntdUI.Checkbox checkSortOrder;
        private AntdUI.Pagination pagination1;
        private TableLayoutPanel tableLayoutPanel1;
        private AntdUI.Table table2;
        private AntdUI.Select select1;
        private AntdUI.Button button2;
    }
}
