namespace Assistify.Helpers
{
    partial class AgenteModal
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
            inputNombre = new AntdUI.Input();
            inputCorreo = new AntdUI.Input();
            inputTelefono = new AntdUI.Input();
            selectRol = new AntdUI.Select();
            inputPassword = new AntdUI.Input();
            SuspendLayout();
            // 
            // inputNombre
            // 
            inputNombre.Location = new Point(30, 22);
            inputNombre.Name = "inputNombre";
            inputNombre.PlaceholderText = "Nombre";
            inputNombre.Size = new Size(331, 76);
            inputNombre.TabIndex = 0;
            inputNombre.TextChanged += inputNombre_TextChanged;
            // 
            // inputCorreo
            // 
            inputCorreo.Location = new Point(30, 126);
            inputCorreo.Name = "inputCorreo";
            inputCorreo.PlaceholderText = "Correo";
            inputCorreo.Size = new Size(331, 76);
            inputCorreo.TabIndex = 1;
            inputCorreo.Text = "input2";
            // 
            // inputTelefono
            // 
            inputTelefono.Location = new Point(30, 242);
            inputTelefono.Name = "inputTelefono";
            inputTelefono.PlaceholderText = "Telefono";
            inputTelefono.Size = new Size(331, 76);
            inputTelefono.TabIndex = 2;
            inputTelefono.Text = "input3";
            // 
            // selectRol
            // 
            selectRol.Location = new Point(30, 467);
            selectRol.Name = "selectRol";
            selectRol.Size = new Size(331, 71);
            selectRol.TabIndex = 3;
            selectRol.Text = "select1";
            // 
            // inputPassword
            // 
            inputPassword.Location = new Point(30, 359);
            inputPassword.Name = "inputPassword";
            inputPassword.PlaceholderText = "Telefono";
            inputPassword.Size = new Size(331, 76);
            inputPassword.TabIndex = 4;
            inputPassword.Text = "input3";
            // 
            // AgenteModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(inputPassword);
            Controls.Add(selectRol);
            Controls.Add(inputTelefono);
            Controls.Add(inputCorreo);
            Controls.Add(inputNombre);
            Name = "AgenteModal";
            Size = new Size(396, 557);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Input inputNombre;
        private AntdUI.Input inputCorreo;
        private AntdUI.Input inputTelefono;
        private AntdUI.Select selectRol;
        private AntdUI.Input inputPassword;
    }
}
