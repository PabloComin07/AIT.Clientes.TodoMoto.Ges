namespace AIT.GES_TodoMoto.Presentacion.WIN
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rbcHerramientas)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSuperior
            // 
            this.panelSuperior.Location = new System.Drawing.Point(767, 0);
            // 
            // rbcHerramientas
            // 
            this.rbcHerramientas.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.rbcHerramientas.Location = new System.Drawing.Point(198, 27);
            this.rbcHerramientas.Size = new System.Drawing.Size(569, 147);
            this.rbcHerramientas.Toolbar.ShowCustomizeItem = false;
            // 
            // defaultLookAndFeel1
            // 
            this.defaultLookAndFeel1.LookAndFeel.SkinName = "Blue";
            // 
            // pnlBarraAccesosDiretos
            // 
            this.pnlBarraAccesosDiretos.Size = new System.Drawing.Size(200, 345);
            // 
            // pnlMenuTools
            // 
            this.pnlMenuTools.Location = new System.Drawing.Point(199, 0);
            this.pnlMenuTools.Size = new System.Drawing.Size(0, 61);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1017, 507);
            this.Name = "frmPrincipal";
            this.Text = "Gestión Todo Moto";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rbcHerramientas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

    }
}