namespace GestionCentroMedico
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            panelMain = new Panel();
            panelPacientes = new Panel();
            panelPacientesInner = new Panel();
            btnRegistrarPaciente = new Button();
            btnVerPacientes = new Button();
            lblPacientes = new Label();
            pictureBoxPacientes = new PictureBox();
            panelMedicos = new Panel();
            panelMedicosInner = new Panel();
            btnRegistrarMedico = new Button();
            btnVerMedicos = new Button();
            lblMedicos = new Label();
            pictureBoxMedicos = new PictureBox();
            panelFichas = new Panel();
            panelFichasInner = new Panel();
            btnCrearFicha = new Button();
            btnVerFichas = new Button();
            lblFichas = new Label();
            pictureBoxFichas = new PictureBox();
            panelFooter = new Panel();
            lblVersion = new Label();
            lblProyecto = new Label();
            panelHeader.SuspendLayout();
            panelMain.SuspendLayout();
            panelPacientes.SuspendLayout();
            panelPacientesInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPacientes).BeginInit();
            panelMedicos.SuspendLayout();
            panelMedicosInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMedicos).BeginInit();
            panelFichas.SuspendLayout();
            panelFichasInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFichas).BeginInit();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Controls.Add(lblSubtitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(3, 4, 3, 4);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(57, 40, 57, 27);
            panelHeader.Size = new Size(1600, 187);
            panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 42F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(26, 188, 156);
            lblTitulo.Location = new Point(51, 47);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(681, 93);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Centro Médico Plus";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(127, 140, 141);
            lblSubtitulo.Location = new Point(59, 140);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(481, 30);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Sistema Integral de Gestión Médica • Dashboard";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(236, 240, 241);
            panelMain.Controls.Add(panelPacientes);
            panelMain.Controls.Add(panelMedicos);
            panelMain.Controls.Add(panelFichas);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 187);
            panelMain.Margin = new Padding(3, 4, 3, 4);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(69, 67, 69, 40);
            panelMain.Size = new Size(1600, 788);
            panelMain.TabIndex = 1;
            // 
            // panelPacientes
            // 
            panelPacientes.BackColor = Color.White;
            panelPacientes.Controls.Add(panelPacientesInner);
            panelPacientes.Location = new Point(91, 93);
            panelPacientes.Margin = new Padding(3, 4, 3, 4);
            panelPacientes.Name = "panelPacientes";
            panelPacientes.Size = new Size(434, 600);
            panelPacientes.TabIndex = 0;
            panelPacientes.Paint += PanelCard_Paint;
            // 
            // panelPacientesInner
            // 
            panelPacientesInner.Controls.Add(btnRegistrarPaciente);
            panelPacientesInner.Controls.Add(btnVerPacientes);
            panelPacientesInner.Controls.Add(lblPacientes);
            panelPacientesInner.Controls.Add(pictureBoxPacientes);
            panelPacientesInner.Dock = DockStyle.Fill;
            panelPacientesInner.Location = new Point(0, 0);
            panelPacientesInner.Margin = new Padding(3, 4, 3, 4);
            panelPacientesInner.Name = "panelPacientesInner";
            panelPacientesInner.Padding = new Padding(29, 33, 29, 33);
            panelPacientesInner.Size = new Size(434, 600);
            panelPacientesInner.TabIndex = 0;
            // 
            // btnRegistrarPaciente
            // 
            btnRegistrarPaciente.BackColor = Color.FromArgb(46, 204, 113);
            btnRegistrarPaciente.Cursor = Cursors.Hand;
            btnRegistrarPaciente.FlatAppearance.BorderSize = 0;
            btnRegistrarPaciente.FlatStyle = FlatStyle.Flat;
            btnRegistrarPaciente.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarPaciente.ForeColor = Color.White;
            btnRegistrarPaciente.Location = new Point(57, 353);
            btnRegistrarPaciente.Margin = new Padding(3, 4, 3, 4);
            btnRegistrarPaciente.Name = "btnRegistrarPaciente";
            btnRegistrarPaciente.Size = new Size(320, 80);
            btnRegistrarPaciente.TabIndex = 1;
            btnRegistrarPaciente.Text = "➕ NUEVO REGISTRO";
            btnRegistrarPaciente.UseVisualStyleBackColor = false;
            btnRegistrarPaciente.Click += btnRegistrarPaciente_Click;
            btnRegistrarPaciente.Paint += Button_Paint;
            // 
            // btnVerPacientes
            // 
            btnVerPacientes.BackColor = Color.FromArgb(52, 152, 219);
            btnVerPacientes.Cursor = Cursors.Hand;
            btnVerPacientes.FlatAppearance.BorderSize = 0;
            btnVerPacientes.FlatStyle = FlatStyle.Flat;
            btnVerPacientes.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerPacientes.ForeColor = Color.White;
            btnVerPacientes.Location = new Point(57, 453);
            btnVerPacientes.Margin = new Padding(3, 4, 3, 4);
            btnVerPacientes.Name = "btnVerPacientes";
            btnVerPacientes.Size = new Size(320, 73);
            btnVerPacientes.TabIndex = 2;
            btnVerPacientes.Text = "📋 VER LISTA";
            btnVerPacientes.UseVisualStyleBackColor = false;
            btnVerPacientes.Click += btnVerPacientes_Click;
            btnVerPacientes.Paint += Button_Paint;
            // 
            // lblPacientes
            // 
            lblPacientes.AutoSize = true;
            lblPacientes.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPacientes.ForeColor = Color.FromArgb(52, 73, 94);
            lblPacientes.Location = new Point(97, 240);
            lblPacientes.Name = "lblPacientes";
            lblPacientes.Size = new Size(215, 50);
            lblPacientes.TabIndex = 0;
            lblPacientes.Text = "PACIENTES";
            // 
            // pictureBoxPacientes
            // 
            pictureBoxPacientes.Location = new Point(154, 53);
            pictureBoxPacientes.Margin = new Padding(3, 4, 3, 4);
            pictureBoxPacientes.Name = "pictureBoxPacientes";
            pictureBoxPacientes.Size = new Size(126, 147);
            pictureBoxPacientes.TabIndex = 0;
            pictureBoxPacientes.TabStop = false;
            pictureBoxPacientes.Paint += PictureBoxIcon_Paint;
            // 
            // panelMedicos
            // 
            panelMedicos.BackColor = Color.White;
            panelMedicos.Controls.Add(panelMedicosInner);
            panelMedicos.Location = new Point(583, 93);
            panelMedicos.Margin = new Padding(3, 4, 3, 4);
            panelMedicos.Name = "panelMedicos";
            panelMedicos.Size = new Size(434, 600);
            panelMedicos.TabIndex = 1;
            panelMedicos.Paint += PanelCard_Paint;
            // 
            // panelMedicosInner
            // 
            panelMedicosInner.Controls.Add(btnRegistrarMedico);
            panelMedicosInner.Controls.Add(btnVerMedicos);
            panelMedicosInner.Controls.Add(lblMedicos);
            panelMedicosInner.Controls.Add(pictureBoxMedicos);
            panelMedicosInner.Dock = DockStyle.Fill;
            panelMedicosInner.Location = new Point(0, 0);
            panelMedicosInner.Margin = new Padding(3, 4, 3, 4);
            panelMedicosInner.Name = "panelMedicosInner";
            panelMedicosInner.Padding = new Padding(29, 33, 29, 33);
            panelMedicosInner.Size = new Size(434, 600);
            panelMedicosInner.TabIndex = 0;
            // 
            // btnRegistrarMedico
            // 
            btnRegistrarMedico.BackColor = Color.FromArgb(231, 76, 60);
            btnRegistrarMedico.Cursor = Cursors.Hand;
            btnRegistrarMedico.FlatAppearance.BorderSize = 0;
            btnRegistrarMedico.FlatStyle = FlatStyle.Flat;
            btnRegistrarMedico.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarMedico.ForeColor = Color.White;
            btnRegistrarMedico.Location = new Point(57, 353);
            btnRegistrarMedico.Margin = new Padding(3, 4, 3, 4);
            btnRegistrarMedico.Name = "btnRegistrarMedico";
            btnRegistrarMedico.Size = new Size(320, 80);
            btnRegistrarMedico.TabIndex = 1;
            btnRegistrarMedico.Text = "➕ NUEVO REGISTRO";
            btnRegistrarMedico.UseVisualStyleBackColor = false;
            btnRegistrarMedico.Click += btnRegistrarMedico_Click;
            btnRegistrarMedico.Paint += Button_Paint;
            // 
            // btnVerMedicos
            // 
            btnVerMedicos.BackColor = Color.FromArgb(52, 152, 219);
            btnVerMedicos.Cursor = Cursors.Hand;
            btnVerMedicos.FlatAppearance.BorderSize = 0;
            btnVerMedicos.FlatStyle = FlatStyle.Flat;
            btnVerMedicos.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerMedicos.ForeColor = Color.White;
            btnVerMedicos.Location = new Point(57, 453);
            btnVerMedicos.Margin = new Padding(3, 4, 3, 4);
            btnVerMedicos.Name = "btnVerMedicos";
            btnVerMedicos.Size = new Size(320, 73);
            btnVerMedicos.TabIndex = 2;
            btnVerMedicos.Text = "📋 VER LISTA";
            btnVerMedicos.UseVisualStyleBackColor = false;
            btnVerMedicos.Click += btnVerMedicos_Click;
            btnVerMedicos.Paint += Button_Paint;
            // 
            // lblMedicos
            // 
            lblMedicos.AutoSize = true;
            lblMedicos.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMedicos.ForeColor = Color.FromArgb(52, 73, 94);
            lblMedicos.Location = new Point(120, 240);
            lblMedicos.Name = "lblMedicos";
            lblMedicos.Size = new Size(188, 50);
            lblMedicos.TabIndex = 0;
            lblMedicos.Text = "MÉDICOS";
            // 
            // pictureBoxMedicos
            // 
            pictureBoxMedicos.Location = new Point(154, 53);
            pictureBoxMedicos.Margin = new Padding(3, 4, 3, 4);
            pictureBoxMedicos.Name = "pictureBoxMedicos";
            pictureBoxMedicos.Size = new Size(126, 147);
            pictureBoxMedicos.TabIndex = 0;
            pictureBoxMedicos.TabStop = false;
            pictureBoxMedicos.Paint += PictureBoxIcon_Paint;
            // 
            // panelFichas
            // 
            panelFichas.BackColor = Color.White;
            panelFichas.Controls.Add(panelFichasInner);
            panelFichas.Location = new Point(1074, 93);
            panelFichas.Margin = new Padding(3, 4, 3, 4);
            panelFichas.Name = "panelFichas";
            panelFichas.Size = new Size(434, 600);
            panelFichas.TabIndex = 2;
            panelFichas.Paint += PanelCard_Paint;
            // 
            // panelFichasInner
            // 
            panelFichasInner.Controls.Add(btnCrearFicha);
            panelFichasInner.Controls.Add(btnVerFichas);
            panelFichasInner.Controls.Add(lblFichas);
            panelFichasInner.Controls.Add(pictureBoxFichas);
            panelFichasInner.Dock = DockStyle.Fill;
            panelFichasInner.Location = new Point(0, 0);
            panelFichasInner.Margin = new Padding(3, 4, 3, 4);
            panelFichasInner.Name = "panelFichasInner";
            panelFichasInner.Padding = new Padding(29, 33, 29, 33);
            panelFichasInner.Size = new Size(434, 600);
            panelFichasInner.TabIndex = 0;
            // 
            // btnCrearFicha
            // 
            btnCrearFicha.BackColor = Color.FromArgb(155, 89, 182);
            btnCrearFicha.Cursor = Cursors.Hand;
            btnCrearFicha.FlatAppearance.BorderSize = 0;
            btnCrearFicha.FlatStyle = FlatStyle.Flat;
            btnCrearFicha.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCrearFicha.ForeColor = Color.White;
            btnCrearFicha.Location = new Point(57, 353);
            btnCrearFicha.Margin = new Padding(3, 4, 3, 4);
            btnCrearFicha.Name = "btnCrearFicha";
            btnCrearFicha.Size = new Size(320, 80);
            btnCrearFicha.TabIndex = 1;
            btnCrearFicha.Text = "➕ NUEVA FICHA";
            btnCrearFicha.UseVisualStyleBackColor = false;
            btnCrearFicha.Click += btnCrearFicha_Click;
            btnCrearFicha.Paint += Button_Paint;
            // 
            // btnVerFichas
            // 
            btnVerFichas.BackColor = Color.FromArgb(52, 152, 219);
            btnVerFichas.Cursor = Cursors.Hand;
            btnVerFichas.FlatAppearance.BorderSize = 0;
            btnVerFichas.FlatStyle = FlatStyle.Flat;
            btnVerFichas.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerFichas.ForeColor = Color.White;
            btnVerFichas.Location = new Point(57, 453);
            btnVerFichas.Margin = new Padding(3, 4, 3, 4);
            btnVerFichas.Name = "btnVerFichas";
            btnVerFichas.Size = new Size(320, 73);
            btnVerFichas.TabIndex = 2;
            btnVerFichas.Text = "📋 VER LISTA";
            btnVerFichas.UseVisualStyleBackColor = false;
            btnVerFichas.Click += btnVerFichas_Click;
            btnVerFichas.Paint += Button_Paint;
            // 
            // lblFichas
            // 
            lblFichas.AutoSize = true;
            lblFichas.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFichas.ForeColor = Color.FromArgb(52, 73, 94);
            lblFichas.Location = new Point(63, 240);
            lblFichas.Name = "lblFichas";
            lblFichas.Size = new Size(325, 50);
            lblFichas.TabIndex = 0;
            lblFichas.Text = "FICHAS MÉDICAS";
            // 
            // pictureBoxFichas
            // 
            pictureBoxFichas.Location = new Point(154, 53);
            pictureBoxFichas.Margin = new Padding(3, 4, 3, 4);
            pictureBoxFichas.Name = "pictureBoxFichas";
            pictureBoxFichas.Size = new Size(126, 147);
            pictureBoxFichas.TabIndex = 0;
            pictureBoxFichas.TabStop = false;
            pictureBoxFichas.Paint += PictureBoxIcon_Paint;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.White;
            panelFooter.Controls.Add(lblVersion);
            panelFooter.Controls.Add(lblProyecto);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 975);
            panelFooter.Margin = new Padding(3, 4, 3, 4);
            panelFooter.Name = "panelFooter";
            panelFooter.Padding = new Padding(57, 20, 57, 20);
            panelFooter.Size = new Size(1600, 80);
            panelFooter.TabIndex = 2;
            // 
            // lblVersion
            // 
            lblVersion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVersion.AutoSize = true;
            lblVersion.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVersion.ForeColor = Color.FromArgb(149, 165, 166);
            lblVersion.Location = new Point(1440, 27);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(106, 23);
            lblVersion.TabIndex = 1;
            lblVersion.Text = "Versión 2.0.0";
            // 
            // lblProyecto
            // 
            lblProyecto.AutoSize = true;
            lblProyecto.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProyecto.ForeColor = Color.FromArgb(149, 165, 166);
            lblProyecto.Location = new Point(57, 27);
            lblProyecto.Name = "lblProyecto";
            lblProyecto.Size = new Size(524, 23);
            lblProyecto.TabIndex = 0;
            lblProyecto.Text = "Sistema de Gestión Médica © 2025 - Todos los derechos reservados";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1600, 1055);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Controls.Add(panelFooter);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1597, 1018);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Centro Médico Plus - Sistema de Gestión";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelMain.ResumeLayout(false);
            panelPacientes.ResumeLayout(false);
            panelPacientesInner.ResumeLayout(false);
            panelPacientesInner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPacientes).EndInit();
            panelMedicos.ResumeLayout(false);
            panelMedicosInner.ResumeLayout(false);
            panelMedicosInner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMedicos).EndInit();
            panelFichas.ResumeLayout(false);
            panelFichasInner.ResumeLayout(false);
            panelFichasInner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFichas).EndInit();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel panelMain;
        private Panel panelPacientes;
        private Panel panelPacientesInner;
        private PictureBox pictureBoxPacientes;
        private Button btnVerPacientes;
        private Button btnRegistrarPaciente;
        private Label lblPacientes;
        private Panel panelMedicos;
        private Panel panelMedicosInner;
        private PictureBox pictureBoxMedicos;
        private Button btnVerMedicos;
        private Button btnRegistrarMedico;
        private Label lblMedicos;
        private Panel panelFichas;
        private Panel panelFichasInner;
        private PictureBox pictureBoxFichas;
        private Button btnVerFichas;
        private Button btnCrearFicha;
        private Label lblFichas;
        private Panel panelFooter;
        private Label lblVersion;
        private Label lblProyecto;
    }
}
