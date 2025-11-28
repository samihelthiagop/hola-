namespace GestionCentroMedico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarEstilos();
        }

        private void ConfigurarEstilos()
        {
            // Configurar efectos hover para los botones
            ConfigurarHoverBoton(btnRegistrarPaciente, Color.FromArgb(39, 174, 96));
            ConfigurarHoverBoton(btnVerPacientes, Color.FromArgb(41, 128, 185));
            ConfigurarHoverBoton(btnRegistrarMedico, Color.FromArgb(39, 174, 96));
            ConfigurarHoverBoton(btnVerMedicos, Color.FromArgb(41, 128, 185));
            ConfigurarHoverBoton(btnCrearFicha, Color.FromArgb(39, 174, 96));
            ConfigurarHoverBoton(btnVerFichas, Color.FromArgb(41, 128, 185));
        }

        private void ConfigurarHoverBoton(Button btn, Color colorHover)
        {
            Color colorOriginal = btn.BackColor;
            btn.MouseEnter += (s, e) => btn.BackColor = colorHover;
            btn.MouseLeave += (s, e) => btn.BackColor = colorOriginal;
        }

        private void PanelCard_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel != null)
            {
                // Crear sombra suave
                using (var path = RoundedRectangle(new Rectangle(0, 0, panel.Width, panel.Height), 20))
                {
                    panel.Region = new Region(path);
                }
            }
        }

        private void Button_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                // Crear bordes redondeados
                using (var path = RoundedRectangle(new Rectangle(0, 0, btn.Width, btn.Height), 12))
                {
                    btn.Region = new Region(path);
                }
            }
        }

        private void PictureBoxIcon_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            if (pb != null)
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Dibujar círculo de fondo
                using (var brush = new SolidBrush(Color.FromArgb(230, 247, 255)))
                {
                    e.Graphics.FillEllipse(brush, 0, 0, pb.Width - 1, pb.Height - 1);
                }

                // Dibujar icono (símbolo +)
                using (var pen = new Pen(Color.FromArgb(52, 152, 219), 8))
                {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                    int centerX = pb.Width / 2;
                    int centerY = pb.Height / 2;
                    int size = 30;

                    // Dibujar símbolo según el panel padre
                    if (pb.Parent.Parent == panelPacientes)
                    {
                        // Icono de persona
                        e.Graphics.FillEllipse(new SolidBrush(Color.FromArgb(52, 152, 219)),
                            centerX - 15, centerY - 25, 30, 30);
                        e.Graphics.FillEllipse(new SolidBrush(Color.FromArgb(52, 152, 219)),
                            centerX - 20, centerY + 10, 40, 25);
                    }
                    else if (pb.Parent.Parent == panelMedicos)
                    {
                        // Icono de cruz médica
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(231, 76, 60)),
                            centerX - 8, centerY - 25, 16, 50);
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(231, 76, 60)),
                            centerX - 25, centerY - 8, 50, 16);
                    }
                    else if (pb.Parent.Parent == panelFichas)
                    {
                        // Icono de documento
                        using (var docBrush = new SolidBrush(Color.FromArgb(155, 89, 182)))
                        {
                            e.Graphics.FillRectangle(docBrush, centerX - 20, centerY - 25, 40, 50);
                            e.Graphics.FillRectangle(Brushes.White, centerX - 15, centerY - 15, 30, 5);
                            e.Graphics.FillRectangle(Brushes.White, centerX - 15, centerY - 5, 30, 5);
                            e.Graphics.FillRectangle(Brushes.White, centerX - 15, centerY + 5, 20, 5);
                        }
                    }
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

            // Esquina superior izquierda
            path.AddArc(arc, 180, 90);

            // Esquina superior derecha
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // Esquina inferior derecha
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // Esquina inferior izquierda
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        private void btnRegistrarPaciente_Click(object sender, EventArgs e)
        {
            Altapacientes altaPacientesForm = new Altapacientes();
            altaPacientesForm.ShowDialog();
        }

        private void btnVerPacientes_Click(object sender, EventArgs e)
        {
            Verpacientes verPacientesForm = new Verpacientes();
            verPacientesForm.ShowDialog();
        }

        private void btnRegistrarMedico_Click(object sender, EventArgs e)
        {
            Altamedicos AltaMedicosForm = new Altamedicos();
            AltaMedicosForm.ShowDialog();
        }

        private void btnVerMedicos_Click(object sender, EventArgs e)
        {
            Vermedicos verMedicoForm = new Vermedicos();
            verMedicoForm.ShowDialog();
        }

        private void btnCrearFicha_Click(object sender, EventArgs e)
        {
            CrearFichaMedica crearFichaForm = new CrearFichaMedica();
            crearFichaForm.ShowDialog();
        }

        private void btnVerFichas_Click(object sender, EventArgs e)
        {
            VerFichasMedicas verFichasForm = new VerFichasMedicas();
            verFichasForm.ShowDialog();
        }
    }
}
