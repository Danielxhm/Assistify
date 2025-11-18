namespace Assistify.Helpers
{
    partial class Agents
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
            table1 = new AntdUI.Table();
            checkbox1 = new AntdUI.Checkbox();
            checkBordered = new AntdUI.Checkbox();
            filtro = new AntdUI.Checkbox();
            checkSortOrder = new AntdUI.Checkbox();
            txt_search = new AntdUI.Input();
            pagination1 = new AntdUI.Pagination();
            btnAgregar = new AntdUI.Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(table1, 0, 0);
            tableLayoutPanel1.Location = new Point(8, 127);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1644, 795);
            tableLayoutPanel1.TabIndex = 33;
            // 
            // table1
            // 
            table1.Font = new Font("Microsoft YaHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            table1.Gap = 12;
            table1.Location = new Point(3, 3);
            table1.Name = "table1";
            table1.Radius = 5;
            table1.Size = new Size(1641, 700);
            table1.TabIndex = 2;
            table1.Text = "table1";
            table1.CellClick += table1_CellClick;
            table1.CellButtonClick += table1_CellButtonClick;
            table1.RowPaint += table1_RowPaint;
            // 
            // checkbox1
            // 
            checkbox1.Location = new Point(443, 76);
            checkbox1.Name = "checkbox1";
            checkbox1.Size = new Size(104, 29);
            checkbox1.TabIndex = 32;
            checkbox1.Text = "Ver todos";
            checkbox1.CheckedChanged += checkbox1_CheckedChanged;
            // 
            // checkBordered
            // 
            checkBordered.Location = new Point(8, 76);
            checkBordered.Name = "checkBordered";
            checkBordered.Size = new Size(89, 29);
            checkBordered.TabIndex = 31;
            checkBordered.Text = "Bordes";
            // 
            // filtro
            // 
            filtro.Location = new Point(309, 76);
            filtro.Name = "filtro";
            filtro.Size = new Size(79, 29);
            filtro.TabIndex = 30;
            filtro.Text = "Filtrar";
            // 
            // checkSortOrder
            // 
            checkSortOrder.Location = new Point(148, 76);
            checkSortOrder.Name = "checkSortOrder";
            checkSortOrder.Size = new Size(98, 29);
            checkSortOrder.TabIndex = 29;
            checkSortOrder.Text = "Ordenar";
            // 
            // txt_search
            // 
            txt_search.Location = new Point(22, 3);
            txt_search.Name = "txt_search";
            txt_search.PlaceholderText = "Buscar";
            txt_search.PrefixSvg = "SearchOutlined";
            txt_search.Size = new Size(412, 67);
            txt_search.TabIndex = 28;
            // 
            // pagination1
            // 
            pagination1.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pagination1.Location = new Point(1113, 928);
            pagination1.Name = "pagination1";
            pagination1.Size = new Size(537, 29);
            pagination1.TabIndex = 47;
            pagination1.Text = "pagination1";
            pagination1.ValueChanged += pagination1_ValueChanged;
            pagination1.ShowTotalChanged += pagination1_ShowTotalChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Green;
            btnAgregar.DefaultBack = Color.SeaGreen;
            btnAgregar.Font = new Font("Microsoft YaHei UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregar.IconGap = 0.5F;
            btnAgregar.IconSvg = "PlusOutlined";
            btnAgregar.Location = new Point(1448, 47);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(156, 58);
            btnAgregar.TabIndex = 48;
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // Agents
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnAgregar);
            Controls.Add(pagination1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(checkbox1);
            Controls.Add(checkBordered);
            Controls.Add(filtro);
            Controls.Add(checkSortOrder);
            Controls.Add(txt_search);
            MinimumSize = new Size(1650, 960);
            Name = "Agents";
            Size = new Size(1650, 960);
            Load += Agents_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private AntdUI.Table table1;
        private AntdUI.Checkbox checkbox1;
        private AntdUI.Checkbox checkBordered;
        private AntdUI.Checkbox filtro;
        private AntdUI.Checkbox checkSortOrder;
        private AntdUI.Input txt_search;
        private AntdUI.Pagination pagination1;
        private AntdUI.Button btnAgregar;
    }
}
