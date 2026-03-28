namespace sistemaFacturaUsuario
{
    partial class cambiarContra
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cambiarContra));
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.txtIDuser = new System.Windows.Forms.TextBox();
            this.lblIDUser = new System.Windows.Forms.Label();
            this.lblNuevaContra = new System.Windows.Forms.Label();
            this.txtNuevaContra = new System.Windows.Forms.TextBox();
            this.btnCambiarContra = new System.Windows.Forms.Button();
            this.btnRegresar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(this.dgvUsuarios, "dgvUsuarios");
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.RowTemplate.Height = 24;
            this.dgvUsuarios.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsuarios_CellDoubleClick);
            // 
            // txtIDuser
            // 
            resources.ApplyResources(this.txtIDuser, "txtIDuser");
            this.txtIDuser.Name = "txtIDuser";
            //this.txtIDuser.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblIDUser
            // 
            resources.ApplyResources(this.lblIDUser, "lblIDUser");
            this.lblIDUser.Name = "lblIDUser";
            // 
            // lblNuevaContra
            // 
            resources.ApplyResources(this.lblNuevaContra, "lblNuevaContra");
            this.lblNuevaContra.Name = "lblNuevaContra";
            // 
            // txtNuevaContra
            // 
            resources.ApplyResources(this.txtNuevaContra, "txtNuevaContra");
            this.txtNuevaContra.Name = "txtNuevaContra";
            // 
            // btnCambiarContra
            // 
            resources.ApplyResources(this.btnCambiarContra, "btnCambiarContra");
            this.btnCambiarContra.Name = "btnCambiarContra";
            this.btnCambiarContra.UseVisualStyleBackColor = true;
            this.btnCambiarContra.Click += new System.EventHandler(this.btnCambiarContra_Click);
            // 
            // btnRegresar
            // 
            resources.ApplyResources(this.btnRegresar, "btnRegresar");
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // cambiarContra
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.btnCambiarContra);
            this.Controls.Add(this.txtNuevaContra);
            this.Controls.Add(this.lblNuevaContra);
            this.Controls.Add(this.lblIDUser);
            this.Controls.Add(this.txtIDuser);
            this.Controls.Add(this.dgvUsuarios);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "cambiarContra";
            this.Load += new System.EventHandler(this.cambiarContra_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.TextBox txtIDuser;
        private System.Windows.Forms.Label lblIDUser;
        private System.Windows.Forms.Label lblNuevaContra;
        private System.Windows.Forms.TextBox txtNuevaContra;
        private System.Windows.Forms.Button btnCambiarContra;
        private System.Windows.Forms.Button btnRegresar;
    }
}