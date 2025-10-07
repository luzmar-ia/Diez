namespace Diez.DOS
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
            listBoxHabitaciones = new ListBox();
            btnNuevaReserva = new Button();
            btnCheckOut = new Button();
            btnCheckIn = new Button();
            label2 = new Label();
            btnCancelarReserva = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 28.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(111, 26);
            label1.Name = "label1";
            label1.Size = new Size(313, 56);
            label1.TabIndex = 0;
            label1.Text = "\"COSTA AZUL\"";
            // 
            // listBoxHabitaciones
            // 
            listBoxHabitaciones.BackColor = SystemColors.GradientActiveCaption;
            listBoxHabitaciones.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxHabitaciones.FormattingEnabled = true;
            listBoxHabitaciones.ItemHeight = 26;
            listBoxHabitaciones.Location = new Point(38, 116);
            listBoxHabitaciones.Name = "listBoxHabitaciones";
            listBoxHabitaciones.Size = new Size(823, 316);
            listBoxHabitaciones.TabIndex = 1;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.BackColor = SystemColors.GradientActiveCaption;
            btnNuevaReserva.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevaReserva.ForeColor = Color.MidnightBlue;
            btnNuevaReserva.Location = new Point(38, 479);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(169, 39);
            btnNuevaReserva.TabIndex = 2;
            btnNuevaReserva.Text = "RESERVA\r\n";
            btnNuevaReserva.UseVisualStyleBackColor = false;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnCheckOut
            // 
            btnCheckOut.BackColor = SystemColors.GradientActiveCaption;
            btnCheckOut.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckOut.ForeColor = Color.MidnightBlue;
            btnCheckOut.Location = new Point(692, 479);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(169, 39);
            btnCheckOut.TabIndex = 3;
            btnCheckOut.Text = "CHECK-OUT";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // btnCheckIn
            // 
            btnCheckIn.BackColor = SystemColors.GradientActiveCaption;
            btnCheckIn.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckIn.ForeColor = Color.MidnightBlue;
            btnCheckIn.Location = new Point(478, 479);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(169, 39);
            btnCheckIn.TabIndex = 4;
            btnCheckIn.Text = "CHECK-IN";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Monotype Corsiva", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(597, 9);
            label2.Name = "label2";
            label2.Size = new Size(264, 102);
            label2.TabIndex = 5;
            label2.Text = "- SENCILLA: $100.00\r\n- DOBLE: $200.00\r\n- SUITE: $300.00\r\n";
            label2.Click += label2_Click;
            // 
            // btnCancelarReserva
            // 
            btnCancelarReserva.BackColor = SystemColors.GradientActiveCaption;
            btnCancelarReserva.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelarReserva.ForeColor = Color.MidnightBlue;
            btnCancelarReserva.Location = new Point(261, 479);
            btnCancelarReserva.Name = "btnCancelarReserva";
            btnCancelarReserva.Size = new Size(169, 39);
            btnCancelarReserva.TabIndex = 6;
            btnCancelarReserva.Text = "CANCELAR";
            btnCancelarReserva.UseVisualStyleBackColor = false;
            btnCancelarReserva.Click += btnCancelarReserva_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkTurquoise;
            ClientSize = new Size(898, 543);
            Controls.Add(btnCancelarReserva);
            Controls.Add(label2);
            Controls.Add(btnCheckIn);
            Controls.Add(btnCheckOut);
            Controls.Add(btnNuevaReserva);
            Controls.Add(listBoxHabitaciones);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox listBoxHabitaciones;
        private Button btnNuevaReserva;
        private Button btnCheckOut;
        private Button btnCheckIn;
        private Label label2;
        private Button btnCancelarReserva;
    }
}