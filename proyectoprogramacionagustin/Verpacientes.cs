using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Newtonsoft.Json.Bson;

namespace GestionCentroMedico
{
    public partial class Verpacientes : Form
    {
        public int PacienteEnEdicionId = 0;
        public Verpacientes()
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
                using (var pen = new Pen(Color.FromArgb(26, 188, 156), 4))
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
            List<Pacientes> listaPacientes = Pacientes.GestorPacientes.ObtenerPacientes();
            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = listaPacientes;
            dgvPacientes.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
        private void Verpacientes_Load(object sender, EventArgs e)
        {
            CargarDataGridView();
            /// configuracion del datagridview
            dgvPacientes.ReadOnly = true;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AutoGenerateColumns = true;
        }

        private void MostrarFormActualizar()
        {
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;
            label5.Visible = true;
            label6.Visible = true;
            label7.Visible = true;
            nombrePaciente.Visible = true;
            nombreApellido.Visible = true;
            dniPaciente.Visible = true;
            domicilioPaciente.Visible = true;
            emailPaciente.Visible = true;
            buttonMasculino.Visible = true;
            buttonFemenino.Visible = true;
            dateTimePickerFechaNacimiento.Visible = true;
            button3.Visible = true;
        }

        private void QuitarFormActualizar()
        {
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            nombrePaciente.Visible = false;
            nombreApellido.Visible = false;
            dniPaciente.Visible = false;
            domicilioPaciente.Visible = false;
            emailPaciente.Visible = false;
            buttonMasculino.Visible = false;
            buttonFemenino.Visible = false;
            dateTimePickerFechaNacimiento.Visible = false;
            button3.Visible = false;
        }   

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvPacientes.CurrentRow != null)
            {
                int idAEliminar = Convert.ToInt32(dgvPacientes.CurrentRow.Cells["Id"].Value);
                var resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar este paciente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    Pacientes.GestorPacientes.EliminarPaciente(idAEliminar);
                    CargarDataGridView();
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un paciente para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvPacientes.CurrentRow != null && dgvPacientes.CurrentRow.Index >= 0)
            {
                Pacientes pacienteSeleccionado = dgvPacientes.CurrentRow.DataBoundItem as Pacientes;

                if (pacienteSeleccionado != null)
                {
                    PacienteEnEdicionId = pacienteSeleccionado.Id;

                    MostrarFormActualizar();

                    nombrePaciente.Text = pacienteSeleccionado.Nombre;
                    nombreApellido.Text = pacienteSeleccionado.Apellido;
                    dniPaciente.Text = pacienteSeleccionado.DNI;
                    domicilioPaciente.Text = pacienteSeleccionado.Domicilio;
                    emailPaciente.Text = pacienteSeleccionado.Email;

                    buttonMasculino.Checked = (pacienteSeleccionado.Genero == "Masculino");
                    buttonFemenino.Checked = (pacienteSeleccionado.Genero == "Femenino");

                    dateTimePickerFechaNacimiento.Value = pacienteSeleccionado.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
                }
                else
                {
                    MessageBox.Show("Error: No se pudo obtener la información del paciente seleccionado.", "Error Interno", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un paciente del listado para actualizar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (PacienteEnEdicionId == 0)
            {
                MessageBox.Show("Error: No hay paciente seleccionado para actualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(nombrePaciente.Text) ||
                string.IsNullOrWhiteSpace(nombreApellido.Text) ||
                string.IsNullOrWhiteSpace(dniPaciente.Text) ||
                string.IsNullOrWhiteSpace(domicilioPaciente.Text) ||
                string.IsNullOrWhiteSpace(emailPaciente.Text) ||
                (!buttonMasculino.Checked && !buttonFemenino.Checked))
            {
                MessageBox.Show("Por favor complete todos los campos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (System.Text.RegularExpressions.Regex.IsMatch(nombrePaciente.Text, @"[@0-9]"))
            {
                MessageBox.Show("El nombre no puede contener números ni el símbolo @.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (System.Text.RegularExpressions.Regex.IsMatch(nombreApellido.Text, @"[@0-9]"))
            {
                MessageBox.Show("El apellido no puede contener números ni el símbolo @.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(dniPaciente.Text, out _))
            {
                MessageBox.Show("El DNI debe ser un número válido.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dniPaciente.TextLength < 7 || dniPaciente.TextLength > 8)
            {
                MessageBox.Show("El DNI debe tener entre 7 y 8 dígitos.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(emailPaciente.Text, pattern))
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
            if (edad < 0 || edad > 120) 
            {
                MessageBox.Show("La edad calculada no es válida. Verifique la fecha.", "Error de Fecha", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                DateOnly FechaNacimiento = DateOnly.FromDateTime(dateTimePickerFechaNacimiento.Value);

                Pacientes pacienteEditado = new Pacientes
                {
                    Id = PacienteEnEdicionId,
                    Nombre = nombrePaciente.Text,
                    Apellido = nombreApellido.Text,
                    DNI = dniPaciente.Text,
                    Genero = buttonMasculino.Checked ? "Masculino" : "Femenino",
                    Domicilio = domicilioPaciente.Text,
                    Email = emailPaciente.Text,
                    FechaNacimiento = FechaNacimiento,
                    Edad = edad
                };

                if (Pacientes.GestorPacientes.ModificarPaciente(pacienteEditado))
                {
                    MessageBox.Show("Paciente actualizado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    QuitarFormActualizar();
                    PacienteEnEdicionId= 0;
                    CargarDataGridView();
                }
                else
                {
                    MessageBox.Show("Error al actualizar. ID del paciente no encontrado en el gestor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar o convertir datos: {ex.Message}", "Error de Guardado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
