namespace Diez.UNO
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
            labplaca = new Label();
            labcolor = new Label();
            labmodelo = new Label();
            labhorae = new Label();
            textPlaca = new TextBox();
            textColor = new TextBox();
            textModelo = new TextBox();
            btnGuardar = new Button();
            dtpHoraEntrada = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tempus Sans ITC", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(245, 29);
            label1.Name = "label1";
            label1.Size = new Size(287, 53);
            label1.TabIndex = 1;
            label1.Text = "Datos del auto:";
            // 
            // labplaca
            // 
            labplaca.AutoSize = true;
            labplaca.Font = new Font("SimSun", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labplaca.Location = new Point(33, 118);
            labplaca.Name = "labplaca";
            labplaca.Size = new Size(125, 30);
            labplaca.TabIndex = 2;
            labplaca.Text = "PLACA: ";
            // 
            // labcolor
            // 
            labcolor.AutoSize = true;
            labcolor.Font = new Font("SimSun", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labcolor.Location = new Point(33, 184);
            labcolor.Name = "labcolor";
            labcolor.Size = new Size(109, 30);
            labcolor.TabIndex = 3;
            labcolor.Text = "COLOR:";
            // 
            // labmodelo
            // 
            labmodelo.AutoSize = true;
            labmodelo.Font = new Font("SimSun", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labmodelo.Location = new Point(33, 247);
            labmodelo.Name = "labmodelo";
            labmodelo.Size = new Size(141, 30);
            labmodelo.TabIndex = 4;
            labmodelo.Text = "MODELO: ";
            // 
            // labhorae
            // 
            labhorae.AutoSize = true;
            labhorae.Font = new Font("SimSun", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labhorae.Location = new Point(33, 308);
            labhorae.Name = "labhorae";
            labhorae.Size = new Size(269, 30);
            labhorae.TabIndex = 5;
            labhorae.Text = "HORA DE ENTRADA:";
            // 
            // textPlaca
            // 
            textPlaca.BackColor = Color.DarkGray;
            textPlaca.Location = new Point(138, 121);
            textPlaca.Name = "textPlaca";
            textPlaca.Size = new Size(225, 27);
            textPlaca.TabIndex = 6;
            // 
            // textColor
            // 
            textColor.BackColor = Color.DarkGray;
            textColor.Location = new Point(138, 187);
            textColor.Name = "textColor";
            textColor.Size = new Size(225, 27);
            textColor.TabIndex = 7;
            // 
            // textModelo
            // 
            textModelo.BackColor = Color.DarkGray;
            textModelo.Location = new Point(157, 250);
            textModelo.Name = "textModelo";
            textModelo.Size = new Size(225, 27);
            textModelo.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.DarkSeaGreen;
            btnGuardar.Font = new Font("SimSun", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(584, 288);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(198, 50);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // dtpHoraEntrada
            // 
            dtpHoraEntrada.CalendarFont = new Font("SimSun", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpHoraEntrada.CalendarForeColor = SystemColors.ActiveCaption;
            dtpHoraEntrada.CalendarMonthBackground = Color.DarkSeaGreen;
            dtpHoraEntrada.Format = DateTimePickerFormat.Time;
            dtpHoraEntrada.Location = new Point(308, 308);
            dtpHoraEntrada.Name = "dtpHoraEntrada";
            dtpHoraEntrada.ShowUpDown = true;
            dtpHoraEntrada.Size = new Size(258, 27);
            dtpHoraEntrada.TabIndex = 12;
            dtpHoraEntrada.Value = new DateTime(2025, 10, 4, 0, 0, 0, 0);
            dtpHoraEntrada.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(794, 350);
            Controls.Add(dtpHoraEntrada);
            Controls.Add(btnGuardar);
            Controls.Add(textModelo);
            Controls.Add(textColor);
            Controls.Add(textPlaca);
            Controls.Add(labhorae);
            Controls.Add(labmodelo);
            Controls.Add(labcolor);
            Controls.Add(labplaca);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label labplaca;
        private Label labcolor;
        private Label labmodelo;
        private Label labhorae;
        private TextBox textPlaca;
        private TextBox textColor;
        private TextBox textModelo;
        private Button btnGuardar;
        private Button button1;
        private DateTimePicker dtpHoraEntrada;
    }
}