namespace Diez.OCHO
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
            label3 = new Label();
            label4 = new Label();
            listPlatillos = new ListBox();
            btnGuardarPlatillo = new Button();
            textNombre = new TextBox();
            textPrecio = new TextBox();
            textTiempo = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tw Cen MT", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(217, 50);
            label1.TabIndex = 0;
            label1.Text = "PLATILLOS:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tw Cen MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(419, 79);
            label2.Name = "label2";
            label2.Size = new Size(102, 27);
            label2.TabIndex = 1;
            label2.Text = "NOMBRE:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tw Cen MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(419, 122);
            label3.Name = "label3";
            label3.Size = new Size(88, 27);
            label3.TabIndex = 2;
            label3.Text = "PRECIO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tw Cen MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(419, 165);
            label4.Name = "label4";
            label4.Size = new Size(264, 27);
            label4.TabIndex = 3;
            label4.Text = "TIEMPO DE PREPARACIÓN:";
            // 
            // listPlatillos
            // 
            listPlatillos.BackColor = Color.WhiteSmoke;
            listPlatillos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listPlatillos.FormattingEnabled = true;
            listPlatillos.ItemHeight = 28;
            listPlatillos.Location = new Point(12, 74);
            listPlatillos.Name = "listPlatillos";
            listPlatillos.Size = new Size(401, 284);
            listPlatillos.TabIndex = 4;
            // 
            // btnGuardarPlatillo
            // 
            btnGuardarPlatillo.BackColor = Color.WhiteSmoke;
            btnGuardarPlatillo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardarPlatillo.Location = new Point(680, 324);
            btnGuardarPlatillo.Name = "btnGuardarPlatillo";
            btnGuardarPlatillo.Size = new Size(134, 34);
            btnGuardarPlatillo.TabIndex = 5;
            btnGuardarPlatillo.Text = "GUARDAR";
            btnGuardarPlatillo.UseVisualStyleBackColor = false;
            btnGuardarPlatillo.Click += btnGuardarPlatillo_Click;
            // 
            // textNombre
            // 
            textNombre.BackColor = Color.WhiteSmoke;
            textNombre.Location = new Point(527, 79);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(287, 27);
            textNombre.TabIndex = 6;
            // 
            // textPrecio
            // 
            textPrecio.BackColor = Color.WhiteSmoke;
            textPrecio.Location = new Point(513, 122);
            textPrecio.Name = "textPrecio";
            textPrecio.Size = new Size(301, 27);
            textPrecio.TabIndex = 7;
            // 
            // textTiempo
            // 
            textTiempo.BackColor = Color.WhiteSmoke;
            textTiempo.Location = new Point(680, 165);
            textTiempo.Name = "textTiempo";
            textTiempo.Size = new Size(134, 27);
            textTiempo.TabIndex = 8;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 128);
            ClientSize = new Size(855, 378);
            Controls.Add(textTiempo);
            Controls.Add(textPrecio);
            Controls.Add(textNombre);
            Controls.Add(btnGuardarPlatillo);
            Controls.Add(listPlatillos);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ListBox listPlatillos;
        private Button btnGuardarPlatillo;
        private TextBox textNombre;
        private TextBox textPrecio;
        private TextBox textTiempo;
    }
}