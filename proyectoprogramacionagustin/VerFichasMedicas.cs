using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionCentroMedico
{
    public partial class VerFichasMedicas : Form
    {
        private FichaMedica _citaEnEdicion = null;
        public VerFichasMedicas()
        {
            InitializeComponent();
            this.Text = "Historial de Citas Médicas Registradas";
            CargarCitasDataGridView();
            dgvCitas.ReadOnly = true;
            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.AllowUserToAddRows = false;
            dgvCitas.AutoGenerateColumns = true;
            CargarCombosEdicion();
        }

        private void PanelHeader_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel != null)
            {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    panel.ClientRectangle, Color.White, Color.FromArgb(250, 252, 252), 90F))
                {
                    e.Graphics.FillRectangle(brush, panel.ClientRectangle);
                }
                using (var pen = new Pen(Color.FromArgb(155, 89, 182), 4))
                {
                    e.Graphics.DrawLine(pen, 0, panel.Height - 2, panel.Width, panel.Height - 2);
                }
            }
        }

        private System.Drawing.Drawing2D.GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            if (radius == 0) { path.AddRectangle(bounds); return path; }
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
        private void CargarCitasDataGridView()
        {
            try
            {
                List<FichaMedica> citas = GestorFichaMedicas.ObtenerTodas();

                dgvCitas.DataSource = null;
                dgvCitas.DataSource = citas;

                if (dgvCitas.Columns.Count > 0)
                {
                    dgvCitas.Columns["Id"].HeaderText = "ID Cita";
                    dgvCitas.Columns["PacienteId"].Visible = false;
                    dgvCitas.Columns["MedicoId"].Visible = false;
                    dgvCitas.Columns["PacienteNombreCompleto"].HeaderText = "Paciente";
                    dgvCitas.Columns["MedicoNombreCompleto"].HeaderText = "Médico Tratante";
                    dgvCitas.Columns["FechaConsulta"].HeaderText = "Fecha Consulta";
                    dgvCitas.Columns["FechaHoraAtencion"].HeaderText = "Registrado";
                    dgvCitas.Columns["MotivoConsulta"].HeaderText = "Motivo";
                    dgvCitas.Columns["Diagnostico"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvCitas.Columns["Diagnostico"].HeaderText = "Diagnóstico";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar las citas: {ex.Message}", "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRecargar_Click(object sender, EventArgs e)
        {
            CargarCitasDataGridView();
        }

        private void dgvCitas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnVerDetalle_Click_1(sender, e);
            }
        }

        private void btnVerDetalle_Click_1(object sender, EventArgs e)
        {
            if (dgvCitas.CurrentRow != null)
            {
                var citaSeleccionada = dgvCitas.CurrentRow.DataBoundItem as FichaMedica;

                if (citaSeleccionada != null)
                {
                    string detalle =
                        $"--- DETALLE DE FICHA MÉDICA ---\n\n" +
                        $"ID de Cita: {citaSeleccionada.Id}\n" +
                        $"Paciente: {citaSeleccionada.PacienteNombreCompleto}\n" +
                        $"Médico: {citaSeleccionada.MedicoNombreCompleto}\n" +
                        $"Fecha de Consulta: {citaSeleccionada.FechaConsulta.ToString("dd/MM/yyyy")}\n" +
                        $"Fecha y Hora de Registro: {citaSeleccionada.FechaHoraAtencion.ToString("dd/MM/yyyy HH:mm")}\n\n" +
                        $"MOTIVO DE CONSULTA:\n" +
                        "--------------------------------------------------\n" +
                        $"{citaSeleccionada.MotivoConsulta}\n\n" +
                        $"DIAGNÓSTICO COMPLETO:\n" +
                        "--------------------------------------------------\n" +
                        $"{citaSeleccionada.Diagnostico}";

                    MessageBox.Show(detalle, $"Detalle de Cita ID: {citaSeleccionada.Id}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una fila para ver el detalle.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MostrarForm()
        {
            label1.Visible = true;
            label10.Visible = true;
            label9.Visible = true;
            cmbMedico.Visible = true;
            cmbPaciente.Visible = true;
            txtDiagnostico.Visible = true;
            btnActualizarCita.Visible = true;
        }

        private void OcultarForm()
        {
            label1.Visible = false;
            label10.Visible = false;
            label9.Visible = false;
            cmbMedico.Visible = false;
            cmbPaciente.Visible = false;
            txtDiagnostico.Visible = false;
            btnActualizarCita.Visible = false;

        }
        private void CargarCombosEdicion()
        {
            cmbPaciente.DataSource = Pacientes.GestorPacientes.ObtenerPacientes();
            cmbPaciente.DisplayMember = "NombreCompletoConID";
            cmbPaciente.ValueMember = "Id";

            cmbMedico.DataSource = Medicos.GestorMedicos.ObtenerMedicos();
            cmbMedico.DisplayMember = "NombreCompletoConID";
            cmbMedico.ValueMember = "Id";
        }
        private void btnModificarCita_Click(object sender, EventArgs e)
        {
            if (dgvCitas.CurrentRow == null || dgvCitas.CurrentRow.Index < 0)
            {
                MessageBox.Show("Por favor, selecciona una cita para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var citaSeleccionada = dgvCitas.CurrentRow.DataBoundItem as FichaMedica;

            if (citaSeleccionada != null)
            {
                _citaEnEdicion = citaSeleccionada;
                cmbPaciente.SelectedValue = _citaEnEdicion.PacienteId;
                cmbMedico.SelectedValue = _citaEnEdicion.MedicoId;
                txtDiagnostico.Text = _citaEnEdicion.Diagnostico;
                MostrarForm();
            }
        }

        private void btnActualizarCita_Click(object sender, EventArgs e)
        {
            if (_citaEnEdicion == null)
            {
                MessageBox.Show("Error: No hay una cita en edición.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDiagnostico.Text))
            {
                MessageBox.Show("El diagnóstico no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _citaEnEdicion.Diagnostico = txtDiagnostico.Text;

                if (GestorFichaMedicas.ModificarCita(_citaEnEdicion))
                {
                    MessageBox.Show("Diagnóstico actualizado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    OcultarForm();
                    _citaEnEdicion = null;
                    CargarCitasDataGridView();
                }
                else
                {
                    MessageBox.Show("Error al guardar: La cita no se encontró en el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCitas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvCitas.CurrentRow != null)
            {
                int idAEliminar = Convert.ToInt32(dgvCitas.CurrentRow.Cells["Id"].Value);
                var resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar esta ficha medica?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    GestorFichaMedicas.EliminarFicha(idAEliminar);
                    CargarCitasDataGridView();
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una ficha para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
