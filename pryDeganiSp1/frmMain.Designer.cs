namespace pryDeganiSp1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI controls
        private System.Windows.Forms.GroupBox gbEspecialidades;
        private System.Windows.Forms.Label lblEspId;
        private System.Windows.Forms.TextBox txtEspId;
        private System.Windows.Forms.Label lblEspNombre;
        private System.Windows.Forms.TextBox txtEspNombre;
        private System.Windows.Forms.Button btnAgregarEsp;

        private System.Windows.Forms.GroupBox gbMedicos;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.Label lblMedNombre;
        private System.Windows.Forms.TextBox txtMedNombre;
        private System.Windows.Forms.Label lblMedEsp;
        private System.Windows.Forms.ComboBox cmbMedEspecialidad;
        private System.Windows.Forms.Button btnAgregarMed;

        private System.Windows.Forms.GroupBox gbConsulta;
        private System.Windows.Forms.Label lblConsultaEsp;
        private System.Windows.Forms.ComboBox cmbConsultaEspecialidad;
        private System.Windows.Forms.DataGridView dgvMedicos;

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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gbEspecialidades = new System.Windows.Forms.GroupBox();
            this.lblEspId = new System.Windows.Forms.Label();
            this.txtEspId = new System.Windows.Forms.TextBox();
            this.lblEspNombre = new System.Windows.Forms.Label();
            this.txtEspNombre = new System.Windows.Forms.TextBox();
            this.btnAgregarEsp = new System.Windows.Forms.Button();

            this.gbMedicos = new System.Windows.Forms.GroupBox();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.lblMedNombre = new System.Windows.Forms.Label();
            this.txtMedNombre = new System.Windows.Forms.TextBox();
            this.lblMedEsp = new System.Windows.Forms.Label();
            this.cmbMedEspecialidad = new System.Windows.Forms.ComboBox();
            this.btnAgregarMed = new System.Windows.Forms.Button();

            this.gbConsulta = new System.Windows.Forms.GroupBox();
            this.lblConsultaEsp = new System.Windows.Forms.Label();
            this.cmbConsultaEspecialidad = new System.Windows.Forms.ComboBox();
            this.dgvMedicos = new System.Windows.Forms.DataGridView();

            // 
            // Form1
            // 
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 540);
            this.Name = "Form1";
            this.Text = "Gestión de Médicos y Especialidades";

            // gbEspecialidades
            this.gbEspecialidades.Text = "Especialidades";
            this.gbEspecialidades.Location = new System.Drawing.Point(12, 12);
            this.gbEspecialidades.Size = new System.Drawing.Size(360, 130);
            this.gbEspecialidades.Controls.Add(this.lblEspId);
            this.gbEspecialidades.Controls.Add(this.txtEspId);
            this.gbEspecialidades.Controls.Add(this.lblEspNombre);
            this.gbEspecialidades.Controls.Add(this.txtEspNombre);
            this.gbEspecialidades.Controls.Add(this.btnAgregarEsp);

            // lblEspId
            this.lblEspId.Text = "Número:";
            this.lblEspId.Location = new System.Drawing.Point(12, 25);
            this.lblEspId.AutoSize = true;

            // txtEspId
            this.txtEspId.Location = new System.Drawing.Point(100, 22);
            this.txtEspId.Size = new System.Drawing.Size(240, 20);

            // lblEspNombre
            this.lblEspNombre.Text = "Nombre:";
            this.lblEspNombre.Location = new System.Drawing.Point(12, 60);
            this.lblEspNombre.AutoSize = true;

            // txtEspNombre
            this.txtEspNombre.Location = new System.Drawing.Point(100, 57);
            this.txtEspNombre.Size = new System.Drawing.Size(240, 20);

            // btnAgregarEsp
            this.btnAgregarEsp.Text = "Agregar Especialidad";
            this.btnAgregarEsp.Location = new System.Drawing.Point(100, 90);
            this.btnAgregarEsp.Size = new System.Drawing.Size(140, 25);
            this.btnAgregarEsp.Click += new System.EventHandler(this.btnAgregarEsp_Click);

            // gbMedicos
            this.gbMedicos.Text = "Médicos";
            this.gbMedicos.Location = new System.Drawing.Point(12, 150);
            this.gbMedicos.Size = new System.Drawing.Size(360, 170);
            this.gbMedicos.Controls.Add(this.lblMatricula);
            this.gbMedicos.Controls.Add(this.txtMatricula);
            this.gbMedicos.Controls.Add(this.lblMedNombre);
            this.gbMedicos.Controls.Add(this.txtMedNombre);
            this.gbMedicos.Controls.Add(this.lblMedEsp);
            this.gbMedicos.Controls.Add(this.cmbMedEspecialidad);
            this.gbMedicos.Controls.Add(this.btnAgregarMed);

            // lblMatricula
            this.lblMatricula.Text = "Matrícula:";
            this.lblMatricula.Location = new System.Drawing.Point(12, 25);
            this.lblMatricula.AutoSize = true;

            // txtMatricula
            this.txtMatricula.Location = new System.Drawing.Point(100, 22);
            this.txtMatricula.Size = new System.Drawing.Size(240, 20);

            // lblMedNombre
            this.lblMedNombre.Text = "Nombre:";
            this.lblMedNombre.Location = new System.Drawing.Point(12, 60);
            this.lblMedNombre.AutoSize = true;

            // txtMedNombre
            this.txtMedNombre.Location = new System.Drawing.Point(100, 57);
            this.txtMedNombre.Size = new System.Drawing.Size(240, 20);

            // lblMedEsp
            this.lblMedEsp.Text = "Especialidad:";
            this.lblMedEsp.Location = new System.Drawing.Point(12, 95);
            this.lblMedEsp.AutoSize = true;

            // cmbMedEspecialidad
            this.cmbMedEspecialidad.Location = new System.Drawing.Point(100, 92);
            this.cmbMedEspecialidad.Size = new System.Drawing.Size(240, 21);
            this.cmbMedEspecialidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // btnAgregarMed
            this.btnAgregarMed.Text = "Agregar Médico";
            this.btnAgregarMed.Location = new System.Drawing.Point(100, 125);
            this.btnAgregarMed.Size = new System.Drawing.Size(140, 25);
            this.btnAgregarMed.Click += new System.EventHandler(this.btnAgregarMed_Click);

            // gbConsulta
            this.gbConsulta.Text = "Consulta por Especialidad";
            this.gbConsulta.Location = new System.Drawing.Point(390, 12);
            this.gbConsulta.Size = new System.Drawing.Size(390, 500);
            this.gbConsulta.Controls.Add(this.lblConsultaEsp);
            this.gbConsulta.Controls.Add(this.cmbConsultaEspecialidad);
            this.gbConsulta.Controls.Add(this.dgvMedicos);

            // lblConsultaEsp
            this.lblConsultaEsp.Text = "Especialidad:";
            this.lblConsultaEsp.Location = new System.Drawing.Point(12, 25);
            this.lblConsultaEsp.AutoSize = true;

            // cmbConsultaEspecialidad
            this.cmbConsultaEspecialidad.Location = new System.Drawing.Point(100, 22);
            this.cmbConsultaEspecialidad.Size = new System.Drawing.Size(260, 21);
            this.cmbConsultaEspecialidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConsultaEspecialidad.SelectedIndexChanged += new System.EventHandler(this.cmbConsultaEspecialidad_SelectedIndexChanged);

            // dgvMedicos
            this.dgvMedicos.Location = new System.Drawing.Point(15, 60);
            this.dgvMedicos.Size = new System.Drawing.Size(360, 420);
            this.dgvMedicos.AllowUserToAddRows = false;
            this.dgvMedicos.AllowUserToDeleteRows = false;
            this.dgvMedicos.ReadOnly = true;
            this.dgvMedicos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicos.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn() { Name = "Matricula", HeaderText = "Matrícula" });
            this.dgvMedicos.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn() { Name = "Nombre", HeaderText = "Nombre" });

            // Add controls to form
            this.Controls.Add(this.gbEspecialidades);
            this.Controls.Add(this.gbMedicos);
            this.Controls.Add(this.gbConsulta);

            this.ResumeLayout(false);
        }

        #endregion
    }
}

