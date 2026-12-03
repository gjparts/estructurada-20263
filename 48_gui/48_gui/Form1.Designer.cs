namespace _48_gui
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            cajaA = new TextBox();
            cajaB = new TextBox();
            label2 = new Label();
            cajaC = new TextBox();
            label3 = new Label();
            cajaD = new TextBox();
            label4 = new Label();
            Resultado = new TextBox();
            label5 = new Label();
            Errores = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 15);
            label1.Name = "label1";
            label1.Size = new Size(43, 45);
            label1.TabIndex = 0;
            label1.Text = "a:";
            label1.Click += label1_Click;
            // 
            // cajaA
            // 
            cajaA.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cajaA.Location = new Point(58, 12);
            cajaA.Name = "cajaA";
            cajaA.Size = new Size(347, 50);
            cajaA.TabIndex = 1;
            cajaA.Text = "0.00";
            cajaA.TextAlign = HorizontalAlignment.Right;
            cajaA.TextChanged += cajaA_TextChanged;
            // 
            // cajaB
            // 
            cajaB.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cajaB.Location = new Point(58, 68);
            cajaB.Name = "cajaB";
            cajaB.Size = new Size(347, 50);
            cajaB.TabIndex = 3;
            cajaB.Text = "0.00";
            cajaB.TextAlign = HorizontalAlignment.Right;
            cajaB.TextChanged += cajaB_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(9, 71);
            label2.Name = "label2";
            label2.Size = new Size(46, 45);
            label2.TabIndex = 2;
            label2.Text = "b:";
            // 
            // cajaC
            // 
            cajaC.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cajaC.Location = new Point(58, 124);
            cajaC.Name = "cajaC";
            cajaC.Size = new Size(347, 50);
            cajaC.TabIndex = 5;
            cajaC.Text = "0.00";
            cajaC.TextAlign = HorizontalAlignment.Right;
            cajaC.TextChanged += cajaC_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(9, 127);
            label3.Name = "label3";
            label3.Size = new Size(42, 45);
            label3.TabIndex = 4;
            label3.Text = "c:";
            // 
            // cajaD
            // 
            cajaD.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cajaD.Location = new Point(58, 180);
            cajaD.Name = "cajaD";
            cajaD.Size = new Size(347, 50);
            cajaD.TabIndex = 7;
            cajaD.Text = "0.00";
            cajaD.TextAlign = HorizontalAlignment.Right;
            cajaD.TextChanged += cajaD_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(9, 183);
            label4.Name = "label4";
            label4.Size = new Size(46, 45);
            label4.TabIndex = 6;
            label4.Text = "d:";
            // 
            // Resultado
            // 
            Resultado.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Resultado.Location = new Point(182, 236);
            Resultado.Name = "Resultado";
            Resultado.ReadOnly = true;
            Resultado.Size = new Size(223, 50);
            Resultado.TabIndex = 9;
            Resultado.Text = "0.00";
            Resultado.TextAlign = HorizontalAlignment.Right;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(9, 239);
            label5.Name = "label5";
            label5.Size = new Size(167, 45);
            label5.TabIndex = 8;
            label5.Text = "Resultado:";
            // 
            // Errores
            // 
            Errores.AutoSize = true;
            Errores.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Errores.ForeColor = Color.Red;
            Errores.Location = new Point(12, 302);
            Errores.Name = "Errores";
            Errores.Size = new Size(226, 32);
            Errores.TabIndex = 10;
            Errores.Text = "Aqui van los errores";
            Errores.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 348);
            Controls.Add(Errores);
            Controls.Add(Resultado);
            Controls.Add(label5);
            Controls.Add(cajaD);
            Controls.Add(label4);
            Controls.Add(cajaC);
            Controls.Add(label3);
            Controls.Add(cajaB);
            Controls.Add(label2);
            Controls.Add(cajaA);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "20012002049 - Gerardo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox cajaA;
        private TextBox cajaB;
        private Label label2;
        private TextBox cajaC;
        private Label label3;
        private TextBox cajaD;
        private Label label4;
        private TextBox Resultado;
        private Label label5;
        private Label Errores;
    }
}
