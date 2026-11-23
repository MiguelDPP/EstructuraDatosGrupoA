namespace EstructuraDeDatos.Presentation.Cola
{
    partial class FrCola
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
            panel1 = new Panel();
            label12 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            gbInformacion = new GroupBox();
            lblNextTurno = new Label();
            lblTurnoCount = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            gbCola = new GroupBox();
            tableTurnos = new DataGridView();
            Turno = new DataGridViewTextBoxColumn();
            Documento = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            gbAtencion = new GroupBox();
            label11 = new Label();
            btnNext = new Button();
            lblTurnoId = new Label();
            lblTurnoName = new Label();
            label3 = new Label();
            gbRegistrar = new GroupBox();
            label1 = new Label();
            txtDocumento = new TextBox();
            btnAdd = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            gbInformacion.SuspendLayout();
            gbCola.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tableTurnos).BeginInit();
            gbAtencion.SuspendLayout();
            gbRegistrar.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(918, 63);
            panel1.TabIndex = 0;
            // 
            // label12
            // 
            label12.Image = Properties.Resources.groups_64dp_FFFFFF_FILL0_wght400_GRAD0_opsz48;
            label12.Location = new Point(146, -3);
            label12.Name = "label12";
            label12.Size = new Size(118, 63);
            label12.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(257, 9);
            label2.Name = "label2";
            label2.Size = new Size(440, 40);
            label2.TabIndex = 3;
            label2.Text = "Sistema de Atencion de Turnos";
            // 
            // panel2
            // 
            panel2.Controls.Add(gbInformacion);
            panel2.Controls.Add(gbCola);
            panel2.Controls.Add(gbAtencion);
            panel2.Controls.Add(gbRegistrar);
            panel2.Location = new Point(0, 63);
            panel2.Name = "panel2";
            panel2.Size = new Size(918, 430);
            panel2.TabIndex = 1;
            // 
            // gbInformacion
            // 
            gbInformacion.Controls.Add(lblNextTurno);
            gbInformacion.Controls.Add(lblTurnoCount);
            gbInformacion.Controls.Add(label8);
            gbInformacion.Controls.Add(label7);
            gbInformacion.Controls.Add(label6);
            gbInformacion.Location = new Point(510, 242);
            gbInformacion.Name = "gbInformacion";
            gbInformacion.Size = new Size(383, 167);
            gbInformacion.TabIndex = 3;
            gbInformacion.TabStop = false;
            gbInformacion.Text = "Información";
            // 
            // lblNextTurno
            // 
            lblNextTurno.AutoSize = true;
            lblNextTurno.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNextTurno.ForeColor = SystemColors.Highlight;
            lblNextTurno.Location = new Point(300, 100);
            lblNextTurno.Name = "lblNextTurno";
            lblNextTurno.Size = new Size(48, 28);
            lblNextTurno.TabIndex = 9;
            lblNextTurno.Text = "000";
            // 
            // lblTurnoCount
            // 
            lblTurnoCount.AutoSize = true;
            lblTurnoCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTurnoCount.ForeColor = SystemColors.Highlight;
            lblTurnoCount.Location = new Point(300, 48);
            lblTurnoCount.Name = "lblTurnoCount";
            lblTurnoCount.Size = new Size(48, 28);
            lblTurnoCount.TabIndex = 6;
            lblTurnoCount.Text = "000";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 100);
            label8.Name = "label8";
            label8.Size = new Size(116, 20);
            label8.TabIndex = 8;
            label8.Text = "Siguiente Turno:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 100);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 55);
            label6.Name = "label6";
            label6.Size = new Size(206, 20);
            label6.TabIndex = 6;
            label6.Text = "Total de los turnos en espera: ";
            // 
            // gbCola
            // 
            gbCola.Controls.Add(tableTurnos);
            gbCola.Location = new Point(24, 152);
            gbCola.Name = "gbCola";
            gbCola.Size = new Size(465, 257);
            gbCola.TabIndex = 2;
            gbCola.TabStop = false;
            gbCola.Text = "Personas en cola";
            // 
            // tableTurnos
            // 
            tableTurnos.AllowUserToAddRows = false;
            tableTurnos.AllowUserToDeleteRows = false;
            tableTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableTurnos.Columns.AddRange(new DataGridViewColumn[] { Turno, Documento, Nombre });
            tableTurnos.Dock = DockStyle.Fill;
            tableTurnos.Location = new Point(3, 23);
            tableTurnos.Name = "tableTurnos";
            tableTurnos.ReadOnly = true;
            tableTurnos.RowHeadersWidth = 51;
            tableTurnos.Size = new Size(459, 231);
            tableTurnos.TabIndex = 0;
            // 
            // Turno
            // 
            Turno.HeaderText = "Turno";
            Turno.MinimumWidth = 6;
            Turno.Name = "Turno";
            Turno.ReadOnly = true;
            Turno.Width = 125;
            // 
            // Documento
            // 
            Documento.HeaderText = "Documento";
            Documento.MinimumWidth = 6;
            Documento.Name = "Documento";
            Documento.ReadOnly = true;
            Documento.Width = 125;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 125;
            // 
            // gbAtencion
            // 
            gbAtencion.Controls.Add(label11);
            gbAtencion.Controls.Add(btnNext);
            gbAtencion.Controls.Add(lblTurnoId);
            gbAtencion.Controls.Add(lblTurnoName);
            gbAtencion.Controls.Add(label3);
            gbAtencion.Location = new Point(510, 17);
            gbAtencion.Name = "gbAtencion";
            gbAtencion.Size = new Size(383, 208);
            gbAtencion.TabIndex = 1;
            gbAtencion.TabStop = false;
            gbAtencion.Text = "Atencion";
            // 
            // label11
            // 
            label11.Image = Properties.Resources.record_voice_over_86dp_2854C5_FILL0_wght400_GRAD0_opsz48;
            label11.Location = new Point(22, 53);
            label11.Name = "label11";
            label11.Size = new Size(165, 87);
            label11.TabIndex = 10;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(48, 158);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(307, 29);
            btnNext.TabIndex = 3;
            btnNext.Text = "Siguiente Turno";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // lblTurnoId
            // 
            lblTurnoId.AutoSize = true;
            lblTurnoId.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTurnoId.ForeColor = SystemColors.Highlight;
            lblTurnoId.Location = new Point(248, 75);
            lblTurnoId.Name = "lblTurnoId";
            lblTurnoId.Size = new Size(48, 28);
            lblTurnoId.TabIndex = 4;
            lblTurnoId.Text = "000";
            // 
            // lblTurnoName
            // 
            lblTurnoName.AutoSize = true;
            lblTurnoName.Location = new Point(242, 120);
            lblTurnoName.Name = "lblTurnoName";
            lblTurnoName.Size = new Size(64, 20);
            lblTurnoName.TabIndex = 3;
            lblTurnoName.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.2F, FontStyle.Bold);
            label3.Location = new Point(191, 33);
            label3.Name = "label3";
            label3.Size = new Size(157, 32);
            label3.TabIndex = 3;
            label3.Text = "Turno actual";
            // 
            // gbRegistrar
            // 
            gbRegistrar.Controls.Add(label1);
            gbRegistrar.Controls.Add(txtDocumento);
            gbRegistrar.Controls.Add(btnAdd);
            gbRegistrar.Location = new Point(24, 17);
            gbRegistrar.Name = "gbRegistrar";
            gbRegistrar.Size = new Size(465, 114);
            gbRegistrar.TabIndex = 0;
            gbRegistrar.TabStop = false;
            gbRegistrar.Text = "Registrar nuevo usuario";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 33);
            label1.Name = "label1";
            label1.Size = new Size(164, 20);
            label1.TabIndex = 2;
            label1.Text = "Documento del usuario";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(22, 66);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(278, 27);
            txtDocumento.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(324, 64);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(118, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Agregar Turno";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // FrCola
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(917, 495);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MaximizeBox = false;
            MaximumSize = new Size(935, 542);
            MinimumSize = new Size(935, 542);
            Name = "FrCola";
            Text = "FrCola";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            gbInformacion.ResumeLayout(false);
            gbInformacion.PerformLayout();
            gbCola.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tableTurnos).EndInit();
            gbAtencion.ResumeLayout(false);
            gbAtencion.PerformLayout();
            gbRegistrar.ResumeLayout(false);
            gbRegistrar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private GroupBox gbInformacion;
        private GroupBox gbCola;
        private GroupBox gbAtencion;
        private GroupBox gbRegistrar;
        private Label label2;
        private DataGridView tableTurnos;
        private Label label1;
        private TextBox txtDocumento;
        private Button btnAdd;
        private Label label3;
        private Label lblTurnoName;
        private Label lblNextTurno;
        private Label lblTurnoCount;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label11;
        private Button button3;
        private Button btnNext;
        private Label lblTurnoId;
        private Label label12;
        private DataGridViewTextBoxColumn Turno;
        private DataGridViewTextBoxColumn Documento;
        private DataGridViewTextBoxColumn Nombre;
    }
}