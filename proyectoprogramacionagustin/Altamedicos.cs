using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace GestionCentroMedico
{
    public partial class Altamedicos : Form
    {
        public static List<Medicos> listaMedicos = new List<Medicos>();
        public Altamedicos()
        {
            InitializeComponent();
        }

        private void PanelHeader_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel != null)
            {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    panel.ClientRectangle,
                    Color.White,
                    Color.FromArgb(250, 252, 252),
                    90F))
                {
                    e.Graphics.FillRectangle(brush, panel.ClientRectangle);
                }
                using (var pen = new Pen(Color.FromArgb(231, 76, 60), 4))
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

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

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

        private void Altamedicos_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = nombreMedico.Text;
            string apellido = apellidoMedico.Text;
            int dni = int.Parse(dniMedico.Text);
            DateOnly fechaNacimiento = DateOnly.FromDateTime(dateTimePickerFechaNacimiento.Value);
            string especialidad = cmbEspecialidades.Text;
            string matricula = matriculaMedico.Text;
            string email = emailMedico.Text;
            string telefono = telefonoMedico.Text;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || dni <= 0
               || string.IsNullOrWhiteSpace(especialidad) ||
                string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }
            if (Regex.IsMatch(nombre, @"[@0-9]"))
            {
                MessageBox.Show("El nombre no puede contener números ni el símbolo @.");
                return;
            }
            if (Regex.IsMatch(apellido, @"[@0-9]"))
            {
                MessageBox.Show("El apellido no puede contener números ni el símbolo @.");
                return;
            }
            int edadMaxima = 65;
            int edadMinima = 22;
            DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);
            DateOnly fechaNacimientoMedico = fechaNacimiento;

            if (fechaNacimientoMedico > hoy)
            {
                MessageBox.Show("Error: La fecha de nacimiento no puede ser en el futuro.");
                return;
            }
            int edad = hoy.Year - fechaNacimientoMedico.Year;

            if (fechaNacimientoMedico.Month > hoy.Month ||
               (fechaNacimientoMedico.Month == hoy.Month && fechaNacimientoMedico.Day > hoy.Day))
            {
                edad--;
            }
            if (edad < edadMinima || edad > edadMaxima)
            {
                MessageBox.Show($"Error: La edad del médico debe estar entre {edadMinima} y {edadMaxima} años.");
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Por favor, ingrese un correo electrónico válido.");
                return;
            }
            if (!Regex.IsMatch(telefono, @"^\d{10}$"))
            {
                MessageBox.Show("Por favor, ingrese un número de teléfono válido (10 dígitos).");
                return;
            }
            var nuevoMedico = new Medicos
            {
                Nombre = nombre,
                Apellido = apellido,
                DNI = dni,
                FechaNacimiento = fechaNacimiento,
                Especialidad = especialidad,
                Matricula = matricula,
                Email = email,
                Telefono = telefono
            };  
            Medicos.GestorMedicos.AgregarMedico(nuevoMedico);
            listaMedicos.Add(nuevoMedico);
            MessageBox.Show("Médico agregado con éxito.");
            BorrarDatos();
        }

        private void BorrarDatos()
        {
            nombreMedico.Clear();
            apellidoMedico.Clear();
            dniMedico.Clear();
            dateTimePickerFechaNacimiento.Value = DateTime.Today;
            cmbEspecialidades.SelectedIndex = -1;
            matriculaMedico.Clear();
            emailMedico.Clear();
            telefonoMedico.Clear();
        }
         
    }
}
