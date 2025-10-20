namespace MiFirstUserInterface
{
    partial class FormNuevoElemento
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
            this.txtNombreMascota = new System.Windows.Forms.Button();
            this.lblId = new System.Windows.Forms.Label();
            this.txtNombreMascotaInput = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtNombreMascota
            // 
            this.txtNombreMascota.BackColor = System.Drawing.Color.BurlyWood;
            this.txtNombreMascota.Location = new System.Drawing.Point(66, 149);
            this.txtNombreMascota.Name = "txtNombreMascota";
            this.txtNombreMascota.Size = new System.Drawing.Size(144, 44);
            this.txtNombreMascota.TabIndex = 0;
            this.txtNombreMascota.Text = "Guardar";
            this.txtNombreMascota.UseVisualStyleBackColor = false;
            this.txtNombreMascota.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(63, 73);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(56, 16);
            this.lblId.TabIndex = 1;
            this.lblId.Text = "Nombre";
            // 
            // txtNombreMascotaInput
            // 
            this.txtNombreMascotaInput.BackColor = System.Drawing.Color.OldLace;
            this.txtNombreMascotaInput.Location = new System.Drawing.Point(66, 92);
            this.txtNombreMascotaInput.Multiline = true;
            this.txtNombreMascotaInput.Name = "txtNombreMascotaInput";
            this.txtNombreMascotaInput.Size = new System.Drawing.Size(286, 40);
            this.txtNombreMascotaInput.TabIndex = 5;
            this.txtNombreMascotaInput.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MingLiU_MSCS-ExtB", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(73, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(270, 33);
            this.label1.TabIndex = 6;
            this.label1.Text = "Agregar mascota";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.BurlyWood;
            this.button1.Location = new System.Drawing.Point(216, 149);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(136, 44);
            this.button1.TabIndex = 7;
            this.button1.Text = "Cancelar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // FormNuevoElemento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Moccasin;
            this.ClientSize = new System.Drawing.Size(410, 284);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNombreMascotaInput);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtNombreMascota);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "FormNuevoElemento";
            this.Text = "FormNuevoElemento";
            this.Load += new System.EventHandler(this.FormNuevoElemento_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button txtNombreMascota;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtNombreMascotaInput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
    }
}