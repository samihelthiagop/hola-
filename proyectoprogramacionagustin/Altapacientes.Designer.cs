namespace GestionCentroMedico
{
    partial class Altapacientes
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
            label1 = new Label();
            nombrePaciente = new TextBox();
            nombreApellido = new TextBox();
            label2 = new Label();
            dniPaciente = new TextBox();
            label4 = new Label();
            label6 = new Label();
            buttonMasculino = new RadioButton();
            buttonFemenino = new RadioButton();
            emailPaciente = new TextBox();
            label3 = new Label();
            domicilioPaciente = new TextBox();
            label5 = new Label();
            label7 = new Label();
            dateTimePickerFechaNacimiento = new DateTimePicker();
            button1 = new Button();
            Panel panelHeader = new Panel();
            Label labelTitulo = new Label();
            Panel panelDatosPersonales = new Panel();
            Label labelDatosPersonales = new Label();
            Panel panelDomicilio = new Panel();
            Label labelDomicilio = new Label();
            panelHeader.SuspendLayout();
            panelDatosPersonales.SuspendLayout();
            panelDomicilio.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(41, 128, 185);
            label1.Location = new Point(20, 73);
            label1.Name = "label1";
            label1.Size = new Size(70, 19);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // nombrePaciente
            // 
            nombrePaciente.BorderStyle = BorderStyle.None;
            nombrePaciente.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            nombrePaciente.Location = new Point(20, 98);
            nombrePaciente.Name = "nombrePaciente";
            nombrePaciente.Padding = new Padding(8, 5, 8, 5);
            nombrePaciente.Size = new Size(280, 30);
            nombrePaciente.TabIndex = 1;
            nombrePaciente.BackColor = Color.FromArgb(250, 250, 250);
            // 
            // nombreApellido
            // 
            nombreApellido.BorderStyle = BorderStyle.FixedSingle;
            nombreApellido.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            nombreApellido.Location = new Point(340, 95);
            nombreApellido.Name = "nombreApellido";
            nombreApellido.Size = new Size(280, 25);
            nombreApellido.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(52, 73, 94);
            label2.Location = new Point(340, 73);
            label2.Name = "label2";
            label2.Size = new Size(58, 17);
            label2.TabIndex = 2;
            label2.Text = "Apellido";
            label2.Click += label2_Click;
            // 
            // dniPaciente
            // 
            dniPaciente.BorderStyle = BorderStyle.FixedSingle;
            dniPaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            dniPaciente.Location = new Point(20, 155);
            dniPaciente.Name = "dniPaciente";
            dniPaciente.Size = new Size(280, 25);
            dniPaciente.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label4.ForeColor = Color.FromArgb(52, 73, 94);
            label4.Location = new Point(20, 133);
            label4.Name = "label4";
            label4.Size = new Size(30, 17);
            label4.TabIndex = 4;
            label4.Text = "DNI";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label6.ForeColor = Color.FromArgb(52, 73, 94);
            label6.Location = new Point(340, 133);
            label6.Name = "label6";
            label6.Size = new Size(52, 17);
            label6.TabIndex = 10;
            label6.Text = "Género";
            // 
            // buttonMasculino
            // 
            buttonMasculino.AutoSize = true;
            buttonMasculino.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            buttonMasculino.Location = new Point(340, 157);
            buttonMasculino.Name = "buttonMasculino";
            buttonMasculino.Size = new Size(87, 21);
            buttonMasculino.TabIndex = 11;
            buttonMasculino.TabStop = true;
            buttonMasculino.Text = "Masculino";
            buttonMasculino.UseVisualStyleBackColor = true;
            // 
            // buttonFemenino
            // 
            buttonFemenino.AutoSize = true;
            buttonFemenino.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            buttonFemenino.Location = new Point(460, 157);
            buttonFemenino.Name = "buttonFemenino";
            buttonFemenino.Size = new Size(85, 21);
            buttonFemenino.TabIndex = 12;
            buttonFemenino.TabStop = true;
            buttonFemenino.Text = "Femenino";
            buttonFemenino.UseVisualStyleBackColor = true;
            // 
            // emailPaciente
            // 
            emailPaciente.BorderStyle = BorderStyle.FixedSingle;
            emailPaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            emailPaciente.Location = new Point(340, 215);
            emailPaciente.Name = "emailPaciente";
            emailPaciente.Size = new Size(280, 25);
            emailPaciente.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(52, 73, 94);
            label3.Location = new Point(340, 193);
            label3.Name = "label3";
            label3.Size = new Size(115, 17);
            label3.TabIndex = 15;
            label3.Text = "Correo Electrónico";
            // 
            // domicilioPaciente
            // 
            domicilioPaciente.BorderStyle = BorderStyle.FixedSingle;
            domicilioPaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            domicilioPaciente.Location = new Point(20, 95);
            domicilioPaciente.Name = "domicilioPaciente";
            domicilioPaciente.Size = new Size(280, 25);
            domicilioPaciente.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label5.ForeColor = Color.FromArgb(52, 73, 94);
            label5.Location = new Point(20, 73);
            label5.Name = "label5";
            label5.Size = new Size(63, 17);
            label5.TabIndex = 13;
            label5.Text = "Domicilio";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label7.ForeColor = Color.FromArgb(52, 73, 94);
            label7.Location = new Point(20, 193);
            label7.Name = "label7";
            label7.Size = new Size(136, 17);
            label7.TabIndex = 17;
            label7.Text = "Fecha de Nacimiento";
            // 
            // dateTimePickerFechaNacimiento
            // 
            dateTimePickerFechaNacimiento.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePickerFechaNacimiento.Location = new Point(20, 215);
            dateTimePickerFechaNacimiento.Name = "dateTimePickerFechaNacimiento";
            dateTimePickerFechaNacimiento.Size = new Size(280, 25);
            dateTimePickerFechaNacimiento.TabIndex = 18;
            // 
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(26, 188, 156);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(350, 690);
            button1.Name = "button1";
            button1.Size = new Size(200, 60);
            button1.TabIndex = 26;
            button1.Text = "✓ GUARDAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            button1.Paint += ButtonRounded_Paint;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(labelTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(40, 25, 40, 25);
            panelHeader.Size = new Size(900, 100);
            panelHeader.TabIndex = 27;
            panelHeader.Paint += PanelHeader_Paint;
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitulo.ForeColor = Color.FromArgb(26, 188, 156);
            labelTitulo.Location = new Point(40, 30);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(410, 45);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "✓ Registro de Paciente";
            // 
            // panelDatosPersonales
            // 
            panelDatosPersonales.BackColor = Color.White;
            panelDatosPersonales.BorderStyle = BorderStyle.None;
            panelDatosPersonales.Controls.Add(labelDatosPersonales);
            panelDatosPersonales.Controls.Add(label1);
            panelDatosPersonales.Controls.Add(nombrePaciente);
            panelDatosPersonales.Controls.Add(label2);
            panelDatosPersonales.Controls.Add(nombreApellido);
            panelDatosPersonales.Controls.Add(label4);
            panelDatosPersonales.Controls.Add(dniPaciente);
            panelDatosPersonales.Controls.Add(label6);
            panelDatosPersonales.Controls.Add(buttonMasculino);
            panelDatosPersonales.Controls.Add(buttonFemenino);
            panelDatosPersonales.Controls.Add(label7);
            panelDatosPersonales.Controls.Add(dateTimePickerFechaNacimiento);
            panelDatosPersonales.Controls.Add(label3);
            panelDatosPersonales.Controls.Add(emailPaciente);
            panelDatosPersonales.Location = new Point(50, 120);
            panelDatosPersonales.Name = "panelDatosPersonales";
            panelDatosPersonales.Padding = new Padding(20);
            panelDatosPersonales.Size = new Size(800, 270);
            panelDatosPersonales.TabIndex = 28;
            panelDatosPersonales.Paint += PanelCard_Paint;
            // 
            // labelDatosPersonales
            // 
            labelDatosPersonales.AutoSize = true;
            labelDatosPersonales.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            labelDatosPersonales.ForeColor = Color.FromArgb(44, 62, 80);
            labelDatosPersonales.Location = new Point(15, 15);
            labelDatosPersonales.Name = "labelDatosPersonales";
            labelDatosPersonales.Size = new Size(153, 20);
            labelDatosPersonales.TabIndex = 17;
            labelDatosPersonales.Text = "Datos Personales";
            // 
            // panelDomicilio
            // 
            panelDomicilio.BackColor = Color.White;
            panelDomicilio.BorderStyle = BorderStyle.None;
            panelDomicilio.Controls.Add(labelDomicilio);
            panelDomicilio.Controls.Add(label5);
            panelDomicilio.Controls.Add(domicilioPaciente);
            panelDomicilio.Location = new Point(50, 410);
            panelDomicilio.Name = "panelDomicilio";
            panelDomicilio.Padding = new Padding(20);
            panelDomicilio.Size = new Size(800, 260);
            panelDomicilio.TabIndex = 29;
            panelDomicilio.Paint += PanelCard_Paint;
            // 
            // labelDomicilio
            // 
            labelDomicilio.AutoSize = true;
            labelDomicilio.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            labelDomicilio.ForeColor = Color.FromArgb(44, 62, 80);
            labelDomicilio.Location = new Point(15, 15);
            labelDomicilio.Name = "labelDomicilio";
            labelDomicilio.Size = new Size(180, 20);
            labelDomicilio.TabIndex = 26;
            labelDomicilio.Text = "Domicilio y Ubicación";
            // 
            // Altapacientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(900, 780);
            Controls.Add(button1);
            Controls.Add(panelDomicilio);
            Controls.Add(panelDatosPersonales);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Altapacientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nuevo Paciente - Centro Médico Plus";
            Load += Altapacientes_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelDatosPersonales.ResumeLayout(false);
            panelDatosPersonales.PerformLayout();
            panelDomicilio.ResumeLayout(false);
            panelDomicilio.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox nombrePaciente;
        private TextBox nombreApellido;
        private Label label2;
        private TextBox dniPaciente;
        private Label label4;
        private Label label6;
        private RadioButton buttonMasculino;
        private RadioButton buttonFemenino;
        private TextBox emailPaciente;
        private Label label3;
        private TextBox domicilioPaciente;
        private Label label5;
        private Label label7;
        private DateTimePicker dateTimePickerFechaNacimiento;
        private Button button1;
    }
}