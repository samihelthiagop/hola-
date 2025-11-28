namespace GestionCentroMedico
{
    partial class CrearFichaMedica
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
            cmbMedico = new ComboBox();
            label10 = new Label();
            cmbPaciente = new ComboBox();
            label9 = new Label();
            label1 = new Label();
            txtDiagnostico = new RichTextBox();
            btnGuardarCita = new Button();
            label2 = new Label();
            txtMotivo = new TextBox();
            labelMotivo = new Label();
            panelHeader = new Panel();
            labelTitulo = new Label();
            panelFormulario = new Panel();
            panelHeader.SuspendLayout();
            panelFormulario.SuspendLayout();
            SuspendLayout();
            // 
            // cmbMedico
            // 
            cmbMedico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedico.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbMedico.FormattingEnabled = true;
            cmbMedico.Location = new Point(20, 125);
            cmbMedico.Name = "cmbMedico";
            cmbMedico.Size = new Size(390, 25);
            cmbMedico.TabIndex = 29;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label10.ForeColor = Color.FromArgb(52, 73, 94);
            label10.Location = new Point(20, 103);
            label10.Name = "label10";
            label10.Size = new Size(121, 17);
            label10.TabIndex = 28;
            label10.Text = "Médico Tratante";
            // 
            // cmbPaciente
            // 
            cmbPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaciente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cmbPaciente.FormattingEnabled = true;
            cmbPaciente.Location = new Point(20, 65);
            cmbPaciente.Name = "cmbPaciente";
            cmbPaciente.Size = new Size(390, 25);
            cmbPaciente.TabIndex = 27;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label9.ForeColor = Color.FromArgb(52, 73, 94);
            label9.Location = new Point(20, 43);
            label9.Name = "label9";
            label9.Size = new Size(60, 17);
            label9.TabIndex = 26;
            label9.Text = "Paciente";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(52, 73, 94);
            label1.Location = new Point(20, 223);
            label1.Name = "label1";
            label1.Size = new Size(83, 17);
            label1.TabIndex = 30;
            label1.Text = "Diagnóstico";
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.BorderStyle = BorderStyle.FixedSingle;
            txtDiagnostico.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtDiagnostico.Location = new Point(20, 245);
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.Size = new Size(390, 110);
            txtDiagnostico.TabIndex = 31;
            txtDiagnostico.Text = "";
            // 
            // btnGuardarCita
            // 
            btnGuardarCita.BackColor = Color.FromArgb(155, 89, 182);
            btnGuardarCita.Cursor = Cursors.Hand;
            btnGuardarCita.FlatAppearance.BorderSize = 0;
            btnGuardarCita.FlatStyle = FlatStyle.Flat;
            btnGuardarCita.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarCita.ForeColor = Color.White;
            btnGuardarCita.Location = new Point(190, 405);
            btnGuardarCita.Name = "btnGuardarCita";
            btnGuardarCita.Size = new Size(180, 55);
            btnGuardarCita.TabIndex = 32;
            btnGuardarCita.Text = "✓ GUARDAR";
            btnGuardarCita.UseVisualStyleBackColor = false;
            btnGuardarCita.Click += btnGuardarCita_Click_1;
            btnGuardarCita.Paint += ButtonRounded_Paint;
            // 
            // txtMotivo
            // 
            txtMotivo.BorderStyle = BorderStyle.FixedSingle;
            txtMotivo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtMotivo.Location = new Point(20, 185);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(390, 25);
            txtMotivo.TabIndex = 38;
            // 
            // labelMotivo
            // 
            labelMotivo.AutoSize = true;
            labelMotivo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            labelMotivo.ForeColor = Color.FromArgb(52, 73, 94);
            labelMotivo.Location = new Point(20, 163);
            labelMotivo.Name = "labelMotivo";
            labelMotivo.Size = new Size(130, 17);
            labelMotivo.TabIndex = 37;
            labelMotivo.Text = "Motivo de Consulta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(41, 128, 185);
            label2.Location = new Point(20, 20);
            label2.Name = "label2";
            label2.Size = new Size(247, 21);
            label2.TabIndex = 33;
            label2.Text = "📄 Creación de Ficha Médica";
            label2.Visible = false;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(labelTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(30, 20, 30, 20);
            panelHeader.Size = new Size(550, 90);
            panelHeader.TabIndex = 34;
            panelHeader.Paint += PanelHeader_Paint;
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitulo.ForeColor = Color.FromArgb(155, 89, 182);
            labelTitulo.Location = new Point(30, 25);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(350, 41);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "✓ Nueva Ficha Médica";
            // 
            // panelFormulario
            // 
            panelFormulario.BackColor = Color.White;
            panelFormulario.BorderStyle = BorderStyle.None;
            panelFormulario.Controls.Add(txtMotivo);
            panelFormulario.Controls.Add(labelMotivo);
            panelFormulario.Controls.Add(label2);
            panelFormulario.Controls.Add(label9);
            panelFormulario.Controls.Add(cmbPaciente);
            panelFormulario.Controls.Add(label10);
            panelFormulario.Controls.Add(cmbMedico);
            panelFormulario.Controls.Add(label1);
            panelFormulario.Controls.Add(txtDiagnostico);
            panelFormulario.Controls.Add(btnGuardarCita);
            panelFormulario.Location = new Point(30, 110);
            panelFormulario.Name = "panelFormulario";
            panelFormulario.Padding = new Padding(20);
            panelFormulario.Size = new Size(490, 480);
            panelFormulario.TabIndex = 35;
            panelFormulario.Paint += PanelCard_Paint;
            // 
            // CrearFichaMedica
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(550, 620);
            Controls.Add(panelFormulario);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CrearFichaMedica";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nueva Ficha - Centro Médico Plus";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFormulario.ResumeLayout(false);
            panelFormulario.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMedico;
        private Label label10;
        private ComboBox cmbPaciente;
        private Label label9;
        private Label label1;
        private RichTextBox txtDiagnostico;
        private Button btnGuardarCita;
        private Label label2;
        private TextBox txtMotivo;
        private Label labelMotivo;
        private Panel panelHeader;
        private Label labelTitulo;
        private Panel panelFormulario;
    }
}