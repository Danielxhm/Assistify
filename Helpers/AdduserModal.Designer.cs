namespace Assistify.Helpers
{
    partial class AdduserModal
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
            inputPassword = new AntdUI.Input();
            inputTelefono = new AntdUI.Input();
            inputCorreo = new AntdUI.Input();
            inputCarnet = new AntdUI.Input();
            inputNombre = new AntdUI.Input();
            SuspendLayout();
            // 
            // inputPassword
            // 
            inputPassword.Location = new Point(20, 427);
            inputPassword.Name = "inputPassword";
            inputPassword.PlaceholderText = "Telefono";
            inputPassword.Size = new Size(331, 76);
            inputPassword.TabIndex = 13;
            inputPassword.Text = "Ingrese la nueva contraseña";
            // 
            // inputTelefono
            // 
            inputTelefono.Location = new Point(20, 324);
            inputTelefono.Name = "inputTelefono";
            inputTelefono.PlaceholderText = "Telefono";
            inputTelefono.Size = new Size(331, 76);
            inputTelefono.TabIndex = 12;
            inputTelefono.Text = "input3";
            // 
            // inputCorreo
            // 
            inputCorreo.Location = new Point(20, 214);
            inputCorreo.Name = "inputCorreo";
            inputCorreo.PlaceholderText = "Telefono";
            inputCorreo.Size = new Size(331, 76);
            inputCorreo.TabIndex = 11;
            inputCorreo.Text = "input3";
            // 
            // inputCarnet
            // 
            inputCarnet.Location = new Point(20, 5);
            inputCarnet.Name = "inputCarnet";
            inputCarnet.PlaceholderText = "Correo";
            inputCarnet.Size = new Size(331, 76);
            inputCarnet.TabIndex = 10;
            inputCarnet.Text = "input2";
            // 
            // inputNombre
            // 
            inputNombre.Location = new Point(20, 109);
            inputNombre.Name = "inputNombre";
            inputNombre.PlaceholderText = "Nombre";
            inputNombre.Size = new Size(331, 76);
            inputNombre.TabIndex = 9;
            // 
            // AdduserModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(inputPassword);
            Controls.Add(inputTelefono);
            Controls.Add(inputCorreo);
            Controls.Add(inputCarnet);
            Controls.Add(inputNombre);
            Name = "AdduserModal";
            Size = new Size(364, 552);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Input inputPassword;
        private AntdUI.Input inputTelefono;
        private AntdUI.Input inputCorreo;
        private AntdUI.Input inputCarnet;
        private AntdUI.Input inputNombre;
    }
}
