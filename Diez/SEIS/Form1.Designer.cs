namespace Diez.SEIS
{
    partial class Form1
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            btnAgregarLibro = new Button();
            btnPrestar = new Button();
            button2 = new Button();
            btnReporte = new Button();
            textMatricula = new TextBox();
            label3 = new Label();
            textAlumno = new TextBox();
            label2 = new Label();
            textISBN = new TextBox();
            label4 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label5 = new Label();
            label6 = new Label();
            dateTimePicker2 = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.MistyRose;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 69);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(925, 302);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Perpetua Titling MT", 24F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(429, 47);
            label1.TabIndex = 1;
            label1.Text = "BIBLIOTECA DIGITAL:";
            // 
            // btnAgregarLibro
            // 
            btnAgregarLibro.BackColor = Color.MistyRose;
            btnAgregarLibro.Font = new Font("Perpetua Titling MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregarLibro.Location = new Point(789, 12);
            btnAgregarLibro.Name = "btnAgregarLibro";
            btnAgregarLibro.Size = new Size(148, 42);
            btnAgregarLibro.TabIndex = 2;
            btnAgregarLibro.Text = "AGREGAR";
            btnAgregarLibro.UseVisualStyleBackColor = false;
            btnAgregarLibro.Click += btnAgregarLibro_Click;
            // 
            // btnPrestar
            // 
            btnPrestar.BackColor = Color.MistyRose;
            btnPrestar.Font = new Font("Perpetua Titling MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrestar.Location = new Point(987, 329);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(148, 42);
            btnPrestar.TabIndex = 3;
            btnPrestar.Text = "PRÉSTAMO";
            btnPrestar.UseVisualStyleBackColor = false;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.MistyRose;
            button2.Font = new Font("Perpetua Titling MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.Location = new Point(1282, 329);
            button2.Name = "button2";
            button2.Size = new Size(148, 42);
            button2.TabIndex = 4;
            button2.Text = "SALIR";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnReporte
            // 
            btnReporte.BackColor = Color.MistyRose;
            btnReporte.Font = new Font("Perpetua Titling MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReporte.Location = new Point(1178, 14);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(241, 42);
            btnReporte.TabIndex = 5;
            btnReporte.Text = "REPORTE MENSUAL";
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
            // 
            // textMatricula
            // 
            textMatricula.BackColor = Color.MistyRose;
            textMatricula.Location = new Point(1122, 129);
            textMatricula.Name = "textMatricula";
            textMatricula.Size = new Size(308, 27);
            textMatricula.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(965, 129);
            label3.Name = "label3";
            label3.Size = new Size(151, 27);
            label3.TabIndex = 8;
            label3.Text = "MATRÍCULA:";
            // 
            // textAlumno
            // 
            textAlumno.BackColor = Color.MistyRose;
            textAlumno.Location = new Point(1091, 79);
            textAlumno.Name = "textAlumno";
            textAlumno.Size = new Size(339, 27);
            textAlumno.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(965, 79);
            label2.Name = "label2";
            label2.Size = new Size(120, 27);
            label2.TabIndex = 10;
            label2.Text = "ALUMNO:";
            // 
            // textISBN
            // 
            textISBN.BackColor = Color.MistyRose;
            textISBN.Location = new Point(1036, 177);
            textISBN.Name = "textISBN";
            textISBN.Size = new Size(394, 27);
            textISBN.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(965, 177);
            label4.Name = "label4";
            label4.Size = new Size(65, 27);
            label4.TabIndex = 12;
            label4.Text = "ISBN:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(1063, 229);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(298, 27);
            dateTimePicker1.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(965, 274);
            label5.Name = "label5";
            label5.Size = new Size(81, 27);
            label5.TabIndex = 17;
            label5.Text = "FINAL:";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(965, 228);
            label6.Name = "label6";
            label6.Size = new Size(92, 27);
            label6.TabIndex = 16;
            label6.Text = "INICIO:";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(1063, 275);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(298, 27);
            dateTimePicker2.TabIndex = 18;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCoral;
            ClientSize = new Size(1442, 450);
            Controls.Add(dateTimePicker2);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(dateTimePicker1);
            Controls.Add(textISBN);
            Controls.Add(label4);
            Controls.Add(textAlumno);
            Controls.Add(label2);
            Controls.Add(textMatricula);
            Controls.Add(label3);
            Controls.Add(btnReporte);
            Controls.Add(button2);
            Controls.Add(btnPrestar);
            Controls.Add(btnAgregarLibro);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Button btnAgregarLibro;
        private Button btnPrestar;
        private Button button2;
        private Button btnReporte;
        private TextBox textMatricula;
        private Label label3;
        private TextBox textAlumno;
        private Label label2;
        private TextBox textISBN;
        private Label label4;
        private DateTimePicker dateTimePicker1;
        private Label label5;
        private Label label6;
        private DateTimePicker dateTimePicker2;
    }
}