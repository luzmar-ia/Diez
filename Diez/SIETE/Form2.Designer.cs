namespace Diez.SIETE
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
            textMateria = new TextBox();
            textFinal = new TextBox();
            textP3 = new TextBox();
            textP2 = new TextBox();
            textP1 = new TextBox();
            textNombre = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnGuardar = new Button();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // textMateria
            // 
            textMateria.BackColor = Color.Tan;
            textMateria.Location = new Point(140, 115);
            textMateria.Name = "textMateria";
            textMateria.Size = new Size(195, 27);
            textMateria.TabIndex = 27;
            // 
            // textFinal
            // 
            textFinal.BackColor = Color.Tan;
            textFinal.Location = new Point(202, 279);
            textFinal.Name = "textFinal";
            textFinal.Size = new Size(133, 27);
            textFinal.TabIndex = 26;
            // 
            // textP3
            // 
            textP3.BackColor = Color.Tan;
            textP3.Location = new Point(156, 239);
            textP3.Name = "textP3";
            textP3.Size = new Size(179, 27);
            textP3.TabIndex = 25;
            // 
            // textP2
            // 
            textP2.BackColor = Color.Tan;
            textP2.Location = new Point(156, 198);
            textP2.Name = "textP2";
            textP2.Size = new Size(179, 27);
            textP2.TabIndex = 24;
            // 
            // textP1
            // 
            textP1.BackColor = Color.Tan;
            textP1.Location = new Point(156, 157);
            textP1.Name = "textP1";
            textP1.Size = new Size(179, 27);
            textP1.TabIndex = 23;
            // 
            // textNombre
            // 
            textNombre.BackColor = Color.Tan;
            textNombre.Location = new Point(272, 77);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(359, 27);
            textNombre.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Algerian", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.SaddleBrown;
            label7.Location = new Point(16, 118);
            label7.Name = "label7";
            label7.Size = new Size(118, 25);
            label7.TabIndex = 21;
            label7.Text = "materia:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Algerian", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.SaddleBrown;
            label6.Location = new Point(16, 281);
            label6.Name = "label6";
            label6.Size = new Size(180, 25);
            label6.TabIndex = 20;
            label6.Text = "examen final:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Algerian", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.SaddleBrown;
            label5.Location = new Point(16, 242);
            label5.Name = "label5";
            label5.Size = new Size(134, 25);
            label5.TabIndex = 19;
            label5.Text = "parcial 3:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Algerian", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.SaddleBrown;
            label4.Location = new Point(16, 201);
            label4.Name = "label4";
            label4.Size = new Size(134, 25);
            label4.TabIndex = 18;
            label4.Text = "parcial 2:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Algerian", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.SaddleBrown;
            label3.Location = new Point(16, 161);
            label3.Name = "label3";
            label3.Size = new Size(134, 25);
            label3.TabIndex = 17;
            label3.Text = "parcial 1:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Algerian", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SaddleBrown;
            label2.Location = new Point(17, 79);
            label2.Name = "label2";
            label2.Size = new Size(249, 25);
            label2.TabIndex = 16;
            label2.Text = "Nombre del alumno:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Algerian", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SaddleBrown;
            label1.Location = new Point(16, 9);
            label1.Name = "label1";
            label1.Size = new Size(400, 45);
            label1.TabIndex = 28;
            label1.Text = "DATOS DEL ALUMNO:";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Tan;
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(100, 337);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(166, 39);
            btnGuardar.TabIndex = 29;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Tan;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(369, 118);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(730, 280);
            dataGridView1.TabIndex = 30;
            // 
            // button1
            // 
            button1.BackColor = Color.Tan;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(933, 12);
            button1.Name = "button1";
            button1.Size = new Size(166, 39);
            button1.TabIndex = 31;
            button1.Text = "SALIR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1111, 410);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(btnGuardar);
            Controls.Add(label1);
            Controls.Add(textMateria);
            Controls.Add(textFinal);
            Controls.Add(textP3);
            Controls.Add(textP2);
            Controls.Add(textP1);
            Controls.Add(textNombre);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textMateria;
        private TextBox textFinal;
        private TextBox textP3;
        private TextBox textP2;
        private TextBox textP1;
        private TextBox textNombre;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnGuardar;
        private DataGridView dataGridView1;
        private Button button1;
    }
}