namespace Assistify.Helpers
{
    partial class UserModal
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
            inputTelefono = new AntdUI.Input();
            inputCorreo = new AntdUI.Input();
            inputCarnet = new AntdUI.Input();
            inputNombre = new AntdUI.Input();
            inputPassword = new AntdUI.Input();
            selectDepto = new AntdUI.Select();
            SuspendLayout();
            // 
            // inputTelefono
            // 
            inputTelefono.Location = new Point(26, 398);
            inputTelefono.Name = "inputTelefono";
            inputTelefono.PlaceholderText = "Telefono";
            inputTelefono.Size = new Size(331, 76);
            inputTelefono.TabIndex = 7;
            inputTelefono.TextChanged += this.inputTelefono_TextChanged;
            // 
            // inputCorreo
            // 
            inputCorreo.Location = new Point(26, 288);
            inputCorreo.Name = "inputCorreo";
            inputCorreo.PlaceholderText = "Correo";
            inputCorreo.Size = new Size(331, 76);
            inputCorreo.TabIndex = 6;
            inputCorreo.TextChanged += this.inputCorreo_TextChanged;
            // 
            // inputCarnet
            // 
            inputCarnet.Location = new Point(26, 79);
            inputCarnet.Name = "inputCarnet";
            inputCarnet.PlaceholderText = "Carnet";
            inputCarnet.Size = new Size(331, 76);
            inputCarnet.TabIndex = 5;
            inputCarnet.TextChanged += inputCarnet_TextChanged;
            // 
            // inputNombre
            // 
            inputNombre.Location = new Point(26, 183);
            inputNombre.Name = "inputNombre";
            inputNombre.PlaceholderText = "Nombre";
            inputNombre.Size = new Size(331, 76);
            inputNombre.TabIndex = 4;
            inputNombre.TextChanged += inputNombre_TextChanged;
            // 
            // inputPassword
            // 
            inputPassword.Location = new Point(26, 501);
            inputPassword.Name = "inputPassword";
            inputPassword.PlaceholderText = "Ingrese la nueva contraseña";
            inputPassword.Size = new Size(331, 76);
            inputPassword.TabIndex = 8;
            inputPassword.TextChanged += this.inputPassword_TextChanged;
            // 
            // selectDepto
            // 
            selectDepto.Location = new Point(26, 615);
            selectDepto.Name = "selectDepto";
            selectDepto.Size = new Size(331, 83);
            selectDepto.TabIndex = 9;
            selectDepto.Text = "select1";
            
            // 
            // UserModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(selectDepto);
            Controls.Add(inputPassword);
            Controls.Add(inputTelefono);
            Controls.Add(inputCorreo);
            Controls.Add(inputCarnet);
            Controls.Add(inputNombre);
            Name = "UserModal";
            Size = new Size(396, 727);
           
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Input inputTelefono;
        private AntdUI.Input inputCorreo;
        private AntdUI.Input inputCarnet;
        private AntdUI.Input inputNombre;
        private AntdUI.Input inputPassword;
        private AntdUI.Select selectDepto;
    }
}
