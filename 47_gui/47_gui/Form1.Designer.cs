namespace _47_gui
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
            cajaX = new TextBox();
            cajaY = new TextBox();
            label2 = new Label();
            cajaZ = new TextBox();
            label3 = new Label();
            Resultado = new TextBox();
            label4 = new Label();
            Calcular = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(42, 45);
            label1.TabIndex = 0;
            label1.Text = "x:";
            // 
            // cajaX
            // 
            cajaX.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cajaX.Location = new Point(60, 12);
            cajaX.Name = "cajaX";
            cajaX.Size = new Size(261, 50);
            cajaX.TabIndex = 1;
            cajaX.Text = "0.00";
            cajaX.TextAlign = HorizontalAlignment.Right;
            // 
            // cajaY
            // 
            cajaY.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cajaY.Location = new Point(60, 68);
            cajaY.Name = "cajaY";
            cajaY.Size = new Size(261, 50);
            cajaY.TabIndex = 3;
            cajaY.Text = "0.00";
            cajaY.TextAlign = HorizontalAlignment.Right;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(42, 45);
            label2.TabIndex = 2;
            label2.Text = "y:";
            // 
            // cajaZ
            // 
            cajaZ.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cajaZ.Location = new Point(60, 124);
            cajaZ.Name = "cajaZ";
            cajaZ.Size = new Size(261, 50);
            cajaZ.TabIndex = 5;
            cajaZ.Text = "0.00";
            cajaZ.TextAlign = HorizontalAlignment.Right;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 127);
            label3.Name = "label3";
            label3.Size = new Size(41, 45);
            label3.TabIndex = 4;
            label3.Text = "z:";
            // 
            // Resultado
            // 
            Resultado.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Resultado.Location = new Point(173, 180);
            Resultado.Name = "Resultado";
            Resultado.ReadOnly = true;
            Resultado.Size = new Size(148, 50);
            Resultado.TabIndex = 7;
            Resultado.Text = "0.00";
            Resultado.TextAlign = HorizontalAlignment.Right;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 183);
            label4.Name = "label4";
            label4.Size = new Size(167, 45);
            label4.TabIndex = 6;
            label4.Text = "Resultado:";
            // 
            // Calcular
            // 
            Calcular.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Calcular.Location = new Point(12, 241);
            Calcular.Name = "Calcular";
            Calcular.Size = new Size(309, 54);
            Calcular.TabIndex = 8;
            Calcular.Text = "Calcular";
            Calcular.UseVisualStyleBackColor = true;
            Calcular.Click += Calcular_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(331, 307);
            Controls.Add(Calcular);
            Controls.Add(Resultado);
            Controls.Add(label4);
            Controls.Add(cajaZ);
            Controls.Add(label3);
            Controls.Add(cajaY);
            Controls.Add(label2);
            Controls.Add(cajaX);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerardo - 20012002049";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox cajaX;
        private TextBox cajaY;
        private Label label2;
        private TextBox cajaZ;
        private Label label3;
        private TextBox Resultado;
        private Label label4;
        private Button Calcular;
    }
}
