namespace Guia7_6376115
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textcod1 = new System.Windows.Forms.TextBox();
            this.textnom1 = new System.Windows.Forms.TextBox();
            this.textapel1 = new System.Windows.Forms.TextBox();
            this.textedad1 = new System.Windows.Forms.TextBox();
            this.buscar1 = new System.Windows.Forms.Button();
            this.modificar1 = new System.Windows.Forms.Button();
            this.eliminar1 = new System.Windows.Forms.Button();
            this.salir2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(79, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Codigo:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(79, 189);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(79, 264);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Apellido:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(79, 332);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Edad:";
            // 
            // textcod1
            // 
            this.textcod1.Location = new System.Drawing.Point(194, 114);
            this.textcod1.Name = "textcod1";
            this.textcod1.Size = new System.Drawing.Size(129, 22);
            this.textcod1.TabIndex = 4;
            // 
            // textnom1
            // 
            this.textnom1.Location = new System.Drawing.Point(194, 183);
            this.textnom1.Name = "textnom1";
            this.textnom1.Size = new System.Drawing.Size(129, 22);
            this.textnom1.TabIndex = 5;
            this.textnom1.Visible = false;
            // 
            // textapel1
            // 
            this.textapel1.Location = new System.Drawing.Point(194, 258);
            this.textapel1.Name = "textapel1";
            this.textapel1.Size = new System.Drawing.Size(129, 22);
            this.textapel1.TabIndex = 6;
            this.textapel1.Visible = false;
            // 
            // textedad1
            // 
            this.textedad1.Location = new System.Drawing.Point(194, 332);
            this.textedad1.Name = "textedad1";
            this.textedad1.Size = new System.Drawing.Size(129, 22);
            this.textedad1.TabIndex = 7;
            this.textedad1.Visible = false;
            // 
            // buscar1
            // 
            this.buscar1.Location = new System.Drawing.Point(418, 110);
            this.buscar1.Name = "buscar1";
            this.buscar1.Size = new System.Drawing.Size(111, 26);
            this.buscar1.TabIndex = 8;
            this.buscar1.Text = "Buscar";
            this.buscar1.UseVisualStyleBackColor = true;
            this.buscar1.Click += new System.EventHandler(this.buscar1_Click);
            // 
            // modificar1
            // 
            this.modificar1.Location = new System.Drawing.Point(45, 451);
            this.modificar1.Name = "modificar1";
            this.modificar1.Size = new System.Drawing.Size(111, 26);
            this.modificar1.TabIndex = 9;
            this.modificar1.Text = "Modificar";
            this.modificar1.UseVisualStyleBackColor = true;
            this.modificar1.Visible = false;
            this.modificar1.Click += new System.EventHandler(this.modificar1_Click);
            // 
            // eliminar1
            // 
            this.eliminar1.Location = new System.Drawing.Point(430, 451);
            this.eliminar1.Name = "eliminar1";
            this.eliminar1.Size = new System.Drawing.Size(111, 26);
            this.eliminar1.TabIndex = 10;
            this.eliminar1.Text = "Eliminar";
            this.eliminar1.UseVisualStyleBackColor = true;
            this.eliminar1.Click += new System.EventHandler(this.eliminar1_Click);
            // 
            // salir2
            // 
            this.salir2.Location = new System.Drawing.Point(237, 451);
            this.salir2.Name = "salir2";
            this.salir2.Size = new System.Drawing.Size(86, 25);
            this.salir2.TabIndex = 16;
            this.salir2.Text = "Salir";
            this.salir2.UseVisualStyleBackColor = true;
            this.salir2.Click += new System.EventHandler(this.salir2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(583, 519);
            this.Controls.Add(this.salir2);
            this.Controls.Add(this.eliminar1);
            this.Controls.Add(this.modificar1);
            this.Controls.Add(this.buscar1);
            this.Controls.Add(this.textedad1);
            this.Controls.Add(this.textapel1);
            this.Controls.Add(this.textnom1);
            this.Controls.Add(this.textcod1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textcod1;
        private System.Windows.Forms.TextBox textnom1;
        private System.Windows.Forms.TextBox textapel1;
        private System.Windows.Forms.TextBox textedad1;
        private System.Windows.Forms.Button buscar1;
        private System.Windows.Forms.Button modificar1;
        private System.Windows.Forms.Button eliminar1;
        private System.Windows.Forms.Button salir2;
    }
}

