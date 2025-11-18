namespace Assistify.Helpers
{
    partial class AllTicketsAgente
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
            tableLayoutPanel1 = new TableLayoutPanel();
            table2 = new AntdUI.Table();
            pagination1 = new AntdUI.Pagination();
            checkbox1 = new AntdUI.Checkbox();
            checkBordered = new AntdUI.Checkbox();
            filtro = new AntdUI.Checkbox();
            checkSortOrder = new AntdUI.Checkbox();
            txt_search = new AntdUI.Input();
            button2 = new AntdUI.Button();
            select1 = new AntdUI.Select();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(table2, 0, 0);
            tableLayoutPanel1.Location = new Point(3, 140);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1644, 777);
            tableLayoutPanel1.TabIndex = 30;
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
            table2.CellButtonClick += table2_CellButtonClick;
            table2.RowPaint += table2_RowPaint;
            // 
            // pagination1
            // 
            pagination1.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pagination1.Location = new Point(1110, 923);
            pagination1.Name = "pagination1";
            pagination1.Size = new Size(537, 29);
            pagination1.TabIndex = 29;
            pagination1.Text = "pagination1";
            pagination1.ValueChanged += pagination1_ValueChanged;
            pagination1.ShowTotalChanged += pagination1_ShowTotalChanged;
            // 
            // checkbox1
            // 
            checkbox1.Location = new Point(438, 89);
            checkbox1.Name = "checkbox1";
            checkbox1.Size = new Size(104, 29);
            checkbox1.TabIndex = 28;
            checkbox1.Text = "Ver todos";
            checkbox1.CheckedChanged += checkbox1_CheckedChanged;
            // 
            // checkBordered
            // 
            checkBordered.Location = new Point(3, 89);
            checkBordered.Name = "checkBordered";
            checkBordered.Size = new Size(89, 29);
            checkBordered.TabIndex = 27;
            checkBordered.Text = "Bordes";
            checkBordered.CheckedChanged += checkBordered_CheckedChanged;
            // 
            // filtro
            // 
            filtro.Location = new Point(304, 89);
            filtro.Name = "filtro";
            filtro.Size = new Size(79, 29);
            filtro.TabIndex = 26;
            filtro.Text = "Filtrar";
            filtro.CheckedChanged += filtro_CheckedChanged;
            // 
            // checkSortOrder
            // 
            checkSortOrder.Location = new Point(143, 89);
            checkSortOrder.Name = "checkSortOrder";
            checkSortOrder.Size = new Size(98, 29);
            checkSortOrder.TabIndex = 25;
            checkSortOrder.Text = "Ordenar";
            checkSortOrder.CheckedChanged += checkSortOrder_CheckedChanged;
            // 
            // txt_search
            // 
            txt_search.Location = new Point(17, 9);
            txt_search.Name = "txt_search";
            txt_search.PlaceholderText = "Buscar";
            txt_search.PrefixSvg = "SearchOutlined";
            txt_search.Size = new Size(412, 74);
            txt_search.TabIndex = 24;
            // 
            // button2
            // 
            button2.Location = new Point(1384, 34);
            button2.Name = "button2";
            button2.Size = new Size(240, 61);
            button2.TabIndex = 32;
            button2.Text = "Generar Reporte";
            button2.Click += button2_Click;
            // 
            // select1
            // 
            select1.Items.AddRange(new object[] { "Rendimiento de agentes", "Volumen de tickets por categoria" });
            select1.Location = new Point(1110, 33);
            select1.Name = "select1";
            select1.Size = new Size(240, 61);
            select1.TabIndex = 31;
            select1.Text = "Seleccione un tipo de reporte";
            // 
            // AllTicketsAgente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pagination1);
            Controls.Add(checkbox1);
            Controls.Add(checkBordered);
            Controls.Add(filtro);
            Controls.Add(checkSortOrder);
            Controls.Add(txt_search);
            Controls.Add(button2);
            Controls.Add(select1);
            MinimumSize = new Size(1650, 960);
            Name = "AllTicketsAgente";
            Size = new Size(1650, 960);
            Load += AllTicketsAgente_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private AntdUI.Table table2;
        private AntdUI.Pagination pagination1;
        private AntdUI.Checkbox checkbox1;
        private AntdUI.Checkbox checkBordered;
        private AntdUI.Checkbox filtro;
        private AntdUI.Checkbox checkSortOrder;
        private AntdUI.Input txt_search;
        private AntdUI.Button button2;
        private AntdUI.Select select1;
    }
}
