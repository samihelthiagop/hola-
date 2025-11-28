namespace GestionCentroMedico
{
    partial class VerFichasMedicas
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
            dgvCitas = new DataGridView();
            btnVerDetalle = new Button();
            btnModificarCita = new Button();
            btnActualizarCita = new Button();
            txtDiagnostico = new RichTextBox();
            label1 = new Label();
            cmbMedico = new ComboBox();
            label10 = new Label();
            cmbPaciente = new ComboBox();
            label9 = new Label();
            button1 = new Button();
            Panel panelHeader = new Panel();
            Label labelTitulo = new Label();
            Panel panelEdicion = new Panel();
            Label labelEdicion = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).BeginInit();
            panelHeader.SuspendLayout();
            panelEdicion.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCitas
            // 
            dgvCitas.AllowUserToAddRows = false;
            dgvCitas.AllowUserToDeleteRows = false;
            dgvCitas.AllowUserToResizeColumns = false;
            dgvCitas.AllowUserToResizeRows = false;
            dgvCitas.BackgroundColor = Color.White;
            dgvCitas.BorderStyle = BorderStyle.None;
            dgvCitas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
            dgvCitas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            dgvCitas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCitas.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(155, 89, 182);
            dgvCitas.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCitas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 68, 173);
            dgvCitas.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvCitas.EnableHeadersVisualStyles = false;
            dgvCitas.GridColor = Color.FromArgb(230, 230, 230);
            dgvCitas.Location = new Point(40, 110);
            dgvCitas.Name = "dgvCitas";
            dgvCitas.ReadOnly = true;
            dgvCitas.RowHeadersVisible = false;
            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.ShowCellToolTips = false;
            dgvCitas.Size = new Size(1020, 280);
            dgvCitas.TabIndex = 75;
            dgvCitas.CellContentClick += dgvCitas_CellContentClick;
            // 
            // btnVerDetalle
            // 
            btnVerDetalle.BackColor = Color.FromArgb(142, 68, 173);
            btnVerDetalle.Cursor = Cursors.Hand;
            btnVerDetalle.FlatAppearance.BorderSize = 0;
            btnVerDetalle.FlatStyle = FlatStyle.Flat;
            btnVerDetalle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnVerDetalle.ForeColor = Color.White;
            btnVerDetalle.Location = new Point(470, 405);
            btnVerDetalle.Name = "btnVerDetalle";
            btnVerDetalle.Size = new Size(130, 40);
            btnVerDetalle.TabIndex = 74;
            btnVerDetalle.Text = "🔍 VER DETALLE";
            btnVerDetalle.UseVisualStyleBackColor = false;
            btnVerDetalle.Click += btnVerDetalle_Click_1;
            // 
            // btnModificarCita
            // 
            btnModificarCita.BackColor = Color.FromArgb(52, 152, 219);
            btnModificarCita.Cursor = Cursors.Hand;
            btnModificarCita.FlatAppearance.BorderSize = 0;
            btnModificarCita.FlatStyle = FlatStyle.Flat;
            btnModificarCita.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnModificarCita.ForeColor = Color.White;
            btnModificarCita.Location = new Point(40, 405);
            btnModificarCita.Name = "btnModificarCita";
            btnModificarCita.Size = new Size(120, 40);
            btnModificarCita.TabIndex = 73;
            btnModificarCita.Text = "✏️ EDITAR";
            btnModificarCita.UseVisualStyleBackColor = false;
            btnModificarCita.Click += btnModificarCita_Click;
            // 
            // btnActualizarCita
            // 
            btnActualizarCita.BackColor = Color.FromArgb(39, 174, 96);
            btnActualizarCita.FlatAppearance.BorderSize = 0;
            btnActualizarCita.FlatStyle = FlatStyle.Flat;
            btnActualizarCita.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnActualizarCita.ForeColor = Color.White;
            btnActualizarCita.Location = new Point(700, 223);
            btnActualizarCita.Name = "btnActualizarCita";
            btnActualizarCita.Size = new Size(130, 40);
            btnActualizarCita.TabIndex = 82;
            btnActualizarCita.Text = "GUARDAR";
            btnActualizarCita.UseVisualStyleBackColor = false;
            btnActualizarCita.Visible = false;
            btnActualizarCita.Click += btnActualizarCita_Click;
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.BorderStyle = BorderStyle.FixedSingle;
            txtDiagnostico.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtDiagnostico.Location = new Point(400, 55);
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.Size = new Size(430, 150);
            txtDiagnostico.TabIndex = 81;
            txtDiagnostico.Text = "";
            txtDiagnostico.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(52, 73, 94);
            label1.Location = new Point(400, 33);
            label1.Name = "label1";
            label1.Size = new Size(152, 17);
            label1.TabIndex = 80;
            label1.Text = "Diagnóstico y Detalles";
            label1.Visible = false;
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(40, 115);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(310, 25);
            cmbMedico.TabIndex = 79;
            cmbMedico.Visible = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label10.ForeColor = Color.FromArgb(52, 73, 94);
            label10.Location = new Point(40, 93);
            label10.Name = "label10";
            label10.Size = new Size(121, 17);
            label10.TabIndex = 78;
            label10.Text = "Médico Tratante";
            label10.Visible = false;
            // 
            // cmbPaciente
            // 
            cmbPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbPaciente.FormattingEnabled = true;
            cmbPaciente.Location = new Point(40, 55);
            cmbPaciente.Name = "cmbPaciente";
            cmbPaciente.Size = new Size(310, 25);
            cmbPaciente.TabIndex = 77;
            cmbPaciente.Visible = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label9.ForeColor = Color.FromArgb(52, 73, 94);
            label9.Location = new Point(40, 33);
            label9.Name = "label9";
            label9.Size = new Size(60, 17);
            label9.TabIndex = 76;
            label9.Text = "Paciente";
            label9.Visible = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(231, 76, 60);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(940, 405);
            button1.Name = "button1";
            button1.Size = new Size(120, 40);
            button1.TabIndex = 83;
            button1.Text = "🗑️ ELIMINAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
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
            panelHeader.TabIndex = 84;
            panelHeader.Paint += PanelHeader_Paint;
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitulo.ForeColor = Color.FromArgb(155, 89, 182);
            labelTitulo.Location = new Point(40, 25);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(460, 45);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "☰ Gestionar Fichas Médicas";
            // 
            // panelEdicion
            // 
            panelEdicion.BackColor = Color.White;
            panelEdicion.BorderStyle = BorderStyle.FixedSingle;
            panelEdicion.Controls.Add(labelEdicion);
            panelEdicion.Controls.Add(label9);
            panelEdicion.Controls.Add(cmbPaciente);
            panelEdicion.Controls.Add(label10);
            panelEdicion.Controls.Add(cmbMedico);
            panelEdicion.Controls.Add(label1);
            panelEdicion.Controls.Add(txtDiagnostico);
            panelEdicion.Controls.Add(btnActualizarCita);
            panelEdicion.Location = new Point(40, 460);
            panelEdicion.Name = "panelEdicion";
            panelEdicion.Padding = new Padding(20);
            panelEdicion.Size = new Size(1020, 270);
            panelEdicion.TabIndex = 85;
            // 
            // labelEdicion
            // 
            labelEdicion.AutoSize = true;
            labelEdicion.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            labelEdicion.ForeColor = Color.FromArgb(44, 62, 80);
            labelEdicion.Location = new Point(20, 15);
            labelEdicion.Name = "labelEdicion";
            labelEdicion.Size = new Size(152, 20);
            labelEdicion.TabIndex = 83;
            labelEdicion.Text = "Editar Información";
            labelEdicion.Visible = false;
            // 
            // VerFichasMedicas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(1100, 750);
            Controls.Add(panelEdicion);
            Controls.Add(panelHeader);
            Controls.Add(button1);
            Controls.Add(dgvCitas);
            Controls.Add(btnVerDetalle);
            Controls.Add(btnModificarCita);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "VerFichasMedicas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestionar Fichas - Centro Médico Plus";
            ((System.ComponentModel.ISupportInitialize)dgvCitas).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelEdicion.ResumeLayout(false);
            panelEdicion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCitas;
        private Button btnVerDetalle;
        private Button btnModificarCita;
        private Button btnActualizarCita;
        private RichTextBox txtDiagnostico;
        private Label label1;
        private ComboBox cmbMedico;
        private Label label10;
        private ComboBox cmbPaciente;
        private Label label9;
        private Button button1;
    }
}