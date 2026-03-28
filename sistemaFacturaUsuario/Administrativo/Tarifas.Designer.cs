namespace sistemaFacturaUsuario.Administrativo
{
    partial class Tarifas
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
            this.dgvTarifas = new System.Windows.Forms.DataGridView();
            this.cbxMostrarInactivas = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTarifa = new System.Windows.Forms.TextBox();
            this.btnAgregarTarifa = new System.Windows.Forms.Button();
            this.btnDesactivar = new System.Windows.Forms.Button();
            this.btnActivar = new System.Windows.Forms.Button();
            this.btnRegrear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTarifas)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(808, 100);
            this.panel1.TabIndex = 2;
            // 
            // dgvTarifas
            // 
            this.dgvTarifas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTarifas.Location = new System.Drawing.Point(175, 106);
            this.dgvTarifas.Name = "dgvTarifas";
            this.dgvTarifas.RowHeadersWidth = 51;
            this.dgvTarifas.RowTemplate.Height = 24;
            this.dgvTarifas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTarifas.Size = new System.Drawing.Size(593, 174);
            this.dgvTarifas.TabIndex = 3;
            // 
            // cbxMostrarInactivas
            // 
            this.cbxMostrarInactivas.AutoSize = true;
            this.cbxMostrarInactivas.Location = new System.Drawing.Point(583, 303);
            this.cbxMostrarInactivas.Name = "cbxMostrarInactivas";
            this.cbxMostrarInactivas.Size = new System.Drawing.Size(175, 20);
            this.cbxMostrarInactivas.TabIndex = 4;
            this.cbxMostrarInactivas.Text = "Mostrar Tarifas Inactivas";
            this.cbxMostrarInactivas.UseVisualStyleBackColor = true;
            this.cbxMostrarInactivas.CheckedChanged += new System.EventHandler(this.cbxMostrarInactivas_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nueva Tarifa";
            // 
            // txtTarifa
            // 
            this.txtTarifa.Location = new System.Drawing.Point(27, 162);
            this.txtTarifa.Name = "txtTarifa";
            this.txtTarifa.Size = new System.Drawing.Size(100, 22);
            this.txtTarifa.TabIndex = 6;
            // 
            // btnAgregarTarifa
            // 
            this.btnAgregarTarifa.Location = new System.Drawing.Point(27, 222);
            this.btnAgregarTarifa.Name = "btnAgregarTarifa";
            this.btnAgregarTarifa.Size = new System.Drawing.Size(100, 30);
            this.btnAgregarTarifa.TabIndex = 7;
            this.btnAgregarTarifa.Text = "Agregar";
            this.btnAgregarTarifa.UseVisualStyleBackColor = true;
            this.btnAgregarTarifa.Click += new System.EventHandler(this.btnAgregarTarifa_Click);
            // 
            // btnDesactivar
            // 
            this.btnDesactivar.Location = new System.Drawing.Point(176, 295);
            this.btnDesactivar.Name = "btnDesactivar";
            this.btnDesactivar.Size = new System.Drawing.Size(93, 34);
            this.btnDesactivar.TabIndex = 8;
            this.btnDesactivar.Text = "Desactivar";
            this.btnDesactivar.UseVisualStyleBackColor = true;
            this.btnDesactivar.Click += new System.EventHandler(this.btnDesactivar_Click);
            // 
            // btnActivar
            // 
            this.btnActivar.Location = new System.Drawing.Point(284, 295);
            this.btnActivar.Name = "btnActivar";
            this.btnActivar.Size = new System.Drawing.Size(95, 34);
            this.btnActivar.TabIndex = 9;
            this.btnActivar.Text = "Activar";
            this.btnActivar.UseVisualStyleBackColor = true;
            this.btnActivar.Click += new System.EventHandler(this.btnActivar_Click);
            // 
            // btnRegrear
            // 
            this.btnRegrear.Location = new System.Drawing.Point(669, 353);
            this.btnRegrear.Name = "btnRegrear";
            this.btnRegrear.Size = new System.Drawing.Size(99, 31);
            this.btnRegrear.TabIndex = 10;
            this.btnRegrear.Text = "Regresar";
            this.btnRegrear.UseVisualStyleBackColor = true;
            this.btnRegrear.Click += new System.EventHandler(this.btnRegrear_Click);
            // 
            // Tarifas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 414);
            this.Controls.Add(this.btnRegrear);
            this.Controls.Add(this.btnActivar);
            this.Controls.Add(this.btnDesactivar);
            this.Controls.Add(this.btnAgregarTarifa);
            this.Controls.Add(this.txtTarifa);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbxMostrarInactivas);
            this.Controls.Add(this.dgvTarifas);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Tarifas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tarifas";
            this.Load += new System.EventHandler(this.Tarifas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTarifas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvTarifas;
        private System.Windows.Forms.CheckBox cbxMostrarInactivas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTarifa;
        private System.Windows.Forms.Button btnAgregarTarifa;
        private System.Windows.Forms.Button btnDesactivar;
        private System.Windows.Forms.Button btnActivar;
        private System.Windows.Forms.Button btnRegrear;
    }
}