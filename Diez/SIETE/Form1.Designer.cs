namespace Diez.SIETE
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
            label1 = new Label();
            label9 = new Label();
            label10 = new Label();
            comboMaterias = new ComboBox();
            textReporte = new TextBox();
            btnRegistrarAlumno = new Button();
            btnReporte = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Algerian", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SaddleBrown;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(402, 45);
            label1.TabIndex = 0;
            label1.Text = "\"NUEVO HORIZONTE.\"";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Algerian", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.SaddleBrown;
            label9.Location = new Point(452, 113);
            label9.Name = "label9";
            label9.Size = new Size(118, 25);
            label9.TabIndex = 8;
            label9.Text = "materia:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Algerian", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.SaddleBrown;
            label10.Location = new Point(453, 244);
            label10.Name = "label10";
            label10.Size = new Size(117, 25);
            label10.TabIndex = 9;
            label10.Text = "reporte:";
            // 
            // comboMaterias
            // 
            comboMaterias.BackColor = Color.Tan;
            comboMaterias.FormattingEnabled = true;
            comboMaterias.Location = new Point(576, 110);
            comboMaterias.Name = "comboMaterias";
            comboMaterias.Size = new Size(279, 28);
            comboMaterias.TabIndex = 10;
            comboMaterias.SelectedIndexChanged += comboMaterias_SelectedIndexChanged;
            // 
            // textReporte
            // 
            textReporte.BackColor = Color.Tan;
            textReporte.Location = new Point(576, 242);
            textReporte.Name = "textReporte";
            textReporte.Size = new Size(279, 27);
            textReporte.TabIndex = 11;
            // 
            // btnRegistrarAlumno
            // 
            btnRegistrarAlumno.BackColor = Color.Tan;
            btnRegistrarAlumno.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrarAlumno.Location = new Point(623, 157);
            btnRegistrarAlumno.Name = "btnRegistrarAlumno";
            btnRegistrarAlumno.Size = new Size(232, 39);
            btnRegistrarAlumno.TabIndex = 30;
            btnRegistrarAlumno.Text = "REGISTRAR ALUMNO";
            btnRegistrarAlumno.UseVisualStyleBackColor = false;
            btnRegistrarAlumno.Click += btnRegistrarAlumno_Click;
            // 
            // btnReporte
            // 
            btnReporte.BackColor = Color.Tan;
            btnReporte.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReporte.Location = new Point(689, 291);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(166, 39);
            btnReporte.TabIndex = 31;
            btnReporte.Text = "REPORTE";
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Tan;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dataGridView1.Location = new Point(16, 79);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(428, 368);
            dataGridView1.TabIndex = 32;
            // 
            // Column1
            // 
            Column1.HeaderText = "ALUMNO";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "PROMEDIO";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "ESTADO";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // button1
            // 
            button1.BackColor = Color.Tan;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(721, 408);
            button1.Name = "button1";
            button1.Size = new Size(166, 39);
            button1.TabIndex = 33;
            button1.Text = "CERRAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(910, 468);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(btnReporte);
            Controls.Add(btnRegistrarAlumno);
            Controls.Add(textReporte);
            Controls.Add(comboMaterias);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label9;
        private Label label10;
        private ComboBox comboMaterias;
        private TextBox textReporte;
        private Button btnRegistrarAlumno;
        private Button btnReporte;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button button1;
    }
}