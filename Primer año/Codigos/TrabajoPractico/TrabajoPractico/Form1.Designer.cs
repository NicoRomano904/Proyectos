namespace TrabajoPractico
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
            this.Titulo = new System.Windows.Forms.Label();
            this.Salir = new System.Windows.Forms.Button();
            this.Ej1 = new System.Windows.Forms.Button();
            this.Ej2 = new System.Windows.Forms.Button();
            this.Ej3 = new System.Windows.Forms.Button();
            this.Ej4 = new System.Windows.Forms.Button();
            this.Ej5 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Location = new System.Drawing.Point(170, 57);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(85, 13);
            this.Titulo.TabIndex = 0;
            this.Titulo.Text = "Trabajo Practico";
            // 
            // Salir
            // 
            this.Salir.Location = new System.Drawing.Point(340, 258);
            this.Salir.Name = "Salir";
            this.Salir.Size = new System.Drawing.Size(75, 23);
            this.Salir.TabIndex = 1;
            this.Salir.Text = "Salir";
            this.Salir.UseVisualStyleBackColor = true;
            this.Salir.Click += new System.EventHandler(this.Salir_Click);
            // 
            // Ej1
            // 
            this.Ej1.Location = new System.Drawing.Point(173, 93);
            this.Ej1.Name = "Ej1";
            this.Ej1.Size = new System.Drawing.Size(82, 23);
            this.Ej1.TabIndex = 2;
            this.Ej1.Text = "Ejercicio 1";
            this.Ej1.UseVisualStyleBackColor = true;
            this.Ej1.Click += new System.EventHandler(this.Ej1_Click);
            // 
            // Ej2
            // 
            this.Ej2.Location = new System.Drawing.Point(173, 122);
            this.Ej2.Name = "Ej2";
            this.Ej2.Size = new System.Drawing.Size(82, 23);
            this.Ej2.TabIndex = 3;
            this.Ej2.Text = "Ejercicio 2";
            this.Ej2.UseVisualStyleBackColor = true;
            this.Ej2.Click += new System.EventHandler(this.Ej2_Click);
            // 
            // Ej3
            // 
            this.Ej3.Location = new System.Drawing.Point(173, 151);
            this.Ej3.Name = "Ej3";
            this.Ej3.Size = new System.Drawing.Size(82, 23);
            this.Ej3.TabIndex = 4;
            this.Ej3.Text = "Ejercicio 3";
            this.Ej3.UseVisualStyleBackColor = true;
            this.Ej3.Click += new System.EventHandler(this.Ej3_Click);
            // 
            // Ej4
            // 
            this.Ej4.Location = new System.Drawing.Point(173, 180);
            this.Ej4.Name = "Ej4";
            this.Ej4.Size = new System.Drawing.Size(82, 23);
            this.Ej4.TabIndex = 5;
            this.Ej4.Text = "Ejercicio 4";
            this.Ej4.UseVisualStyleBackColor = true;
            this.Ej4.Click += new System.EventHandler(this.Ej4_Click);
            // 
            // Ej5
            // 
            this.Ej5.Location = new System.Drawing.Point(173, 209);
            this.Ej5.Name = "Ej5";
            this.Ej5.Size = new System.Drawing.Size(82, 23);
            this.Ej5.TabIndex = 6;
            this.Ej5.Text = "Ejercicio 5";
            this.Ej5.UseVisualStyleBackColor = true;
            this.Ej5.Click += new System.EventHandler(this.Ej5_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(427, 293);
            this.Controls.Add(this.Ej5);
            this.Controls.Add(this.Ej4);
            this.Controls.Add(this.Ej3);
            this.Controls.Add(this.Ej2);
            this.Controls.Add(this.Ej1);
            this.Controls.Add(this.Salir);
            this.Controls.Add(this.Titulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.Button Salir;
        private System.Windows.Forms.Button Ej1;
        private System.Windows.Forms.Button Ej2;
        private System.Windows.Forms.Button Ej3;
        private System.Windows.Forms.Button Ej4;
        private System.Windows.Forms.Button Ej5;
    }
}

