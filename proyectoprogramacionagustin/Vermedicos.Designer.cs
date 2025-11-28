namespace GestionCentroMedico
{
    partial class Vermedicos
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
            components = new System.ComponentModel.Container();
            btnEliminarMedicos = new Button();
            button1 = new Button();
            medicosBindingSource = new BindingSource(components);
            dgvMedicos = new DataGridView();
            btnGuardar = new Button();
            telefonoMedico = new TextBox();
            label8 = new Label();
            emailMedico = new TextBox();
            label6 = new Label();
            cmbEspecialidades = new ComboBox();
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
            Panel panelHeader = new Panel();
            Label labelTitulo = new Label();
            Panel panelEdicion = new Panel();
            Label labelEdicion = new Label();
            ((System.ComponentModel.ISupportInitialize)medicosBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).BeginInit();
            panelHeader.SuspendLayout();
            panelEdicion.SuspendLayout();
            SuspendLayout();
            // 
            // btnEliminarMedicos
            // 
            btnEliminarMedicos.BackColor = Color.FromArgb(231, 76, 60);
            btnEliminarMedicos.Cursor = Cursors.Hand;
            btnEliminarMedicos.FlatAppearance.BorderSize = 0;
            btnEliminarMedicos.FlatStyle = FlatStyle.Flat;
            btnEliminarMedicos.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnEliminarMedicos.ForeColor = Color.White;
            btnEliminarMedicos.Location = new Point(940, 405);
            btnEliminarMedicos.Name = "btnEliminarMedicos";
            btnEliminarMedicos.Size = new Size(120, 40);
            btnEliminarMedicos.TabIndex = 50;
            btnEliminarMedicos.Text = "🗑️ ELIMINAR";
            btnEliminarMedicos.UseVisualStyleBackColor = false;
            btnEliminarMedicos.Click += btnEliminarMedicos_Click;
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
            button1.TabIndex = 49;
            button1.Text = "✏️ EDITAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // medicosBindingSource
            // 
            medicosBindingSource.DataSource = typeof(Medicos);
            // 
            // dgvMedicos
            // 
            dgvMedicos.AllowUserToAddRows = false;
            dgvMedicos.AllowUserToDeleteRows = false;
            dgvMedicos.AllowUserToResizeColumns = false;
            dgvMedicos.AllowUserToResizeRows = false;
            dgvMedicos.BackgroundColor = Color.White;
            dgvMedicos.BorderStyle = BorderStyle.None;
            dgvMedicos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(231, 76, 60);
            dgvMedicos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            dgvMedicos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMedicos.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 76, 60);
            dgvMedicos.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvMedicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 57, 43);
            dgvMedicos.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvMedicos.EnableHeadersVisualStyles = false;
            dgvMedicos.GridColor = Color.FromArgb(230, 230, 230);
            dgvMedicos.Location = new Point(40, 110);
            dgvMedicos.Name = "dgvMedicos";
            dgvMedicos.RowHeadersVisible = false;
            dgvMedicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicos.ShowCellToolTips = false;
            dgvMedicos.Size = new Size(1020, 280);
            dgvMedicos.TabIndex = 72;
            dgvMedicos.CellContentClick += dgvMedicos_CellContentClick;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(580, 223);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(130, 40);
            btnGuardar.TabIndex = 73;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Visible = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // telefonoMedico
            // 
            telefonoMedico.BorderStyle = BorderStyle.FixedSingle;
            telefonoMedico.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            telefonoMedico.Location = new Point(370, 175);
            telefonoMedico.Name = "telefonoMedico";
            telefonoMedico.Size = new Size(280, 25);
            telefonoMedico.TabIndex = 89;
            telefonoMedico.Visible = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label8.ForeColor = Color.FromArgb(52, 73, 94);
            label8.Location = new Point(370, 153);
            label8.Name = "label8";
            label8.Size = new Size(58, 17);
            label8.TabIndex = 88;
            label8.Text = "Teléfono";
            label8.Visible = false;
            // 
            // emailMedico
            // 
            emailMedico.BorderStyle = BorderStyle.FixedSingle;
            emailMedico.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            emailMedico.Location = new Point(370, 115);
            emailMedico.Name = "emailMedico";
            emailMedico.Size = new Size(280, 25);
            emailMedico.TabIndex = 87;
            emailMedico.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label6.ForeColor = Color.FromArgb(52, 73, 94);
            label6.Location = new Point(370, 93);
            label6.Name = "label6";
            label6.Size = new Size(115, 17);
            label6.TabIndex = 86;
            label6.Text = "Correo Electrónico";
            label6.Visible = false;
            // 
            // cmbEspecialidades
            // 
            cmbEspecialidades.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEspecialidades.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbEspecialidades.FormattingEnabled = true;
            cmbEspecialidades.Items.AddRange(new object[] { "Cardiología", "Pediatría", "Obstetricia", "Ginecología", "Traumatología", "Ortopedia", "Psiquiatría", "Psicología", "Oftalmología" });
            cmbEspecialidades.Location = new Point(40, 115);
            cmbEspecialidades.Name = "cmbEspecialidades";
            cmbEspecialidades.Size = new Size(280, 25);
            cmbEspecialidades.TabIndex = 85;
            cmbEspecialidades.Visible = false;
            // 
            // dateTimePickerFechaNacimiento
            // 
            dateTimePickerFechaNacimiento.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePickerFechaNacimiento.Location = new Point(40, 235);
            dateTimePickerFechaNacimiento.Name = "dateTimePickerFechaNacimiento";
            dateTimePickerFechaNacimiento.Size = new Size(280, 25);
            dateTimePickerFechaNacimiento.TabIndex = 84;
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
            label7.TabIndex = 83;
            label7.Text = "Fecha de Nacimiento";
            label7.Visible = false;
            // 
            // matriculaMedico
            // 
            matriculaMedico.BorderStyle = BorderStyle.FixedSingle;
            matriculaMedico.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            matriculaMedico.Location = new Point(40, 175);
            matriculaMedico.Name = "matriculaMedico";
            matriculaMedico.Size = new Size(280, 25);
            matriculaMedico.TabIndex = 82;
            matriculaMedico.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(52, 73, 94);
            label3.Location = new Point(40, 153);
            label3.Name = "label3";
            label3.Size = new Size(63, 17);
            label3.TabIndex = 81;
            label3.Text = "Matrícula";
            label3.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label5.ForeColor = Color.FromArgb(52, 73, 94);
            label5.Location = new Point(40, 93);
            label5.Name = "label5";
            label5.Size = new Size(84, 17);
            label5.TabIndex = 80;
            label5.Text = "Especialidad";
            label5.Visible = false;
            // 
            // dniMedico
            // 
            dniMedico.BorderStyle = BorderStyle.FixedSingle;
            dniMedico.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            dniMedico.Location = new Point(370, 55);
            dniMedico.Name = "dniMedico";
            dniMedico.Size = new Size(280, 25);
            dniMedico.TabIndex = 79;
            dniMedico.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label4.ForeColor = Color.FromArgb(52, 73, 94);
            label4.Location = new Point(370, 33);
            label4.Name = "label4";
            label4.Size = new Size(30, 17);
            label4.TabIndex = 78;
            label4.Text = "DNI";
            label4.Visible = false;
            // 
            // apellidoMedico
            // 
            apellidoMedico.BorderStyle = BorderStyle.FixedSingle;
            apellidoMedico.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            apellidoMedico.Location = new Point(200, 55);
            apellidoMedico.Name = "apellidoMedico";
            apellidoMedico.Size = new Size(120, 25);
            apellidoMedico.TabIndex = 77;
            apellidoMedico.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(52, 73, 94);
            label2.Location = new Point(200, 33);
            label2.Name = "label2";
            label2.Size = new Size(58, 17);
            label2.TabIndex = 76;
            label2.Text = "Apellido";
            label2.Visible = false;
            // 
            // nombreMedico
            // 
            nombreMedico.BorderStyle = BorderStyle.FixedSingle;
            nombreMedico.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            nombreMedico.Location = new Point(40, 55);
            nombreMedico.Name = "nombreMedico";
            nombreMedico.Size = new Size(120, 25);
            nombreMedico.TabIndex = 75;
            nombreMedico.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(52, 73, 94);
            label1.Location = new Point(40, 33);
            label1.Name = "label1";
            label1.Size = new Size(58, 17);
            label1.TabIndex = 74;
            label1.Text = "Nombre";
            label1.Visible = false;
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
            panelHeader.TabIndex = 90;
            panelHeader.Paint += PanelHeader_Paint;
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitulo.ForeColor = Color.FromArgb(231, 76, 60);
            labelTitulo.Location = new Point(40, 25);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(390, 45);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "☰ Gestionar Médicos";
            // 
            // panelEdicion
            // 
            panelEdicion.BackColor = Color.White;
            panelEdicion.BorderStyle = BorderStyle.FixedSingle;
            panelEdicion.Controls.Add(labelEdicion);
            panelEdicion.Controls.Add(label1);
            panelEdicion.Controls.Add(nombreMedico);
            panelEdicion.Controls.Add(label2);
            panelEdicion.Controls.Add(apellidoMedico);
            panelEdicion.Controls.Add(label4);
            panelEdicion.Controls.Add(dniMedico);
            panelEdicion.Controls.Add(label5);
            panelEdicion.Controls.Add(cmbEspecialidades);
            panelEdicion.Controls.Add(label3);
            panelEdicion.Controls.Add(matriculaMedico);
            panelEdicion.Controls.Add(label6);
            panelEdicion.Controls.Add(emailMedico);
            panelEdicion.Controls.Add(label7);
            panelEdicion.Controls.Add(dateTimePickerFechaNacimiento);
            panelEdicion.Controls.Add(label8);
            panelEdicion.Controls.Add(telefonoMedico);
            panelEdicion.Controls.Add(btnGuardar);
            panelEdicion.Location = new Point(40, 460);
            panelEdicion.Name = "panelEdicion";
            panelEdicion.Padding = new Padding(20);
            panelEdicion.Size = new Size(1020, 270);
            panelEdicion.TabIndex = 91;
            // 
            // labelEdicion
            // 
            labelEdicion.AutoSize = true;
            labelEdicion.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            labelEdicion.ForeColor = Color.FromArgb(44, 62, 80);
            labelEdicion.Location = new Point(20, 15);
            labelEdicion.Name = "labelEdicion";
            labelEdicion.Size = new Size(152, 20);
            labelEdicion.TabIndex = 90;
            labelEdicion.Text = "Editar Información";
            labelEdicion.Visible = false;
            // 
            // Vermedicos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(1100, 750);
            Controls.Add(panelEdicion);
            Controls.Add(panelHeader);
            Controls.Add(dgvMedicos);
            Controls.Add(btnEliminarMedicos);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Vermedicos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestionar Médicos - Centro Médico Plus";
            Load += Vermedicos_Load_1;
            ((System.ComponentModel.ISupportInitialize)medicosBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelEdicion.ResumeLayout(false);
            panelEdicion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnEliminarMedicos;
        private Button button1;
        private BindingSource medicosBindingSource;
        private DataGridView dgvMedicos;
        private Button btnGuardar;
        private TextBox telefonoMedico;
        private Label label8;
        private TextBox emailMedico;
        private Label label6;
        private ComboBox cmbEspecialidades;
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
    }
}