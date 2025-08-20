namespace TrabajoPractico
{
    partial class Ejercicio_5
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
            this.Cerrar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.notasA = new System.Windows.Forms.ListBox();
            this.cargaA = new System.Windows.Forms.Button();
            this.notA = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.notB = new System.Windows.Forms.TextBox();
            this.cargaB = new System.Windows.Forms.Button();
            this.notasB = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.prom = new System.Windows.Forms.TextBox();
            this.promNot = new System.Windows.Forms.Button();
            this.Reset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Cerrar
            // 
            this.Cerrar.Location = new System.Drawing.Point(12, 415);
            this.Cerrar.Name = "Cerrar";
            this.Cerrar.Size = new System.Drawing.Size(75, 23);
            this.Cerrar.TabIndex = 0;
            this.Cerrar.Text = "Cerrar";
            this.Cerrar.UseVisualStyleBackColor = true;
            this.Cerrar.Click += new System.EventHandler(this.Cerrar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Comision A";
            // 
            // notasA
            // 
            this.notasA.FormattingEnabled = true;
            this.notasA.Location = new System.Drawing.Point(31, 78);
            this.notasA.Name = "notasA";
            this.notasA.Size = new System.Drawing.Size(335, 212);
            this.notasA.TabIndex = 2;
            this.notasA.SelectedIndexChanged += new System.EventHandler(this.notasA_SelectedIndexChanged);
            // 
            // cargaA
            // 
            this.cargaA.Location = new System.Drawing.Point(291, 49);
            this.cargaA.Name = "cargaA";
            this.cargaA.Size = new System.Drawing.Size(75, 23);
            this.cargaA.TabIndex = 3;
            this.cargaA.Text = "Enviar";
            this.cargaA.UseVisualStyleBackColor = true;
            this.cargaA.Click += new System.EventHandler(this.cargaA_Click);
            // 
            // notA
            // 
            this.notA.Location = new System.Drawing.Point(185, 52);
            this.notA.Name = "notA";
            this.notA.Size = new System.Drawing.Size(100, 20);
            this.notA.TabIndex = 4;
            this.notA.TextChanged += new System.EventHandler(this.notA_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Ingrese nota del primer parcial:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(402, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Comision B";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(402, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Ingrese nota del primer parcial:";
            // 
            // notB
            // 
            this.notB.Location = new System.Drawing.Point(559, 52);
            this.notB.Name = "notB";
            this.notB.Size = new System.Drawing.Size(100, 20);
            this.notB.TabIndex = 6;
            this.notB.TextChanged += new System.EventHandler(this.notB_TextChanged);
            // 
            // cargaB
            // 
            this.cargaB.Location = new System.Drawing.Point(665, 50);
            this.cargaB.Name = "cargaB";
            this.cargaB.Size = new System.Drawing.Size(75, 23);
            this.cargaB.TabIndex = 7;
            this.cargaB.Text = "Enviar";
            this.cargaB.UseVisualStyleBackColor = true;
            this.cargaB.Click += new System.EventHandler(this.cargaB_Click);
            // 
            // notasB
            // 
            this.notasB.FormattingEnabled = true;
            this.notasB.Location = new System.Drawing.Point(405, 78);
            this.notasB.Name = "notasB";
            this.notasB.Size = new System.Drawing.Size(335, 212);
            this.notasB.TabIndex = 8;
            this.notasB.SelectedIndexChanged += new System.EventHandler(this.notasB_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(237, 339);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(175, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "La comision con mejor promedio es:";
            // 
            // prom
            // 
            this.prom.Location = new System.Drawing.Point(418, 336);
            this.prom.Name = "prom";
            this.prom.ReadOnly = true;
            this.prom.Size = new System.Drawing.Size(32, 20);
            this.prom.TabIndex = 10;
            this.prom.TextChanged += new System.EventHandler(this.prom_TextChanged);
            // 
            // promNot
            // 
            this.promNot.Location = new System.Drawing.Point(478, 334);
            this.promNot.Name = "promNot";
            this.promNot.Size = new System.Drawing.Size(75, 23);
            this.promNot.TabIndex = 11;
            this.promNot.Text = "Mostrar";
            this.promNot.UseVisualStyleBackColor = true;
            this.promNot.Click += new System.EventHandler(this.promNot_Click);
            // 
            // Reset
            // 
            this.Reset.Location = new System.Drawing.Point(713, 415);
            this.Reset.Name = "Reset";
            this.Reset.Size = new System.Drawing.Size(75, 23);
            this.Reset.TabIndex = 12;
            this.Reset.Text = "Resetear";
            this.Reset.UseVisualStyleBackColor = true;
            this.Reset.Click += new System.EventHandler(this.Reset_Click);
            // 
            // Ejercicio_5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Reset);
            this.Controls.Add(this.promNot);
            this.Controls.Add(this.prom);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.notasB);
            this.Controls.Add(this.cargaB);
            this.Controls.Add(this.notB);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.notA);
            this.Controls.Add(this.cargaA);
            this.Controls.Add(this.notasA);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Cerrar);
            this.Name = "Ejercicio_5";
            this.Text = "Ejercicio_5";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Cerrar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox notasA;
        private System.Windows.Forms.Button cargaA;
        private System.Windows.Forms.TextBox notA;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox notB;
        private System.Windows.Forms.Button cargaB;
        private System.Windows.Forms.ListBox notasB;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox prom;
        private System.Windows.Forms.Button promNot;
        private System.Windows.Forms.Button Reset;
    }
}