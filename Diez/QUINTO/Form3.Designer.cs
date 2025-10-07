namespace Diez.QUINTO
{
    partial class Form3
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
            label2 = new Label();
            textCodigo = new TextBox();
            label1 = new Label();
            label3 = new Label();
            textNombre = new TextBox();
            label4 = new Label();
            textPrecio = new TextBox();
            label5 = new Label();
            textCantidad = new TextBox();
            label6 = new Label();
            textMinimo = new TextBox();
            comboCategoria = new ComboBox();
            btnGuardar = new Button();
            label7 = new Label();
            btnVender = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(318, 59);
            label2.TabIndex = 2;
            label2.Text = "PRODUCTOS:";
            // 
            // textCodigo
            // 
            textCodigo.BackColor = Color.LightGreen;
            textCodigo.Location = new Point(130, 85);
            textCodigo.Name = "textCodigo";
            textCodigo.Size = new Size(151, 27);
            textCodigo.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 87);
            label1.Name = "label1";
            label1.Size = new Size(112, 25);
            label1.TabIndex = 4;
            label1.Text = "CÓDIGO:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 138);
            label3.Name = "label3";
            label3.Size = new Size(118, 25);
            label3.TabIndex = 6;
            label3.Text = "NOMBRE:";
            // 
            // textNombre
            // 
            textNombre.BackColor = Color.LightGreen;
            textNombre.Location = new Point(130, 136);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(151, 27);
            textNombre.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 239);
            label4.Name = "label4";
            label4.Size = new Size(107, 25);
            label4.TabIndex = 8;
            label4.Text = "PRECIO:";
            // 
            // textPrecio
            // 
            textPrecio.BackColor = Color.LightGreen;
            textPrecio.Location = new Point(130, 237);
            textPrecio.Name = "textPrecio";
            textPrecio.Size = new Size(151, 27);
            textPrecio.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 188);
            label5.Name = "label5";
            label5.Size = new Size(142, 25);
            label5.TabIndex = 10;
            label5.Text = "CANTIDAD:";
            // 
            // textCantidad
            // 
            textCantidad.BackColor = Color.LightGreen;
            textCantidad.Location = new Point(156, 186);
            textCantidad.Name = "textCantidad";
            textCantidad.Size = new Size(125, 27);
            textCantidad.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 291);
            label6.Name = "label6";
            label6.Size = new Size(114, 25);
            label6.TabIndex = 12;
            label6.Text = "MINIMO:";
            // 
            // textMinimo
            // 
            textMinimo.BackColor = Color.LightGreen;
            textMinimo.Location = new Point(130, 289);
            textMinimo.Name = "textMinimo";
            textMinimo.Size = new Size(151, 27);
            textMinimo.TabIndex = 11;
            // 
            // comboCategoria
            // 
            comboCategoria.BackColor = Color.LightGreen;
            comboCategoria.FormattingEnabled = true;
            comboCategoria.Location = new Point(522, 84);
            comboCategoria.Name = "comboCategoria";
            comboCategoria.Size = new Size(207, 28);
            comboCategoria.TabIndex = 13;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.LightGreen;
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(417, 279);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(135, 37);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(362, 87);
            label7.Name = "label7";
            label7.Size = new Size(154, 25);
            label7.TabIndex = 15;
            label7.Text = "CATEGORÍA:";
            // 
            // btnVender
            // 
            btnVender.BackColor = Color.LightGreen;
            btnVender.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVender.Location = new Point(594, 279);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(135, 37);
            btnVender.TabIndex = 16;
            btnVender.Text = "VENDER";
            btnVender.UseVisualStyleBackColor = false;
            btnVender.Click += btnVender_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(764, 350);
            Controls.Add(btnVender);
            Controls.Add(label7);
            Controls.Add(btnGuardar);
            Controls.Add(comboCategoria);
            Controls.Add(label6);
            Controls.Add(textMinimo);
            Controls.Add(label5);
            Controls.Add(textCantidad);
            Controls.Add(label4);
            Controls.Add(textPrecio);
            Controls.Add(label3);
            Controls.Add(textNombre);
            Controls.Add(label1);
            Controls.Add(textCodigo);
            Controls.Add(label2);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox textCodigo;
        private Label label1;
        private Label label3;
        private TextBox textNombre;
        private Label label4;
        private TextBox textPrecio;
        private Label label5;
        private TextBox textCantidad;
        private Label label6;
        private TextBox textMinimo;
        private ComboBox comboCategoria;
        private Button btnGuardar;
        private Label label7;
        private Button btnVender;
    }
}