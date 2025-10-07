namespace Diez.NUEVE
{
    partial class Form2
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
            label2 = new Label();
            textPelicula = new TextBox();
            textHorario = new TextBox();
            label3 = new Label();
            textSala = new TextBox();
            label4 = new Label();
            textCapacidad = new TextBox();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            btnAgregar = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Magneto", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(289, 41);
            label1.TabIndex = 0;
            label1.Text = "FUNCIONES:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 72);
            label2.Name = "label2";
            label2.Size = new Size(84, 28);
            label2.TabIndex = 1;
            label2.Text = "Película:";
            // 
            // textPelicula
            // 
            textPelicula.Location = new Point(102, 73);
            textPelicula.Name = "textPelicula";
            textPelicula.Size = new Size(371, 27);
            textPelicula.TabIndex = 2;
            // 
            // textHorario
            // 
            textHorario.Location = new Point(102, 118);
            textHorario.Name = "textHorario";
            textHorario.Size = new Size(371, 27);
            textHorario.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 117);
            label3.Name = "label3";
            label3.Size = new Size(82, 28);
            label3.TabIndex = 3;
            label3.Text = "Horario:";
            // 
            // textSala
            // 
            textSala.Location = new Point(572, 72);
            textSala.Name = "textSala";
            textSala.Size = new Size(146, 27);
            textSala.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(513, 71);
            label4.Name = "label4";
            label4.Size = new Size(53, 28);
            label4.TabIndex = 5;
            label4.Text = "Sala:";
            // 
            // textCapacidad
            // 
            textCapacidad.Location = new Point(628, 117);
            textCapacidad.Name = "textCapacidad";
            textCapacidad.Size = new Size(90, 27);
            textCapacidad.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(513, 116);
            label5.Name = "label5";
            label5.Size = new Size(109, 28);
            label5.TabIndex = 7;
            label5.Text = "Capacidad:";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Window;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 172);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(706, 188);
            dataGridView1.TabIndex = 9;
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(12, 396);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(154, 42);
            btnAgregar.TabIndex = 10;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(564, 396);
            button1.Name = "button1";
            button1.Size = new Size(154, 42);
            button1.TabIndex = 16;
            button1.Text = "SALIR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(743, 450);
            Controls.Add(button1);
            Controls.Add(btnAgregar);
            Controls.Add(dataGridView1);
            Controls.Add(textCapacidad);
            Controls.Add(label5);
            Controls.Add(textSala);
            Controls.Add(label4);
            Controls.Add(textHorario);
            Controls.Add(label3);
            Controls.Add(textPelicula);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textPelicula;
        private TextBox textHorario;
        private Label label3;
        private TextBox textSala;
        private Label label4;
        private TextBox textCapacidad;
        private Label label5;
        private DataGridView dataGridView1;
        private Button btnAgregar;
        private Button button1;
    }
}