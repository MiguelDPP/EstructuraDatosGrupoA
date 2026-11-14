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
            panel2 = new Panel();
            gbRegistrar = new GroupBox();
            gbAtencion = new GroupBox();
            gbCola = new GroupBox();
            gbInformacion = new GroupBox();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button2 = new Button();
            button3 = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            gbRegistrar.SuspendLayout();
            gbAtencion.SuspendLayout();
            gbCola.SuspendLayout();
            gbInformacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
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
            // gbRegistrar
            // 
            gbRegistrar.Controls.Add(label1);
            gbRegistrar.Controls.Add(textBox1);
            gbRegistrar.Controls.Add(button1);
            gbRegistrar.Location = new Point(24, 17);
            gbRegistrar.Name = "gbRegistrar";
            gbRegistrar.Size = new Size(465, 114);
            gbRegistrar.TabIndex = 0;
            gbRegistrar.TabStop = false;
            gbRegistrar.Text = "Registrar nuevo usuario";
            // 
            // gbAtencion
            // 
            gbAtencion.Controls.Add(label11);
            gbAtencion.Controls.Add(button3);
            gbAtencion.Controls.Add(button2);
            gbAtencion.Controls.Add(label5);
            gbAtencion.Controls.Add(label4);
            gbAtencion.Controls.Add(label3);
            gbAtencion.Location = new Point(510, 17);
            gbAtencion.Name = "gbAtencion";
            gbAtencion.Size = new Size(383, 208);
            gbAtencion.TabIndex = 1;
            gbAtencion.TabStop = false;
            gbAtencion.Text = "Atencion";
            // 
            // gbCola
            // 
            gbCola.Controls.Add(dataGridView1);
            gbCola.Location = new Point(24, 152);
            gbCola.Name = "gbCola";
            gbCola.Size = new Size(465, 257);
            gbCola.TabIndex = 2;
            gbCola.TabStop = false;
            gbCola.Text = "Personas en cola";
            // 
            // gbInformacion
            // 
            gbInformacion.Controls.Add(label10);
            gbInformacion.Controls.Add(label9);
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
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 23);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(459, 231);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(324, 64);
            button1.Name = "button1";
            button1.Size = new Size(118, 29);
            button1.TabIndex = 0;
            button1.Text = "Agregar Turno";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(22, 66);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(278, 27);
            textBox1.TabIndex = 1;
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
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(242, 120);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 3;
            label4.Text = "Nombre";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Highlight;
            label5.Location = new Point(248, 75);
            label5.Name = "label5";
            label5.Size = new Size(48, 28);
            label5.TabIndex = 4;
            label5.Text = "000";
            // 
            // button2
            // 
            button2.Location = new Point(48, 158);
            button2.Name = "button2";
            button2.Size = new Size(139, 29);
            button2.TabIndex = 3;
            button2.Text = "Siguiente Turno";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(220, 158);
            button3.Name = "button3";
            button3.Size = new Size(128, 29);
            button3.TabIndex = 5;
            button3.Text = "Cancelar Turno";
            button3.UseVisualStyleBackColor = true;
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
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 100);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 7;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 100);
            label8.Name = "label8";
            label8.Size = new Size(165, 20);
            label8.TabIndex = 8;
            label8.Text = "Ultimo turno asignado: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.Highlight;
            label9.Location = new Point(300, 48);
            label9.Name = "label9";
            label9.Size = new Size(48, 28);
            label9.TabIndex = 6;
            label9.Text = "000";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.Highlight;
            label10.Location = new Point(300, 100);
            label10.Name = "label10";
            label10.Size = new Size(48, 28);
            label10.TabIndex = 9;
            label10.Text = "000";
            // 
            // label11
            // 
            label11.Image = Properties.Resources.record_voice_over_86dp_2854C5_FILL0_wght400_GRAD0_opsz48;
            label11.Location = new Point(22, 53);
            label11.Name = "label11";
            label11.Size = new Size(165, 87);
            label11.TabIndex = 10;
            // 
            // label12
            // 
            label12.Image = Properties.Resources.groups_64dp_FFFFFF_FILL0_wght400_GRAD0_opsz48;
            label12.Location = new Point(146, -3);
            label12.Name = "label12";
            label12.Size = new Size(118, 63);
            label12.TabIndex = 11;
            // 
            // FrCola
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(917, 495);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrCola";
            Text = "FrCola";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            gbRegistrar.ResumeLayout(false);
            gbRegistrar.PerformLayout();
            gbAtencion.ResumeLayout(false);
            gbAtencion.PerformLayout();
            gbCola.ResumeLayout(false);
            gbInformacion.ResumeLayout(false);
            gbInformacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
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
        private DataGridView dataGridView1;
        private Label label1;
        private TextBox textBox1;
        private Button button1;
        private Label label3;
        private Label label4;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label11;
        private Button button3;
        private Button button2;
        private Label label5;
        private Label label12;
    }
}