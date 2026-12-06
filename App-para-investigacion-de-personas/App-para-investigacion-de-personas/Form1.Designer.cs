namespace HackerStyleDomainSearch
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtDominio;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.ListBox lstResultados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtDominio = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lstResultados = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtDominio
            // 
            this.txtDominio.BackColor = System.Drawing.Color.Black;
            this.txtDominio.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.txtDominio.ForeColor = System.Drawing.Color.Lime;
            this.txtDominio.Location = new System.Drawing.Point(30, 20);
            this.txtDominio.Name = "txtDominio";
            this.txtDominio.Size = new System.Drawing.Size(500, 26);
            this.txtDominio.TabIndex = 0;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.Black;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.Lime;
            this.btnBuscar.Location = new System.Drawing.Point(550, 20);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 25);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lstResultados
            // 
            this.lstResultados.BackColor = System.Drawing.Color.Black;
            this.lstResultados.Font = new System.Drawing.Font("Consolas", 10F);
            this.lstResultados.ForeColor = System.Drawing.Color.Lime;
            this.lstResultados.ItemHeight = 15;
            this.lstResultados.Location = new System.Drawing.Point(30, 60);
            this.lstResultados.Name = "lstResultados";
            this.lstResultados.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstResultados.Size = new System.Drawing.Size(620, 379);
            this.lstResultados.TabIndex = 2;
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(684, 461);
            this.Controls.Add(this.txtDominio);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.lstResultados);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Buscador Hacker Estilo URLs";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
