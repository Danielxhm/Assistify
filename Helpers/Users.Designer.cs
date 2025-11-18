namespace Assistify.Helpers
{
    partial class Users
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
            tableUser = new AntdUI.Table();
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
            tableLayoutPanel1.Controls.Add(tableUser, 0, 0);
            tableLayoutPanel1.Location = new Point(3, 127);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1644, 780);
            tableLayoutPanel1.TabIndex = 27;
            // 
            // tableUser
            // 
            tableUser.Font = new Font("Microsoft YaHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tableUser.Gap = 12;
            tableUser.Location = new Point(3, 3);
            tableUser.Name = "tableUser";
            tableUser.Radius = 5;
            tableUser.Size = new Size(1641, 774);
            tableUser.TabIndex = 2;
            tableUser.Text = "table1";
            tableUser.CellClick += tableUser_CellClick;
            tableUser.CellButtonClick += tableUser_CellButtonClick;
            // 
            // checkbox1
            // 
            checkbox1.Location = new Point(438, 76);
            checkbox1.Name = "checkbox1";
            checkbox1.Size = new Size(104, 29);
            checkbox1.TabIndex = 26;
            checkbox1.Text = "Ver todos";
            checkbox1.CheckedChanged += checkbox1_CheckedChanged;
            // 
            // checkBordered
            // 
            checkBordered.Location = new Point(3, 76);
            checkBordered.Name = "checkBordered";
            checkBordered.Size = new Size(89, 29);
            checkBordered.TabIndex = 25;
            checkBordered.Text = "Bordes";
            // 
            // filtro
            // 
            filtro.Location = new Point(304, 76);
            filtro.Name = "filtro";
            filtro.Size = new Size(79, 29);
            filtro.TabIndex = 24;
            filtro.Text = "Filtrar";
            // 
            // checkSortOrder
            // 
            checkSortOrder.Location = new Point(143, 76);
            checkSortOrder.Name = "checkSortOrder";
            checkSortOrder.Size = new Size(98, 29);
            checkSortOrder.TabIndex = 23;
            checkSortOrder.Text = "Ordenar";
            // 
            // txt_search
            // 
            txt_search.Location = new Point(17, 3);
            txt_search.Name = "txt_search";
            txt_search.PlaceholderText = "Buscar";
            txt_search.PrefixSvg = "SearchOutlined";
            txt_search.Size = new Size(412, 67);
            txt_search.TabIndex = 22;
            // 
            // pagination1
            // 
            pagination1.Location = new Point(1018, 909);
            pagination1.Name = "pagination1";
            pagination1.Size = new Size(629, 51);
            pagination1.TabIndex = 28;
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
            btnAgregar.Location = new Point(1459, 47);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(156, 58);
            btnAgregar.TabIndex = 29;
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // Users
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
            MinimumSize = new Size(1650, 900);
            Name = "Users";
            Size = new Size(1650, 960);
            Load += Users_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private AntdUI.Table tableUser;
        private AntdUI.Checkbox checkbox1;
        private AntdUI.Checkbox checkBordered;
        private AntdUI.Checkbox filtro;
        private AntdUI.Checkbox checkSortOrder;
        private AntdUI.Input txt_search;
        private AntdUI.Pagination pagination1;
        private AntdUI.Button btnAgregar;
    }
}
