namespace Trabajo_Practico_WinForms
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.Ej1 = new System.Windows.Forms.RadioButton();
            this.Ej2 = new System.Windows.Forms.RadioButton();
            this.Ej3 = new System.Windows.Forms.RadioButton();
            this.Ej4 = new System.Windows.Forms.RadioButton();
            this.Ej5 = new System.Windows.Forms.RadioButton();
            this.Abrir = new System.Windows.Forms.Button();
            this.Cerrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(155, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "TRABAJO PRACTICO 1";
            // 
            // Ej1
            // 
            this.Ej1.AutoSize = true;
            this.Ej1.Location = new System.Drawing.Point(177, 87);
            this.Ej1.Name = "Ej1";
            this.Ej1.Size = new System.Drawing.Size(74, 17);
            this.Ej1.TabIndex = 1;
            this.Ej1.TabStop = true;
            this.Ej1.Text = "Ejercicio 1";
            this.Ej1.UseVisualStyleBackColor = true;
            this.Ej1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // Ej2
            // 
            this.Ej2.AutoSize = true;
            this.Ej2.Location = new System.Drawing.Point(177, 110);
            this.Ej2.Name = "Ej2";
            this.Ej2.Size = new System.Drawing.Size(74, 17);
            this.Ej2.TabIndex = 2;
            this.Ej2.TabStop = true;
            this.Ej2.Text = "Ejercicio 2";
            this.Ej2.UseVisualStyleBackColor = true;
            this.Ej2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // Ej3
            // 
            this.Ej3.AutoSize = true;
            this.Ej3.Location = new System.Drawing.Point(177, 133);
            this.Ej3.Name = "Ej3";
            this.Ej3.Size = new System.Drawing.Size(74, 17);
            this.Ej3.TabIndex = 3;
            this.Ej3.TabStop = true;
            this.Ej3.Text = "Ejercicio 3";
            this.Ej3.UseVisualStyleBackColor = true;
            // 
            // Ej4
            // 
            this.Ej4.AutoSize = true;
            this.Ej4.Location = new System.Drawing.Point(177, 156);
            this.Ej4.Name = "Ej4";
            this.Ej4.Size = new System.Drawing.Size(74, 17);
            this.Ej4.TabIndex = 4;
            this.Ej4.TabStop = true;
            this.Ej4.Text = "Ejercicio 4";
            this.Ej4.UseVisualStyleBackColor = true;
            // 
            // Ej5
            // 
            this.Ej5.AutoSize = true;
            this.Ej5.Location = new System.Drawing.Point(177, 179);
            this.Ej5.Name = "Ej5";
            this.Ej5.Size = new System.Drawing.Size(74, 17);
            this.Ej5.TabIndex = 5;
            this.Ej5.TabStop = true;
            this.Ej5.Text = "Ejercicio 5";
            this.Ej5.UseVisualStyleBackColor = true;
            // 
            // Abrir
            // 
            this.Abrir.Location = new System.Drawing.Point(340, 270);
            this.Abrir.Name = "Abrir";
            this.Abrir.Size = new System.Drawing.Size(75, 23);
            this.Abrir.TabIndex = 7;
            this.Abrir.Text = "Abrir";
            this.Abrir.UseVisualStyleBackColor = true;
            // 
            // Cerrar
            // 
            this.Cerrar.Location = new System.Drawing.Point(12, 270);
            this.Cerrar.Name = "Cerrar";
            this.Cerrar.Size = new System.Drawing.Size(75, 23);
            this.Cerrar.TabIndex = 8;
            this.Cerrar.Text = "Cerrar";
            this.Cerrar.UseVisualStyleBackColor = true;
            this.Cerrar.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(427, 305);
            this.Controls.Add(this.Cerrar);
            this.Controls.Add(this.Abrir);
            this.Controls.Add(this.Ej5);
            this.Controls.Add(this.Ej4);
            this.Controls.Add(this.Ej3);
            this.Controls.Add(this.Ej2);
            this.Controls.Add(this.Ej1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Trabajo Practico";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton Ej1;
        private System.Windows.Forms.RadioButton Ej2;
        private System.Windows.Forms.RadioButton Ej3;
        private System.Windows.Forms.RadioButton Ej4;
        private System.Windows.Forms.RadioButton Ej5;
        private System.Windows.Forms.Button Abrir;
        private System.Windows.Forms.Button Cerrar;
    }
}

