namespace Diez.DOS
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
            dtpInicio = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            dtpFin = new DateTimePicker();
            btnConfirmarReserva = new Button();
            btnCancelar = new Button();
            listBoxHabitacionesDisp = new ListBox();
            textCliente = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textEmail = new TextBox();
            textTelefono = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 28.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(346, 56);
            label1.TabIndex = 1;
            label1.Text = "RESERVACIÓN:";
            label1.Click += label1_Click;
            // 
            // dtpInicio
            // 
            dtpInicio.CalendarMonthBackground = Color.DarkTurquoise;
            dtpInicio.Location = new Point(15, 265);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(295, 27);
            dtpInicio.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Monotype Corsiva", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(15, 238);
            label2.Name = "label2";
            label2.Size = new Size(82, 24);
            label2.TabIndex = 4;
            label2.Text = "INICIO:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Monotype Corsiva", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(15, 307);
            label3.Name = "label3";
            label3.Size = new Size(53, 24);
            label3.TabIndex = 6;
            label3.Text = "FIN:";
            // 
            // dtpFin
            // 
            dtpFin.CalendarMonthBackground = Color.DarkTurquoise;
            dtpFin.Location = new Point(15, 334);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(295, 27);
            dtpFin.TabIndex = 5;
            // 
            // btnConfirmarReserva
            // 
            btnConfirmarReserva.BackColor = SystemColors.GradientActiveCaption;
            btnConfirmarReserva.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmarReserva.ForeColor = Color.MidnightBlue;
            btnConfirmarReserva.Location = new Point(68, 404);
            btnConfirmarReserva.Name = "btnConfirmarReserva";
            btnConfirmarReserva.Size = new Size(169, 39);
            btnConfirmarReserva.TabIndex = 7;
            btnConfirmarReserva.Text = "CONFIRMAR";
            btnConfirmarReserva.UseVisualStyleBackColor = false;
            btnConfirmarReserva.Click += btnConfirmarReserva_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.GradientActiveCaption;
            btnCancelar.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.MidnightBlue;
            btnCancelar.Location = new Point(68, 473);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(169, 39);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "SALIR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // listBoxHabitacionesDisp
            // 
            listBoxHabitacionesDisp.BackColor = SystemColors.GradientActiveCaption;
            listBoxHabitacionesDisp.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxHabitacionesDisp.FormattingEnabled = true;
            listBoxHabitacionesDisp.ItemHeight = 26;
            listBoxHabitacionesDisp.Location = new Point(316, 238);
            listBoxHabitacionesDisp.Name = "listBoxHabitacionesDisp";
            listBoxHabitacionesDisp.SelectionMode = SelectionMode.MultiExtended;
            listBoxHabitacionesDisp.Size = new Size(602, 316);
            listBoxHabitacionesDisp.TabIndex = 9;
            // 
            // textCliente
            // 
            textCliente.BackColor = Color.DarkTurquoise;
            textCliente.Location = new Point(122, 85);
            textCliente.Name = "textCliente";
            textCliente.Size = new Size(427, 27);
            textCliente.TabIndex = 10;
            textCliente.TextChanged += textCliente_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Monotype Corsiva", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(15, 88);
            label4.Name = "label4";
            label4.Size = new Size(101, 24);
            label4.TabIndex = 11;
            label4.Text = "NOMBRE:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Monotype Corsiva", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.MidnightBlue;
            label5.Location = new Point(15, 127);
            label5.Name = "label5";
            label5.Size = new Size(82, 24);
            label5.TabIndex = 12;
            label5.Text = "EMAIL:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Monotype Corsiva", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.MidnightBlue;
            label6.Location = new Point(15, 165);
            label6.Name = "label6";
            label6.Size = new Size(120, 24);
            label6.TabIndex = 13;
            label6.Text = "TELEFONO:";
            // 
            // textEmail
            // 
            textEmail.BackColor = Color.DarkTurquoise;
            textEmail.Location = new Point(103, 126);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(427, 27);
            textEmail.TabIndex = 14;
            // 
            // textTelefono
            // 
            textTelefono.BackColor = Color.DarkTurquoise;
            textTelefono.Location = new Point(141, 162);
            textTelefono.Name = "textTelefono";
            textTelefono.Size = new Size(427, 27);
            textTelefono.TabIndex = 15;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkTurquoise;
            ClientSize = new Size(960, 566);
            Controls.Add(textTelefono);
            Controls.Add(textEmail);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textCliente);
            Controls.Add(listBoxHabitacionesDisp);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmarReserva);
            Controls.Add(label3);
            Controls.Add(dtpFin);
            Controls.Add(label2);
            Controls.Add(dtpInicio);
            Controls.Add(label1);
            Name = "Form2";
            Text = " ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpInicio;
        private Label label2;
        private Label label3;
        private DateTimePicker dtpFin;
        private Button btnConfirmarReserva;
        private Button btnCancelar;
        private ListBox listBoxHabitacionesDisp;
        private TextBox textCliente;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textEmail;
        private TextBox textTelefono;
    }
}