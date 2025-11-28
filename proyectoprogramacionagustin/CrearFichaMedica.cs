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
    public partial class CrearFichaMedica : Form
    {
        public CrearFichaMedica()
        {
            InitializeComponent();
            CargarCombos();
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

        private void PanelCard_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel != null)
            {
                using (var path = RoundedRectangle(new Rectangle(0, 0, panel.Width, panel.Height), 15))
                {
                    panel.Region = new Region(path);
                }
            }
        }

        private void ButtonRounded_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                using (var path = RoundedRectangle(new Rectangle(0, 0, btn.Width, btn.Height), 15))
                {
                    btn.Region = new Region(path);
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

        private void CargarCombos()
        {
            cmbPaciente.DataSource = Pacientes.GestorPacientes.ObtenerPacientes();
            cmbPaciente.DisplayMember = "NombreCompletoConID";
            cmbPaciente.ValueMember = "Id";
            cmbPaciente.SelectedIndex = -1;
            cmbMedico.DataSource = Medicos.GestorMedicos.ObtenerMedicos();
            cmbMedico.DisplayMember = "NombreCompletoConID";
            cmbMedico.ValueMember = "Id";
            cmbMedico.SelectedIndex = -1;
        }

        private void btnGuardarCita_Click_1(object sender, EventArgs e)
        {
            if (cmbPaciente.SelectedItem == null || cmbMedico.SelectedItem == null || 
                string.IsNullOrWhiteSpace(txtDiagnostico.Text) || string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Debe completar todos los campos obligatorios: paciente, médico, motivo y diagnóstico.", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pacienteSel = cmbPaciente.SelectedItem as Pacientes;
            var medicoSel = cmbMedico.SelectedItem as Medicos;

            FichaMedica nuevaFicha = new FichaMedica
            {
                PacienteId = pacienteSel.Id,
                PacienteNombreCompleto = $"{pacienteSel.Nombre} {pacienteSel.Apellido}",
                MedicoId = medicoSel.Id,
                MedicoNombreCompleto = $"{medicoSel.Nombre} {medicoSel.Apellido}",
                MotivoConsulta = txtMotivo.Text,
                Diagnostico = txtDiagnostico.Text,
                FechaConsulta = DateTime.Now,
                FechaHoraAtencion = DateTime.Now
            };

            GestorFichaMedicas.AgregarFicha(nuevaFicha);
            MessageBox.Show("Ficha médica registrada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
