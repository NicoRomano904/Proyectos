namespace TrabajoPractico
{
    partial class Ejercicio_1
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
            this.Precio = new System.Windows.Forms.Label();
            this.Cantidad = new System.Windows.Forms.Label();
            this.preArt = new System.Windows.Forms.TextBox();
            this.cant = new System.Windows.Forms.TextBox();
            this.Paga = new System.Windows.Forms.Label();
            this.Tot = new System.Windows.Forms.TextBox();
            this.Cerrar = new System.Windows.Forms.Button();
            this.calc = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Precio
            // 
            this.Precio.AutoSize = true;
            this.Precio.Location = new System.Drawing.Point(71, 54);
            this.Precio.Name = "Precio";
            this.Precio.Size = new System.Drawing.Size(94, 13);
            this.Precio.TabIndex = 0;
            this.Precio.Text = "Precio del articulo:";
            // 
            // Cantidad
            // 
            this.Cantidad.AutoSize = true;
            this.Cantidad.Location = new System.Drawing.Point(76, 96);
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.Size = new System.Drawing.Size(89, 13);
            this.Cantidad.TabIndex = 0;
            this.Cantidad.Text = "Cantidad a llevar:";
            // 
            // preArt
            // 
            this.preArt.Location = new System.Drawing.Point(171, 54);
            this.preArt.Name = "preArt";
            this.preArt.Size = new System.Drawing.Size(100, 20);
            this.preArt.TabIndex = 1;
            this.preArt.TextChanged += new System.EventHandler(this.preArt_TextChanged);
            // 
            // cant
            // 
            this.cant.Location = new System.Drawing.Point(171, 93);
            this.cant.Name = "cant";
            this.cant.Size = new System.Drawing.Size(100, 20);
            this.cant.TabIndex = 2;
            this.cant.TextChanged += new System.EventHandler(this.cant_TextChanged);
            // 
            // Paga
            // 
            this.Paga.AutoSize = true;
            this.Paga.Location = new System.Drawing.Point(92, 136);
            this.Paga.Name = "Paga";
            this.Paga.Size = new System.Drawing.Size(73, 13);
            this.Paga.TabIndex = 3;
            this.Paga.Text = "Total a pagar:";
            // 
            // Tot
            // 
            this.Tot.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.Tot.Location = new System.Drawing.Point(171, 133);
            this.Tot.Name = "Tot";
            this.Tot.ReadOnly = true;
            this.Tot.Size = new System.Drawing.Size(100, 20);
            this.Tot.TabIndex = 4;
            this.Tot.TextChanged += new System.EventHandler(this.Tot_TextChanged);
            // 
            // Cerrar
            // 
            this.Cerrar.Location = new System.Drawing.Point(12, 224);
            this.Cerrar.Name = "Cerrar";
            this.Cerrar.Size = new System.Drawing.Size(75, 23);
            this.Cerrar.TabIndex = 5;
            this.Cerrar.Text = "Cerrar";
            this.Cerrar.UseVisualStyleBackColor = true;
            this.Cerrar.Click += new System.EventHandler(this.Cerrar_Click);
            // 
            // calc
            // 
            this.calc.Location = new System.Drawing.Point(130, 169);
            this.calc.Name = "calc";
            this.calc.Size = new System.Drawing.Size(75, 23);
            this.calc.TabIndex = 6;
            this.calc.Text = "Calcular";
            this.calc.UseVisualStyleBackColor = true;
            this.calc.Click += new System.EventHandler(this.calc_Click);
            // 
            // Ejercicio_1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(331, 259);
            this.Controls.Add(this.calc);
            this.Controls.Add(this.Cerrar);
            this.Controls.Add(this.Tot);
            this.Controls.Add(this.Paga);
            this.Controls.Add(this.cant);
            this.Controls.Add(this.preArt);
            this.Controls.Add(this.Cantidad);
            this.Controls.Add(this.Precio);
            this.Name = "Ejercicio_1";
            this.Text = "Ejercicio_1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Precio;
        private System.Windows.Forms.Label Cantidad;
        private System.Windows.Forms.TextBox preArt;
        private System.Windows.Forms.TextBox cant;
        private System.Windows.Forms.Label Paga;
        private System.Windows.Forms.TextBox Tot;
        private System.Windows.Forms.Button Cerrar;
        private System.Windows.Forms.Button calc;
    }
}