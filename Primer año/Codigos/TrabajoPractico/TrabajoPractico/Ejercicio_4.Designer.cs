namespace TrabajoPractico
{
    partial class Ejercicio_4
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
            this.button2 = new System.Windows.Forms.Button();
            this.nEmp = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.enviado = new System.Windows.Forms.Button();
            this.sueldos = new System.Windows.Forms.ListBox();
            this.mostrar_MID = new System.Windows.Forms.TextBox();
            this.mostrar_MAY = new System.Windows.Forms.TextBox();
            this.mostrar_Tot = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.mosMid = new System.Windows.Forms.Button();
            this.mosMay = new System.Windows.Forms.Button();
            this.impTot = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(12, 338);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 11;
            this.button2.Text = "Cerrar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // nEmp
            // 
            this.nEmp.Location = new System.Drawing.Point(194, 55);
            this.nEmp.Name = "nEmp";
            this.nEmp.Size = new System.Drawing.Size(100, 20);
            this.nEmp.TabIndex = 12;
            this.nEmp.TextChanged += new System.EventHandler(this.nEmp_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Ingrese sueldo del empleado:";
            // 
            // enviado
            // 
            this.enviado.Location = new System.Drawing.Point(310, 53);
            this.enviado.Name = "enviado";
            this.enviado.Size = new System.Drawing.Size(75, 23);
            this.enviado.TabIndex = 14;
            this.enviado.Text = "Enviar";
            this.enviado.UseVisualStyleBackColor = true;
            this.enviado.Click += new System.EventHandler(this.enviado_Click);
            // 
            // sueldos
            // 
            this.sueldos.FormattingEnabled = true;
            this.sueldos.Location = new System.Drawing.Point(46, 95);
            this.sueldos.Name = "sueldos";
            this.sueldos.Size = new System.Drawing.Size(339, 108);
            this.sueldos.TabIndex = 15;
            this.sueldos.SelectedIndexChanged += new System.EventHandler(this.sueldos_SelectedIndexChanged);
            // 
            // mostrar_MID
            // 
            this.mostrar_MID.Location = new System.Drawing.Point(194, 227);
            this.mostrar_MID.Name = "mostrar_MID";
            this.mostrar_MID.ReadOnly = true;
            this.mostrar_MID.Size = new System.Drawing.Size(100, 20);
            this.mostrar_MID.TabIndex = 16;
            this.mostrar_MID.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // mostrar_MAY
            // 
            this.mostrar_MAY.Location = new System.Drawing.Point(194, 256);
            this.mostrar_MAY.Name = "mostrar_MAY";
            this.mostrar_MAY.ReadOnly = true;
            this.mostrar_MAY.Size = new System.Drawing.Size(100, 20);
            this.mostrar_MAY.TabIndex = 17;
            this.mostrar_MAY.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // mostrar_Tot
            // 
            this.mostrar_Tot.Location = new System.Drawing.Point(194, 285);
            this.mostrar_Tot.Name = "mostrar_Tot";
            this.mostrar_Tot.ReadOnly = true;
            this.mostrar_Tot.Size = new System.Drawing.Size(100, 20);
            this.mostrar_Tot.TabIndex = 18;
            this.mostrar_Tot.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "Sueldos entre $100 y $300:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(78, 259);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 13);
            this.label3.TabIndex = 20;
            this.label3.Text = "Sueldo mayor a $300:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(51, 288);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "Importe total de la empresa:";
            // 
            // mosMid
            // 
            this.mosMid.Location = new System.Drawing.Point(310, 225);
            this.mosMid.Name = "mosMid";
            this.mosMid.Size = new System.Drawing.Size(75, 23);
            this.mosMid.TabIndex = 22;
            this.mosMid.Text = "Mostrar";
            this.mosMid.UseVisualStyleBackColor = true;
            this.mosMid.Click += new System.EventHandler(this.mosMid_Click);
            // 
            // mosMay
            // 
            this.mosMay.Location = new System.Drawing.Point(310, 254);
            this.mosMay.Name = "mosMay";
            this.mosMay.Size = new System.Drawing.Size(75, 23);
            this.mosMay.TabIndex = 23;
            this.mosMay.Text = "Mostrar";
            this.mosMay.UseVisualStyleBackColor = true;
            this.mosMay.Click += new System.EventHandler(this.mosMay_Click);
            // 
            // impTot
            // 
            this.impTot.Location = new System.Drawing.Point(310, 283);
            this.impTot.Name = "impTot";
            this.impTot.Size = new System.Drawing.Size(75, 23);
            this.impTot.TabIndex = 24;
            this.impTot.Text = "Mostrar";
            this.impTot.UseVisualStyleBackColor = true;
            this.impTot.Click += new System.EventHandler(this.impTot_Click);
            // 
            // Ejercicio_4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(417, 373);
            this.Controls.Add(this.impTot);
            this.Controls.Add(this.mosMay);
            this.Controls.Add(this.mosMid);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.mostrar_Tot);
            this.Controls.Add(this.mostrar_MAY);
            this.Controls.Add(this.mostrar_MID);
            this.Controls.Add(this.sueldos);
            this.Controls.Add(this.enviado);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nEmp);
            this.Controls.Add(this.button2);
            this.Name = "Ejercicio_4";
            this.Text = "l";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox nEmp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button enviado;
        private System.Windows.Forms.ListBox sueldos;
        private System.Windows.Forms.TextBox mostrar_MID;
        private System.Windows.Forms.TextBox mostrar_MAY;
        private System.Windows.Forms.TextBox mostrar_Tot;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button mosMid;
        private System.Windows.Forms.Button mosMay;
        private System.Windows.Forms.Button impTot;
    }
}