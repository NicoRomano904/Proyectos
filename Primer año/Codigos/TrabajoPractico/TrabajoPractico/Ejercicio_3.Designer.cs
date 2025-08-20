namespace TrabajoPractico
{
    partial class Ejercicio_3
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.not1 = new System.Windows.Forms.TextBox();
            this.not2 = new System.Windows.Forms.TextBox();
            this.not3 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.prom = new System.Windows.Forms.TextBox();
            this.cond = new System.Windows.Forms.TextBox();
            this.calc = new System.Windows.Forms.Button();
            this.Cerrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(105, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nota 1:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(105, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Nota 2:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(105, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Nota 3:";
            // 
            // not1
            // 
            this.not1.Location = new System.Drawing.Point(153, 35);
            this.not1.Name = "not1";
            this.not1.Size = new System.Drawing.Size(100, 20);
            this.not1.TabIndex = 1;
            this.not1.TextChanged += new System.EventHandler(this.not1_TextChanged);
            // 
            // not2
            // 
            this.not2.Location = new System.Drawing.Point(153, 65);
            this.not2.Name = "not2";
            this.not2.Size = new System.Drawing.Size(100, 20);
            this.not2.TabIndex = 2;
            this.not2.TextChanged += new System.EventHandler(this.not2_TextChanged);
            // 
            // not3
            // 
            this.not3.Location = new System.Drawing.Point(153, 95);
            this.not3.Name = "not3";
            this.not3.Size = new System.Drawing.Size(100, 20);
            this.not3.TabIndex = 3;
            this.not3.TextChanged += new System.EventHandler(this.not3_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(80, 172);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Promedio:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(270, 172);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Condicion:";
            // 
            // prom
            // 
            this.prom.Location = new System.Drawing.Point(58, 188);
            this.prom.Name = "prom";
            this.prom.ReadOnly = true;
            this.prom.Size = new System.Drawing.Size(100, 20);
            this.prom.TabIndex = 6;
            // 
            // cond
            // 
            this.cond.Location = new System.Drawing.Point(246, 188);
            this.cond.Name = "cond";
            this.cond.ReadOnly = true;
            this.cond.Size = new System.Drawing.Size(100, 20);
            this.cond.TabIndex = 7;
            // 
            // calc
            // 
            this.calc.Location = new System.Drawing.Point(165, 135);
            this.calc.Name = "calc";
            this.calc.Size = new System.Drawing.Size(75, 23);
            this.calc.TabIndex = 8;
            this.calc.Text = "Calcular";
            this.calc.UseVisualStyleBackColor = true;
            this.calc.Click += new System.EventHandler(this.calc_Click);
            // 
            // Cerrar
            // 
            this.Cerrar.Location = new System.Drawing.Point(12, 259);
            this.Cerrar.Name = "Cerrar";
            this.Cerrar.Size = new System.Drawing.Size(75, 23);
            this.Cerrar.TabIndex = 9;
            this.Cerrar.Text = "Cerrar";
            this.Cerrar.UseVisualStyleBackColor = true;
            this.Cerrar.Click += new System.EventHandler(this.Cerrar_Click);
            // 
            // Ejercicio_3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 294);
            this.Controls.Add(this.Cerrar);
            this.Controls.Add(this.calc);
            this.Controls.Add(this.cond);
            this.Controls.Add(this.prom);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.not3);
            this.Controls.Add(this.not2);
            this.Controls.Add(this.not1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Ejercicio_3";
            this.Text = "Ejercicio_3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox not1;
        private System.Windows.Forms.TextBox not2;
        private System.Windows.Forms.TextBox not3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox prom;
        private System.Windows.Forms.TextBox cond;
        private System.Windows.Forms.Button calc;
        private System.Windows.Forms.Button Cerrar;
    }
}