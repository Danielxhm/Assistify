namespace Assistify.Helpers
{
    partial class AgentCollapseItem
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
            collapseAgent = new AntdUI.Collapse();
            SuspendLayout();
            // 
            // collapseAgent
            // 
            collapseAgent.Dock = DockStyle.Fill;
            collapseAgent.Location = new Point(0, 0);
            collapseAgent.Name = "collapseAgent";
            collapseAgent.Size = new Size(396, 60);
            collapseAgent.TabIndex = 1;
            collapseAgent.Text = "collapse1";
            collapseAgent.ExpandChanged += collapseAgent_ExpandChanged_1;
            // 
            // AgentCollapseItem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(collapseAgent);
            Name = "AgentCollapseItem";
            Size = new Size(396, 60);
            ResumeLayout(false);
        }

        #endregion
        private AntdUI.Collapse collapseAgent;
    }
}
