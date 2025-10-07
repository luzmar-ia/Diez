namespace Diez.SEIS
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
            textTitulo = new TextBox();
            textAutor = new TextBox();
            label3 = new Label();
            textISBN = new TextBox();
            label4 = new Label();
            textCategoria = new TextBox();
            label5 = new Label();
            textCopias = new TextBox();
            label6 = new Label();
            btnGuardar = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Perpetua Titling MT", 24F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(465, 47);
            label1.TabIndex = 2;
            label1.Text = "DATOS DE LOS LIBROS:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(12, 78);
            label2.Name = "label2";
            label2.Size = new Size(102, 27);
            label2.TabIndex = 3;
            label2.Text = "TÍTULO:";
            // 
            // textTitulo
            // 
            textTitulo.BackColor = Color.MistyRose;
            textTitulo.Location = new Point(120, 78);
            textTitulo.Name = "textTitulo";
            textTitulo.Size = new Size(357, 27);
            textTitulo.TabIndex = 4;
            // 
            // textAutor
            // 
            textAutor.BackColor = Color.MistyRose;
            textAutor.Location = new Point(120, 122);
            textAutor.Name = "textAutor";
            textAutor.Size = new Size(357, 27);
            textAutor.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(12, 122);
            label3.Name = "label3";
            label3.Size = new Size(99, 27);
            label3.TabIndex = 5;
            label3.Text = "AUTOR:";
            // 
            // textISBN
            // 
            textISBN.BackColor = Color.MistyRose;
            textISBN.Location = new Point(83, 166);
            textISBN.Name = "textISBN";
            textISBN.Size = new Size(394, 27);
            textISBN.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(12, 166);
            label4.Name = "label4";
            label4.Size = new Size(65, 27);
            label4.TabIndex = 7;
            label4.Text = "ISBN:";
            // 
            // textCategoria
            // 
            textCategoria.BackColor = Color.MistyRose;
            textCategoria.Location = new Point(169, 208);
            textCategoria.Name = "textCategoria";
            textCategoria.Size = new Size(308, 27);
            textCategoria.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(12, 208);
            label5.Name = "label5";
            label5.Size = new Size(151, 27);
            label5.TabIndex = 9;
            label5.Text = "CATEGORÍA:";
            // 
            // textCopias
            // 
            textCopias.BackColor = Color.MistyRose;
            textCopias.Location = new Point(120, 252);
            textCopias.Name = "textCopias";
            textCopias.Size = new Size(357, 27);
            textCopias.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Perpetua Titling MT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(16, 252);
            label6.Name = "label6";
            label6.Size = new Size(98, 27);
            label6.TabIndex = 11;
            label6.Text = "COPIAS:";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.MistyRose;
            btnGuardar.Font = new Font("Perpetua Titling MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.Black;
            btnGuardar.Location = new Point(16, 315);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(148, 42);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.MistyRose;
            button2.Font = new Font("Perpetua Titling MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(329, 315);
            button2.Name = "button2";
            button2.Size = new Size(148, 42);
            button2.TabIndex = 14;
            button2.Text = "SALIR";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCoral;
            ClientSize = new Size(506, 384);
            Controls.Add(button2);
            Controls.Add(btnGuardar);
            Controls.Add(textCopias);
            Controls.Add(label6);
            Controls.Add(textCategoria);
            Controls.Add(label5);
            Controls.Add(textISBN);
            Controls.Add(label4);
            Controls.Add(textAutor);
            Controls.Add(label3);
            Controls.Add(textTitulo);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.DarkSalmon;
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textTitulo;
        private TextBox textAutor;
        private Label label3;
        private TextBox textISBN;
        private Label label4;
        private TextBox textCategoria;
        private Label label5;
        private TextBox textCopias;
        private Label label6;
        private Button btnGuardar;
        private Button button2;
    }
}