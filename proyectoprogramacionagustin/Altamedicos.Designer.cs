namespace GestionCentroMedico
{
    partial class Altamedicos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            dateTimePickerFechaNacimiento = new DateTimePicker();
            label7 = new Label();
            matriculaMedico = new TextBox();
            label3 = new Label();
            label5 = new Label();
            dniMedico = new TextBox();
            label4 = new Label();
            apellidoMedico = new TextBox();
            label2 = new Label();
            nombreMedico = new TextBox();
            label1 = new Label();
            cmbEspecialidades = new ComboBox();
            emailMedico = new TextBox();
            label6 = new Label();
            telefonoMedico = new TextBox();
            label8 = new Label();
            panelHeader = new Panel();
            labelTitulo = new Label();
            panelDatosPersonales = new Panel();
            labelDatosPersonales = new Label();
            panelDatosProfesionales = new Panel();
            labelDatosProfesionales = new Label();
            panelHeader.SuspendLayout();
            panelDatosPersonales.SuspendLayout();
            panelDatosProfesionales.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(231, 76, 60);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(400, 840);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(229, 80);
            button1.TabIndex = 48;
            button1.Text = "✓ GUARDAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            button1.Paint += ButtonRounded_Paint;
            // 
            // dateTimePickerFechaNacimiento
            // 
            dateTimePickerFechaNacimiento.Font = new Font("Segoe UI", 9.5F);
            dateTimePickerFechaNacimiento.Location = new Point(389, 207);
            dateTimePickerFechaNacimiento.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerFechaNacimiento.Name = "dateTimePickerFechaNacimiento";
            dateTimePickerFechaNacimiento.Size = new Size(319, 29);
            dateTimePickerFechaNacimiento.TabIndex = 41;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.5F);
            label7.ForeColor = Color.FromArgb(52, 73, 94);
            label7.Location = new Point(389, 177);
            label7.Name = "label7";
            label7.Size = new Size(155, 21);
            label7.TabIndex = 40;
            label7.Text = "Fecha de Nacimiento";
            // 
            // matriculaMedico
            // 
            matriculaMedico.BorderStyle = BorderStyle.FixedSingle;
            matriculaMedico.Font = new Font("Segoe UI", 10F);
            matriculaMedico.Location = new Point(23, 180);
            matriculaMedico.Margin = new Padding(3, 4, 3, 4);
            matriculaMedico.Name = "matriculaMedico";
            matriculaMedico.Size = new Size(320, 30);
            matriculaMedico.TabIndex = 39;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(52, 73, 94);
            label3.Location = new Point(23, 151);
            label3.Name = "label3";
            label3.Size = new Size(75, 21);
            label3.TabIndex = 38;
            label3.Text = "Matrícula";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F);
            label5.ForeColor = Color.FromArgb(52, 73, 94);
            label5.Location = new Point(23, 71);
            label5.Name = "label5";
            label5.Size = new Size(95, 21);
            label5.TabIndex = 36;
            label5.Text = "Especialidad";
            // 
            // dniMedico
            // 
            dniMedico.BorderStyle = BorderStyle.FixedSingle;
            dniMedico.Font = new Font("Segoe UI", 10F);
            dniMedico.Location = new Point(23, 207);
            dniMedico.Margin = new Padding(3, 4, 3, 4);
            dniMedico.Name = "dniMedico";
            dniMedico.Size = new Size(320, 30);
            dniMedico.TabIndex = 32;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F);
            label4.ForeColor = Color.FromArgb(52, 73, 94);
            label4.Location = new Point(23, 177);
            label4.Name = "label4";
            label4.Size = new Size(37, 21);
            label4.TabIndex = 31;
            label4.Text = "DNI";
            // 
            // apellidoMedico
            // 
            apellidoMedico.BorderStyle = BorderStyle.FixedSingle;
            apellidoMedico.Font = new Font("Segoe UI", 10F);
            apellidoMedico.Location = new Point(389, 127);
            apellidoMedico.Margin = new Padding(3, 4, 3, 4);
            apellidoMedico.Name = "apellidoMedico";
            apellidoMedico.Size = new Size(320, 30);
            apellidoMedico.TabIndex = 30;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(52, 73, 94);
            label2.Location = new Point(389, 97);
            label2.Name = "label2";
            label2.Size = new Size(67, 21);
            label2.TabIndex = 29;
            label2.Text = "Apellido";
            // 
            // nombreMedico
            // 
            nombreMedico.BorderStyle = BorderStyle.FixedSingle;
            nombreMedico.Font = new Font("Segoe UI", 10F);
            nombreMedico.Location = new Point(23, 127);
            nombreMedico.Margin = new Padding(3, 4, 3, 4);
            nombreMedico.Name = "nombreMedico";
            nombreMedico.Size = new Size(320, 30);
            nombreMedico.TabIndex = 28;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(52, 73, 94);
            label1.Location = new Point(23, 97);
            label1.Name = "label1";
            label1.Size = new Size(68, 21);
            label1.TabIndex = 27;
            label1.Text = "Nombre";
            // 
            // cmbEspecialidades
            // 
            cmbEspecialidades.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidades.Font = new Font("Segoe UI", 10F);
            cmbEspecialidades.FormattingEnabled = true;
            cmbEspecialidades.Items.AddRange(new object[] { "Cardiología", "Pediatría", "Obstetricia", "Ginecología", "Traumatología", "Ortopedia", "Psiquiatría", "Psicología", "Oftalmología" });
            cmbEspecialidades.Location = new Point(23, 100);
            cmbEspecialidades.Margin = new Padding(3, 4, 3, 4);
            cmbEspecialidades.Name = "cmbEspecialidades";
            cmbEspecialidades.Size = new Size(319, 31);
            cmbEspecialidades.TabIndex = 49;
            // 
            // emailMedico
            // 
            emailMedico.BorderStyle = BorderStyle.FixedSingle;
            emailMedico.Font = new Font("Segoe UI", 10F);
            emailMedico.Location = new Point(389, 100);
            emailMedico.Margin = new Padding(3, 4, 3, 4);
            emailMedico.Name = "emailMedico";
            emailMedico.Size = new Size(320, 30);
            emailMedico.TabIndex = 51;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.5F);
            label6.ForeColor = Color.FromArgb(52, 73, 94);
            label6.Location = new Point(389, 71);
            label6.Name = "label6";
            label6.Size = new Size(138, 21);
            label6.TabIndex = 50;
            label6.Text = "Correo Electrónico";
            // 
            // telefonoMedico
            // 
            telefonoMedico.BorderStyle = BorderStyle.FixedSingle;
            telefonoMedico.Font = new Font("Segoe UI", 10F);
            telefonoMedico.Location = new Point(389, 180);
            telefonoMedico.Margin = new Padding(3, 4, 3, 4);
            telefonoMedico.Name = "telefonoMedico";
            telefonoMedico.Size = new Size(320, 30);
            telefonoMedico.TabIndex = 53;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.5F);
            label8.ForeColor = Color.FromArgb(52, 73, 94);
            label8.Location = new Point(389, 151);
            label8.Name = "label8";
            label8.Size = new Size(68, 21);
            label8.TabIndex = 52;
            label8.Text = "Teléfono";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(labelTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(3, 4, 3, 4);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(46, 33, 46, 33);
            panelHeader.Size = new Size(1035, 133);
            panelHeader.TabIndex = 54;
            panelHeader.Paint += PanelHeader_Paint;
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            labelTitulo.ForeColor = Color.FromArgb(231, 76, 60);
            labelTitulo.Location = new Point(46, 40);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(430, 54);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "✓ Registro de Médico";
            // 
            // panelDatosPersonales
            // 
            panelDatosPersonales.BackColor = Color.White;
            panelDatosPersonales.Controls.Add(labelDatosPersonales);
            panelDatosPersonales.Controls.Add(label1);
            panelDatosPersonales.Controls.Add(nombreMedico);
            panelDatosPersonales.Controls.Add(label2);
            panelDatosPersonales.Controls.Add(apellidoMedico);
            panelDatosPersonales.Controls.Add(label4);
            panelDatosPersonales.Controls.Add(dniMedico);
            panelDatosPersonales.Controls.Add(label7);
            panelDatosPersonales.Controls.Add(dateTimePickerFechaNacimiento);
            panelDatosPersonales.Location = new Point(57, 160);
            panelDatosPersonales.Margin = new Padding(3, 4, 3, 4);
            panelDatosPersonales.Name = "panelDatosPersonales";
            panelDatosPersonales.Padding = new Padding(23, 27, 23, 27);
            panelDatosPersonales.Size = new Size(914, 320);
            panelDatosPersonales.TabIndex = 55;
            panelDatosPersonales.Paint += PanelCard_Paint;
            // 
            // labelDatosPersonales
            // 
            labelDatosPersonales.AutoSize = true;
            labelDatosPersonales.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelDatosPersonales.ForeColor = Color.FromArgb(44, 62, 80);
            labelDatosPersonales.Location = new Point(17, 20);
            labelDatosPersonales.Name = "labelDatosPersonales";
            labelDatosPersonales.Size = new Size(162, 25);
            labelDatosPersonales.TabIndex = 41;
            labelDatosPersonales.Text = "Datos Personales";
            // 
            // panelDatosProfesionales
            // 
            panelDatosProfesionales.BackColor = Color.White;
            panelDatosProfesionales.Controls.Add(labelDatosProfesionales);
            panelDatosProfesionales.Controls.Add(label5);
            panelDatosProfesionales.Controls.Add(cmbEspecialidades);
            panelDatosProfesionales.Controls.Add(label3);
            panelDatosProfesionales.Controls.Add(matriculaMedico);
            panelDatosProfesionales.Controls.Add(label6);
            panelDatosProfesionales.Controls.Add(emailMedico);
            panelDatosProfesionales.Controls.Add(label8);
            panelDatosProfesionales.Controls.Add(telefonoMedico);
            panelDatosProfesionales.Location = new Point(57, 507);
            panelDatosProfesionales.Margin = new Padding(3, 4, 3, 4);
            panelDatosProfesionales.Name = "panelDatosProfesionales";
            panelDatosProfesionales.Padding = new Padding(23, 27, 23, 27);
            panelDatosProfesionales.Size = new Size(914, 307);
            panelDatosProfesionales.TabIndex = 56;
            panelDatosProfesionales.Paint += PanelCard_Paint;
            // 
            // labelDatosProfesionales
            // 
            labelDatosProfesionales.AutoSize = true;
            labelDatosProfesionales.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelDatosProfesionales.ForeColor = Color.FromArgb(44, 62, 80);
            labelDatosProfesionales.Location = new Point(17, 20);
            labelDatosProfesionales.Name = "labelDatosProfesionales";
            labelDatosProfesionales.Size = new Size(187, 25);
            labelDatosProfesionales.TabIndex = 54;
            labelDatosProfesionales.Text = "Datos Profesionales";
            // 
            // Altamedicos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(1035, 960);
            Controls.Add(button1);
            Controls.Add(panelDatosProfesionales);
            Controls.Add(panelDatosPersonales);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Altamedicos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nuevo Médico - Centro Médico Plus";
            Load += Altamedicos_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelDatosPersonales.ResumeLayout(false);
            panelDatosPersonales.PerformLayout();
            panelDatosProfesionales.ResumeLayout(false);
            panelDatosProfesionales.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private DateTimePicker dateTimePickerFechaNacimiento;
        private Label label7;
        private TextBox matriculaMedico;
        private Label label3;
        private Label label5;
        private TextBox dniMedico;
        private Label label4;
        private TextBox apellidoMedico;
        private Label label2;
        private TextBox nombreMedico;
        private Label label1;
        private ComboBox cmbEspecialidades;
        private TextBox emailMedico;
        private Label label6;
        private TextBox telefonoMedico;
        private Label label8;
        private Panel panelHeader;
        private Label labelTitulo;
        private Panel panelDatosPersonales;
        private Label labelDatosPersonales;
        private Panel panelDatosProfesionales;
        private Label labelDatosProfesionales;
    }
}