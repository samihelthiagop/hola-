namespace GestionCentroMedico
{
    partial class Verpacientes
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
            Panel panelHeader;
            Label labelTitulo;
            Panel panelEdicion;
            Label labelEdicion;
            dgvPacientes = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            dateTimePickerFechaNacimiento = new DateTimePicker();
            label7 = new Label();
            emailPaciente = new TextBox();
            label3 = new Label();
            domicilioPaciente = new TextBox();
            label5 = new Label();
            buttonFemenino = new RadioButton();
            buttonMasculino = new RadioButton();
            label6 = new Label();
            dniPaciente = new TextBox();
            label4 = new Label();
            nombreApellido = new TextBox();
            label2 = new Label();
            nombrePaciente = new TextBox();
            label1 = new Label();
            button3 = new Button();
            panelHeader = new Panel();
            labelTitulo = new Label();
            panelEdicion = new Panel();
            labelEdicion = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            panelHeader.SuspendLayout();
            panelEdicion.SuspendLayout();
            SuspendLayout();
            // 
            // dgvPacientes
            // 
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AllowUserToDeleteRows = false;
            dgvPacientes.BackgroundColor = Color.White;
            dgvPacientes.BorderStyle = BorderStyle.None;
            dgvPacientes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 188, 156);
            dgvPacientes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            dgvPacientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPacientes.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(26, 188, 156);
            dgvPacientes.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113);
            dgvPacientes.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvPacientes.EnableHeadersVisualStyles = false;
            dgvPacientes.GridColor = Color.FromArgb(230, 230, 230);
            dgvPacientes.Location = new Point(40, 110);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.ReadOnly = true;
            dgvPacientes.RowHeadersVisible = false;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.Size = new Size(1020, 280);
            dgvPacientes.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(52, 152, 219);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(40, 405);
            button1.Name = "button1";
            button1.Size = new Size(120, 40);
            button1.TabIndex = 1;
            button1.Text = "✏️ EDITAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(231, 76, 60);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.White;
            button2.Location = new Point(940, 405);
            button2.Name = "button2";
            button2.Size = new Size(120, 40);
            button2.TabIndex = 2;
            button2.Text = "🗑️ ELIMINAR";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // dateTimePickerFechaNacimiento
            // 
            dateTimePickerFechaNacimiento.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePickerFechaNacimiento.Location = new Point(40, 235);
            dateTimePickerFechaNacimiento.Name = "dateTimePickerFechaNacimiento";
            dateTimePickerFechaNacimiento.Size = new Size(280, 25);
            dateTimePickerFechaNacimiento.TabIndex = 41;
            dateTimePickerFechaNacimiento.Visible = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label7.ForeColor = Color.FromArgb(52, 73, 94);
            label7.Location = new Point(40, 213);
            label7.Name = "label7";
            label7.Size = new Size(136, 17);
            label7.TabIndex = 40;
            label7.Text = "Fecha de Nacimiento";
            label7.Visible = false;
            // 
            // emailPaciente
            // 
            emailPaciente.BorderStyle = BorderStyle.FixedSingle;
            emailPaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            emailPaciente.Location = new Point(40, 175);
            emailPaciente.Name = "emailPaciente";
            emailPaciente.Size = new Size(280, 25);
            emailPaciente.TabIndex = 39;
            emailPaciente.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(52, 73, 94);
            label3.Location = new Point(40, 153);
            label3.Name = "label3";
            label3.Size = new Size(115, 17);
            label3.TabIndex = 38;
            label3.Text = "Correo Electrónico";
            label3.Visible = false;
            // 
            // domicilioPaciente
            // 
            domicilioPaciente.BorderStyle = BorderStyle.FixedSingle;
            domicilioPaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            domicilioPaciente.Location = new Point(40, 115);
            domicilioPaciente.Name = "domicilioPaciente";
            domicilioPaciente.Size = new Size(280, 25);
            domicilioPaciente.TabIndex = 37;
            domicilioPaciente.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label5.ForeColor = Color.FromArgb(52, 73, 94);
            label5.Location = new Point(40, 93);
            label5.Name = "label5";
            label5.Size = new Size(63, 17);
            label5.TabIndex = 36;
            label5.Text = "Domicilio";
            label5.Visible = false;
            // 
            // buttonFemenino
            // 
            buttonFemenino.AutoSize = true;
            buttonFemenino.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            buttonFemenino.Location = new Point(530, 57);
            buttonFemenino.Name = "buttonFemenino";
            buttonFemenino.Size = new Size(85, 21);
            buttonFemenino.TabIndex = 35;
            buttonFemenino.TabStop = true;
            buttonFemenino.Text = "Femenino";
            buttonFemenino.UseVisualStyleBackColor = true;
            buttonFemenino.Visible = false;
            // 
            // buttonMasculino
            // 
            buttonMasculino.AutoSize = true;
            buttonMasculino.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            buttonMasculino.Location = new Point(410, 57);
            buttonMasculino.Name = "buttonMasculino";
            buttonMasculino.Size = new Size(87, 21);
            buttonMasculino.TabIndex = 34;
            buttonMasculino.TabStop = true;
            buttonMasculino.Text = "Masculino";
            buttonMasculino.UseVisualStyleBackColor = true;
            buttonMasculino.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label6.ForeColor = Color.FromArgb(52, 73, 94);
            label6.Location = new Point(370, 33);
            label6.Name = "label6";
            label6.Size = new Size(52, 17);
            label6.TabIndex = 33;
            label6.Text = "Género";
            label6.Visible = false;
            // 
            // dniPaciente
            // 
            dniPaciente.BorderStyle = BorderStyle.FixedSingle;
            dniPaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            dniPaciente.Location = new Point(680, 55);
            dniPaciente.Name = "dniPaciente";
            dniPaciente.Size = new Size(150, 25);
            dniPaciente.TabIndex = 32;
            dniPaciente.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label4.ForeColor = Color.FromArgb(52, 73, 94);
            label4.Location = new Point(680, 33);
            label4.Name = "label4";
            label4.Size = new Size(30, 17);
            label4.TabIndex = 31;
            label4.Text = "DNI";
            label4.Visible = false;
            // 
            // nombreApellido
            // 
            nombreApellido.BorderStyle = BorderStyle.FixedSingle;
            nombreApellido.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            nombreApellido.Location = new Point(200, 55);
            nombreApellido.Name = "nombreApellido";
            nombreApellido.Size = new Size(120, 25);
            nombreApellido.TabIndex = 30;
            nombreApellido.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(52, 73, 94);
            label2.Location = new Point(200, 33);
            label2.Name = "label2";
            label2.Size = new Size(58, 17);
            label2.TabIndex = 29;
            label2.Text = "Apellido";
            label2.Visible = false;
            // 
            // nombrePaciente
            // 
            nombrePaciente.BorderStyle = BorderStyle.FixedSingle;
            nombrePaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            nombrePaciente.Location = new Point(40, 55);
            nombrePaciente.Name = "nombrePaciente";
            nombrePaciente.Size = new Size(120, 25);
            nombrePaciente.TabIndex = 28;
            nombrePaciente.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(52, 73, 94);
            label1.Location = new Point(40, 33);
            label1.Name = "label1";
            label1.Size = new Size(58, 17);
            label1.TabIndex = 27;
            label1.Text = "Nombre";
            label1.Visible = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(39, 174, 96);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            button3.ForeColor = Color.White;
            button3.Location = new Point(700, 223);
            button3.Name = "button3";
            button3.Size = new Size(130, 40);
            button3.TabIndex = 48;
            button3.Text = "GUARDAR";
            button3.UseVisualStyleBackColor = false;
            button3.Visible = false;
            button3.Click += button3_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(labelTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(40, 25, 40, 25);
            panelHeader.Size = new Size(1100, 90);
            panelHeader.TabIndex = 49;
            panelHeader.Paint += PanelHeader_Paint;
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitulo.ForeColor = Color.FromArgb(26, 188, 156);
            labelTitulo.Location = new Point(40, 25);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(410, 45);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "☰ Gestionar Pacientes";
            // 
            // panelEdicion
            // 
            panelEdicion.BackColor = Color.White;
            panelEdicion.BorderStyle = BorderStyle.FixedSingle;
            panelEdicion.Controls.Add(labelEdicion);
            panelEdicion.Controls.Add(label1);
            panelEdicion.Controls.Add(nombrePaciente);
            panelEdicion.Controls.Add(label2);
            panelEdicion.Controls.Add(nombreApellido);
            panelEdicion.Controls.Add(label4);
            panelEdicion.Controls.Add(dniPaciente);
            panelEdicion.Controls.Add(label6);
            panelEdicion.Controls.Add(buttonMasculino);
            panelEdicion.Controls.Add(buttonFemenino);
            panelEdicion.Controls.Add(label5);
            panelEdicion.Controls.Add(domicilioPaciente);
            panelEdicion.Controls.Add(label3);
            panelEdicion.Controls.Add(emailPaciente);
            panelEdicion.Controls.Add(label7);
            panelEdicion.Controls.Add(dateTimePickerFechaNacimiento);
            panelEdicion.Controls.Add(button3);
            panelEdicion.Location = new Point(40, 460);
            panelEdicion.Name = "panelEdicion";
            panelEdicion.Padding = new Padding(20);
            panelEdicion.Size = new Size(1020, 270);
            panelEdicion.TabIndex = 50;
            // 
            // labelEdicion
            // 
            labelEdicion.AutoSize = true;
            labelEdicion.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            labelEdicion.ForeColor = Color.FromArgb(44, 62, 80);
            labelEdicion.Location = new Point(20, 15);
            labelEdicion.Name = "labelEdicion";
            labelEdicion.Size = new Size(152, 20);
            labelEdicion.TabIndex = 49;
            labelEdicion.Text = "Editar Información";
            labelEdicion.Visible = false;
            // 
            // Verpacientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(1100, 750);
            Controls.Add(panelEdicion);
            Controls.Add(panelHeader);
            Controls.Add(dgvPacientes);
            Controls.Add(button2);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Verpacientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestionar Pacientes - Centro Médico Plus";
            Load += Verpacientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelEdicion.ResumeLayout(false);
            panelEdicion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPacientes;
        private Button button1;
        private Button button2;
        private DateTimePicker dateTimePickerFechaNacimiento;
        private Label label7;
        private TextBox emailPaciente;
        private Label label3;
        private TextBox domicilioPaciente;
        private Label label5;
        private RadioButton buttonFemenino;
        private RadioButton buttonMasculino;
        private Label label6;
        private TextBox dniPaciente;
        private Label label4;
        private TextBox nombreApellido;
        private Label label2;
        private TextBox nombrePaciente;
        private Label label1;
        private Button button3;
    }
}
    
