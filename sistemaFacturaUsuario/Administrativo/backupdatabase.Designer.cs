namespace sistemaFacturaUsuario
{
    partial class backupdatabase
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.btnCrearBUDB = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRutaBackup = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(478, 100);
            this.panel1.TabIndex = 1;
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(28, 232);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(269, 22);
            this.txtLocation.TabIndex = 2;
            // 
            // btnCrearBUDB
            // 
            this.btnCrearBUDB.Location = new System.Drawing.Point(121, 313);
            this.btnCrearBUDB.Name = "btnCrearBUDB";
            this.btnCrearBUDB.Size = new System.Drawing.Size(147, 31);
            this.btnCrearBUDB.TabIndex = 3;
            this.btnCrearBUDB.Text = "Crear BackUp";
            this.btnCrearBUDB.UseVisualStyleBackColor = true;
            this.btnCrearBUDB.Click += new System.EventHandler(this.btnCrearBUDB_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(61, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(260, 24);
            this.label1.TabIndex = 4;
            this.label1.Text = "Crear BakcUp de la base de datos";
            // 
            // btnRutaBackup
            // 
            this.btnRutaBackup.Location = new System.Drawing.Point(339, 220);
            this.btnRutaBackup.Name = "btnRutaBackup";
            this.btnRutaBackup.Size = new System.Drawing.Size(109, 46);
            this.btnRutaBackup.TabIndex = 5;
            this.btnRutaBackup.Text = "Seleccionar Ruta";
            this.btnRutaBackup.UseVisualStyleBackColor = true;
            this.btnRutaBackup.Click += new System.EventHandler(this.btnRutaBackup_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(339, 392);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(109, 46);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // backupdatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(478, 450);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnRutaBackup);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCrearBUDB);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.panel1);
            this.Name = "backupdatabase";
            this.Text = "backupdatabase";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Button btnCrearBUDB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRutaBackup;
        private System.Windows.Forms.Button btnCancelar;
    }
}