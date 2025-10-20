namespace MiFirstUserInterface
{
    partial class FormBorrarElemento
    {
        private System.ComponentModel.IContainer components = null;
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
            this.txtBuscarNombre = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Button();
            this.listBoxMascotas = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtBuscarNombre
            // 
            this.txtBuscarNombre.BackColor = System.Drawing.Color.OldLace;
            this.txtBuscarNombre.Location = new System.Drawing.Point(86, 59);
            this.txtBuscarNombre.Multiline = true;
            this.txtBuscarNombre.Name = "txtBuscarNombre";
            this.txtBuscarNombre.Size = new System.Drawing.Size(323, 40);
            this.txtBuscarNombre.TabIndex = 23;
            this.txtBuscarNombre.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(83, 40);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(56, 16);
            this.lblId.TabIndex = 19;
            this.lblId.Text = "Nombre";
            // 
            // btnBorrar
            // 
            this.btnBorrar.BackColor = System.Drawing.Color.BurlyWood;
            this.btnBorrar.Location = new System.Drawing.Point(245, 310);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(155, 45);
            this.btnBorrar.TabIndex = 18;
            this.btnBorrar.Text = "Eliminar";
            this.btnBorrar.UseVisualStyleBackColor = false;
            this.btnBorrar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.BurlyWood;
            this.button1.Location = new System.Drawing.Point(245, 382);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 45);
            this.button1.TabIndex = 27;
            this.button1.Text = "Cancelar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.BackColor = System.Drawing.Color.BurlyWood;
            this.lblResultado.Location = new System.Drawing.Point(432, 59);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(155, 45);
            this.lblResultado.TabIndex = 28;
            this.lblResultado.Text = "Buscar";
            this.lblResultado.UseVisualStyleBackColor = false;
            this.lblResultado.Click += new System.EventHandler(this.button2_Click);
            // 
            // listBoxMascotas
            // 
            this.listBoxMascotas.FormattingEnabled = true;
            this.listBoxMascotas.ItemHeight = 16;
            this.listBoxMascotas.Location = new System.Drawing.Point(86, 110);
            this.listBoxMascotas.Name = "listBoxMascotas";
            this.listBoxMascotas.Size = new System.Drawing.Size(501, 196);
            this.listBoxMascotas.TabIndex = 29;
            this.listBoxMascotas.SelectedIndexChanged += new System.EventHandler(this.listBoxMascotas_SelectedIndexChanged);
            // 
            // FormBorrarElemento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(678, 449);
            this.Controls.Add(this.listBoxMascotas);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtBuscarNombre);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.btnBorrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "FormBorrarElemento";
            this.Text = "FormBorrarElemento";
            this.Load += new System.EventHandler(this.FormBorrarElemento_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtBuscarNombre;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button lblResultado;
        private System.Windows.Forms.ListBox listBoxMascotas;
    }
}