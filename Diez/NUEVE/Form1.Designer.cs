namespace Diez.NUEVE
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
            listFunciones = new ListBox();
            label2 = new Label();
            comboAsientos = new ComboBox();
            btnComprar = new Button();
            btnFunciones = new Button();
            lblOcupados = new Label();
            lblLibres = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Magneto", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(209, 41);
            label1.TabIndex = 1;
            label1.Text = "“CinePlus”";
            // 
            // listFunciones
            // 
            listFunciones.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listFunciones.FormattingEnabled = true;
            listFunciones.ItemHeight = 31;
            listFunciones.Location = new Point(12, 68);
            listFunciones.Name = "listFunciones";
            listFunciones.Size = new Size(419, 345);
            listFunciones.TabIndex = 2;
            listFunciones.SelectedIndexChanged += listFunciones_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(452, 80);
            label2.Name = "label2";
            label2.Size = new Size(88, 28);
            label2.TabIndex = 3;
            label2.Text = "Asientos:";
            // 
            // comboAsientos
            // 
            comboAsientos.FormattingEnabled = true;
            comboAsientos.Location = new Point(546, 80);
            comboAsientos.Name = "comboAsientos";
            comboAsientos.Size = new Size(151, 28);
            comboAsientos.TabIndex = 4;
            // 
            // btnComprar
            // 
            btnComprar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnComprar.Location = new Point(499, 184);
            btnComprar.Name = "btnComprar";
            btnComprar.Size = new Size(154, 42);
            btnComprar.TabIndex = 11;
            btnComprar.Text = "COMPRAR";
            btnComprar.UseVisualStyleBackColor = true;
            btnComprar.Click += btnComprar_Click;
            // 
            // btnFunciones
            // 
            btnFunciones.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFunciones.Location = new Point(592, 329);
            btnFunciones.Name = "btnFunciones";
            btnFunciones.Size = new Size(154, 42);
            btnFunciones.TabIndex = 12;
            btnFunciones.Text = "FUNCIONES";
            btnFunciones.UseVisualStyleBackColor = true;
            btnFunciones.Click += btnFunciones_Click;
            // 
            // lblOcupados
            // 
            lblOcupados.AutoSize = true;
            lblOcupados.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblOcupados.Location = new Point(452, 129);
            lblOcupados.Name = "lblOcupados";
            lblOcupados.Size = new Size(118, 28);
            lblOcupados.TabIndex = 13;
            lblOcupados.Text = "OCUPADOS";
            lblOcupados.Click += lblOcupados_Click;
            // 
            // lblLibres
            // 
            lblLibres.AutoSize = true;
            lblLibres.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLibres.Location = new Point(628, 129);
            lblLibres.Name = "lblLibres";
            lblLibres.Size = new Size(69, 28);
            lblLibres.TabIndex = 14;
            lblLibres.Text = "LIBRES";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(592, 389);
            button1.Name = "button1";
            button1.Size = new Size(154, 42);
            button1.TabIndex = 15;
            button1.Text = "SALIR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(758, 443);
            Controls.Add(button1);
            Controls.Add(lblLibres);
            Controls.Add(lblOcupados);
            Controls.Add(btnFunciones);
            Controls.Add(btnComprar);
            Controls.Add(comboAsientos);
            Controls.Add(label2);
            Controls.Add(listFunciones);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox listFunciones;
        private Label label2;
        private ComboBox comboAsientos;
        private Button btnComprar;
        private Button btnFunciones;
        private Label lblOcupados;
        private Label lblLibres;
        private Button button1;
    }
}