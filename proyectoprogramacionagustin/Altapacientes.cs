using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Data.SqlClient;
using static GestionCentroMedico.Program;

namespace GestionCentroMedico
{
    public partial class Altapacientes : Form
    {
        public static List<Pacientes> ListaPacientes = new List<Pacientes>();
        public Altapacientes()
        {
            InitializeComponent();
            
        }

        private void PanelHeader_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel != null)
            {
                // Crear gradiente sutil
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    panel.ClientRectangle,
                    Color.White,
                    Color.FromArgb(250, 252, 252),
                    90F))
                {
                    e.Graphics.FillRectangle(brush, panel.ClientRectangle);
                }
                
                // Línea decorativa en la parte inferior
                using (var pen = new Pen(Color.FromArgb(26, 188, 156), 4))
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
                // Crear bordes redondeados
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
                // Crear bordes redondeados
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

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            // Esquinas redondeadas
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

        private void Altapacientes_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            string Nombre = nombrePaciente.Text;
            string Apellido = nombreApellido.Text;
            string dni = dniPaciente.Text;
            string Genero = buttonMasculino.Checked ? "Masculino" : buttonFemenino.Checked ? "Femenino" : "";
            string Domicilio = domicilioPaciente.Text;
            string Email = emailPaciente.Text;
            DateOnly FechaNacimiento = DateOnly.FromDateTime(dateTimePickerFechaNacimiento.Value);
            int Edad = DateTime.Now.Year - FechaNacimiento.Year;
            if (string.IsNullOrWhiteSpace(nombrePaciente.Text) ||
                string.IsNullOrWhiteSpace(nombreApellido.Text) ||
                string.IsNullOrWhiteSpace(dniPaciente.Text) ||
                string.IsNullOrWhiteSpace(domicilioPaciente.Text) ||
                string.IsNullOrWhiteSpace(emailPaciente.Text) ||
                (!buttonMasculino.Checked && !buttonFemenino.Checked))
            {
                MessageBox.Show("Por favor complete todos los campos obligatorios.");
                return;
            }
            if (Regex.IsMatch(Nombre, @"[@0-9]"))
            {
                MessageBox.Show("El nombre no puede contener números ni el símbolo @.");
                return;
            }
            if (Regex.IsMatch(Apellido, @"[@0-9]"))
            {
                MessageBox.Show("El apellido no puede contener números ni el símbolo @.");
                return;
            }
            if (!int.TryParse(dniPaciente.Text, out _))
            {
                MessageBox.Show("El DNI debe ser un número válido.");
                return;
            }
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(emailPaciente.Text, pattern))
            {
                MessageBox.Show("El formato del email no es válido.");
                return;
            }
            if (dateTimePickerFechaNacimiento.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser en el futuro.");
                return;
            }
            if (dniPaciente.TextLength != 8)
            {
                MessageBox.Show("El DNI debe tener entre 8 dígitos.");
                return;
            }
            int edad = DateTime.Now.Year - dateTimePickerFechaNacimiento.Value.Year;
            if (edad < 0 || edad > 120)
            {
                MessageBox.Show("La edad calculada no es válida.");
                return;
            }
            var nuevoPaciente = new Pacientes
            {
                Nombre = Nombre,
                Apellido = Apellido,
                DNI = dni,
                Genero = Genero,
                Domicilio = Domicilio,
                Email = Email,
                FechaNacimiento = FechaNacimiento,
                Edad = Edad
            };
            Pacientes.GestorPacientes.AgregarPaciente(nuevoPaciente);
            MessageBox.Show("Paciente agregado con éxito.");
            BorrarDatos();
        }

        private void BorrarDatos()
        {
            nombrePaciente.Clear();
            nombreApellido.Clear();
            dniPaciente.Clear();
            buttonMasculino.Checked = false;
            buttonFemenino.Checked = false;
            domicilioPaciente.Clear();
            emailPaciente.Clear();
            dateTimePickerFechaNacimiento.Value = DateTime.Now;
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
