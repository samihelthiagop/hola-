using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GestionCentroMedico.Program;
using System.Data.SqlClient;

namespace GestionCentroMedico
{
    public partial class Vermedicos : Form
    {
        private int _idMedicoEnEdicion = 0;
        public Vermedicos()
        {
            InitializeComponent();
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
                using (var pen = new Pen(Color.FromArgb(231, 76, 60), 4))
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

        private void CargarDataGridView()
        {
            List<Medicos> listaMedicos = Medicos.GestorMedicos.ObtenerMedicos();
            dgvMedicos.DataSource = null;
            dgvMedicos.DataSource = listaMedicos;
            dgvMedicos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void Vermedicos_Load_1(object sender, EventArgs e)
        {
            CargarDataGridView();
            /// configuracion del datagridview
            dgvMedicos.ReadOnly = true;
            dgvMedicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicos.AllowUserToAddRows = false;
            dgvMedicos.AutoGenerateColumns = true;
        }

        private void btnEliminarMedicos_Click(object sender, EventArgs e)
        {
            if (dgvMedicos.CurrentRow != null)
            {
                int idAEliminar = Convert.ToInt32(dgvMedicos.CurrentRow.Cells["Id"].Value);
                var resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar este médico?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    Medicos.GestorMedicos.EliminarMedico(idAEliminar);
                    CargarDataGridView();
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un médico para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvMedicos.CurrentRow != null && dgvMedicos.CurrentRow.Index >= 0)
            {
                Medicos medicoSeleccionado = dgvMedicos.CurrentRow.DataBoundItem as Medicos;
                _idMedicoEnEdicion = medicoSeleccionado.Id;
                int indiceEncontrado = cmbEspecialidades.FindStringExact(medicoSeleccionado.Especialidad);

                if (indiceEncontrado != -1)
                {
                    cmbEspecialidades.SelectedIndex = indiceEncontrado;
                }
                else
                {
                    cmbEspecialidades.Text = medicoSeleccionado.Especialidad;
                }


                if (medicoSeleccionado != null)
                {
                    MostrarFormActualizar();
                    nombreMedico.Text = medicoSeleccionado.Nombre;
                    apellidoMedico.Text = medicoSeleccionado.Apellido;
                    dniMedico.Text = medicoSeleccionado.DNI.ToString();
                    dateTimePickerFechaNacimiento.Text = medicoSeleccionado.FechaNacimiento.ToString("dd/MM/yyyy");
                    matriculaMedico.Text = medicoSeleccionado.Matricula;
                    emailMedico.Text = medicoSeleccionado.Email;
                    telefonoMedico.Text = medicoSeleccionado.Telefono;

                    CargarDataGridView();
                }
                else
                {
                    MessageBox.Show("Error: No se pudo obtener la información del médico seleccionado.", "Error Interno", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un médico del listado para actualizar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void MostrarFormActualizar()
        {
            // Buscar el labelEdicion dinámicamente
            Control labelEdicion = this.Controls.Find("panelEdicion", true).FirstOrDefault()?.Controls.Find("labelEdicion", true).FirstOrDefault();
            if (labelEdicion != null) labelEdicion.Visible = true;
            
            label1.Visible = true;
            nombreMedico.Visible = true;
            label2.Visible = true;
            apellidoMedico.Visible = true;
            label3.Visible = true;
            dniMedico.Visible = true;
            label5.Visible = true;
            cmbEspecialidades.Visible = true;
            label6.Visible = true;
            matriculaMedico.Visible = true;
            label7.Visible = true;
            label4.Visible = true;
            dateTimePickerFechaNacimiento.Visible = true;
            emailMedico.Visible = true;
            label8.Visible = true;
            telefonoMedico.Visible = true;
            btnGuardar.Visible = true;
        }

        private void QuitarFormActualizar()
        {
            // Buscar el labelEdicion dinámicamente
            Control labelEdicion = this.Controls.Find("panelEdicion", true).FirstOrDefault()?.Controls.Find("labelEdicion", true).FirstOrDefault();
            if (labelEdicion != null) labelEdicion.Visible = false;
            
            label1.Visible = false;
            nombreMedico.Visible = false;
            label2.Visible = false;
            apellidoMedico.Visible = false;
            label3.Visible = false;
            dniMedico.Visible = false;
            label4.Visible = false;
            dateTimePickerFechaNacimiento.Visible = false;
            label5.Visible = false;
            cmbEspecialidades.Visible = false;
            label6.Visible = false;
            matriculaMedico.Visible = false;
            label7.Visible = false;
            emailMedico.Visible = false;
            label8.Visible = false;
            telefonoMedico.Visible = false;
            btnGuardar.Visible = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_idMedicoEnEdicion == 0)
            {
                MessageBox.Show("Error: No se ha seleccionado un médico para actualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(nombreMedico.Text) ||
                string.IsNullOrWhiteSpace(apellidoMedico.Text) ||
                string.IsNullOrWhiteSpace(dniMedico.Text) ||
                string.IsNullOrWhiteSpace(matriculaMedico.Text) ||
                string.IsNullOrWhiteSpace(emailMedico.Text) ||
                string.IsNullOrWhiteSpace(telefonoMedico.Text) ||
                cmbEspecialidades.SelectedItem == null)
            {
                MessageBox.Show("Por favor complete todos los campos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (System.Text.RegularExpressions.Regex.IsMatch(nombreMedico.Text, @"[@0-9]"))
            {
                MessageBox.Show("El nombre no puede contener números ni el símbolo @.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (System.Text.RegularExpressions.Regex.IsMatch(apellidoMedico.Text, @"[@0-9]"))
            {
                MessageBox.Show("El apellido no puede contener números ni el símbolo @.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(dniMedico.Text, out _))
            {
                MessageBox.Show("El DNI debe ser un número válido.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(emailMedico.Text, pattern))
            {
                MessageBox.Show("El formato del email no es válido.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dateTimePickerFechaNacimiento.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser en el futuro.", "Error de Fecha", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int edad = DateTime.Now.Year - dateTimePickerFechaNacimiento.Value.Year;
            if (edad < 18 || edad > 100)
            {
                MessageBox.Show("La edad calculada no es válida para un médico (debe ser mayor a 18 años).", "Error de Fecha", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                Medicos medicoEditado = new Medicos
                {
                    Id = _idMedicoEnEdicion,
                    Nombre = nombreMedico.Text,
                    Apellido = apellidoMedico.Text,
                    DNI = Convert.ToInt32(dniMedico.Text),
                    FechaNacimiento = DateOnly.FromDateTime(dateTimePickerFechaNacimiento.Value),
                    Especialidad = cmbEspecialidades.Text,
                    Matricula = matriculaMedico.Text,
                    Email = emailMedico.Text,
                    Telefono = telefonoMedico.Text
                };

                if (Medicos.GestorMedicos.ModificarMedico(medicoEditado))
                {
                    MessageBox.Show("Médico actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    QuitarFormActualizar();
                    _idMedicoEnEdicion = 0;
                    CargarDataGridView();
                }
                else
                {
                    MessageBox.Show("Error al guardar. No se encontró el médico en el registro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: El DNI no tiene el formato correcto.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMedicos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
