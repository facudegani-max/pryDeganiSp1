using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryDeganiSp1
{
    public partial class Form1 : Form
    {
        // Data models
        class Especialidad
        {
            public int Numero { get; set; }
            public string Nombre { get; set; }
            public override string ToString() => Nombre;
        }

        class Medico
        {
            public int Matricula { get; set; }
            public string Nombre { get; set; }
            public int EspecialidadNumero { get; set; }
        }

        // In-memory storage
        private List<Especialidad> especialidades = new List<Especialidad>();
        private List<Medico> medicos = new List<Medico>();

        public Form1()
        {
            InitializeComponent();

            // Initialize sample data (optional)
            // Refrescar combos
            RefrescarCombos();
        }

        private void RefrescarCombos()
        {
            cmbMedEspecialidad.Items.Clear();
            cmbConsultaEspecialidad.Items.Clear();

            foreach (var e in especialidades)
            {
                cmbMedEspecialidad.Items.Add(e);
                cmbConsultaEspecialidad.Items.Add(e);
            }

            if (cmbMedEspecialidad.Items.Count > 0)
                cmbMedEspecialidad.SelectedIndex = 0;
            if (cmbConsultaEspecialidad.Items.Count > 0)
                cmbConsultaEspecialidad.SelectedIndex = 0;
        }

        private void btnAgregarEsp_Click(object sender, EventArgs e)
        {
            // Validar
            if (string.IsNullOrWhiteSpace(txtEspId.Text) || string.IsNullOrWhiteSpace(txtEspNombre.Text))
            {
                MessageBox.Show("Complete todos los campos de la especialidad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtEspId.Text, out int numero) || numero <= 0)
            {
                MessageBox.Show("El número de especialidad debe ser un entero positivo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (especialidades.Any(x => x.Numero == numero))
            {
                MessageBox.Show("Ya existe una especialidad con ese número.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var nueva = new Especialidad() { Numero = numero, Nombre = txtEspNombre.Text.Trim() };
            especialidades.Add(nueva);
            RefrescarCombos();

            txtEspId.Clear();
            txtEspNombre.Clear();

            MessageBox.Show("Especialidad agregada correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAgregarMed_Click(object sender, EventArgs e)
        {
            // Validar
            if (string.IsNullOrWhiteSpace(txtMatricula.Text) || string.IsNullOrWhiteSpace(txtMedNombre.Text) || cmbMedEspecialidad.SelectedItem == null)
            {
                MessageBox.Show("Complete todos los campos del médico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtMatricula.Text, out int matricula) || matricula <= 0)
            {
                MessageBox.Show("La matrícula debe ser un entero positivo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (medicos.Any(x => x.Matricula == matricula))
            {
                MessageBox.Show("Ya existe un médico con esa matrícula.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var esp = (Especialidad)cmbMedEspecialidad.SelectedItem;

            var nuevo = new Medico() { Matricula = matricula, Nombre = txtMedNombre.Text.Trim(), EspecialidadNumero = esp.Numero };
            medicos.Add(nuevo);

            txtMatricula.Clear();
            txtMedNombre.Clear();

            MessageBox.Show("Médico agregado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // If the new medico belongs to currently selected consulta especialidad, refresh grid
            if (cmbConsultaEspecialidad.SelectedItem is Especialidad selectedConsulta && selectedConsulta.Numero == esp.Numero)
            {
                MostrarMedicosPorEspecialidad(esp.Numero);
            }
        }

        private void cmbConsultaEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbConsultaEspecialidad.SelectedItem is Especialidad esp)
            {
                MostrarMedicosPorEspecialidad(esp.Numero);
            }
            else
            {
                dgvMedicos.Rows.Clear();
            }
        }

        private void MostrarMedicosPorEspecialidad(int numeroEsp)
        {
            dgvMedicos.Rows.Clear();
            var lista = medicos.Where(m => m.EspecialidadNumero == numeroEsp).ToList();
            foreach (var m in lista)
            {
                dgvMedicos.Rows.Add(m.Matricula, m.Nombre);
            }
        }
    }
}
