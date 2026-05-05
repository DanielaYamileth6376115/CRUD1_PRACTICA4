namespace Guia7_6376115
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
            this.label1 = new System.Windows.Forms.Label();
            this.textcod2 = new System.Windows.Forms.TextBox();
            this.textnom2 = new System.Windows.Forms.TextBox();
            this.textapel2 = new System.Windows.Forms.TextBox();
            this.textedad2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buscar2 = new System.Windows.Forms.Button();
            this.insertar2 = new System.Windows.Forms.Button();
            this.salir1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(82, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Codigo:";
            // 
            // textcod2
            // 
            this.textcod2.Location = new System.Drawing.Point(223, 106);
            this.textcod2.Name = "textcod2";
            this.textcod2.Size = new System.Drawing.Size(129, 22);
            this.textcod2.TabIndex = 5;
            // 
            // textnom2
            // 
            this.textnom2.Location = new System.Drawing.Point(223, 170);
            this.textnom2.Name = "textnom2";
            this.textnom2.Size = new System.Drawing.Size(129, 22);
            this.textnom2.TabIndex = 6;
            // 
            // textapel2
            // 
            this.textapel2.Location = new System.Drawing.Point(223, 238);
            this.textapel2.Name = "textapel2";
            this.textapel2.Size = new System.Drawing.Size(129, 22);
            this.textapel2.TabIndex = 7;
            // 
            // textedad2
            // 
            this.textedad2.Location = new System.Drawing.Point(223, 318);
            this.textedad2.Name = "textedad2";
            this.textedad2.Size = new System.Drawing.Size(129, 22);
            this.textedad2.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(77, 176);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Nombre:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(76, 244);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Apellido:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(82, 324);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Edad:";
            // 
            // buscar2
            // 
            this.buscar2.Location = new System.Drawing.Point(281, 458);
            this.buscar2.Name = "buscar2";
            this.buscar2.Size = new System.Drawing.Size(111, 26);
            this.buscar2.TabIndex = 12;
            this.buscar2.Text = "Buscar";
            this.buscar2.UseVisualStyleBackColor = true;
            this.buscar2.Click += new System.EventHandler(this.buscar2_Click);
            // 
            // insertar2
            // 
            this.insertar2.Location = new System.Drawing.Point(120, 458);
            this.insertar2.Name = "insertar2";
            this.insertar2.Size = new System.Drawing.Size(111, 26);
            this.insertar2.TabIndex = 13;
            this.insertar2.Text = "Insertar";
            this.insertar2.UseVisualStyleBackColor = true;
            this.insertar2.Click += new System.EventHandler(this.insertar2_Click);
            // 
            // salir1
            // 
            this.salir1.Location = new System.Drawing.Point(439, 103);
            this.salir1.Name = "salir1";
            this.salir1.Size = new System.Drawing.Size(86, 25);
            this.salir1.TabIndex = 15;
            this.salir1.Text = "Salir";
            this.salir1.UseVisualStyleBackColor = true;
            this.salir1.Click += new System.EventHandler(this.salir1_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(578, 538);
            this.Controls.Add(this.salir1);
            this.Controls.Add(this.insertar2);
            this.Controls.Add(this.buscar2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textedad2);
            this.Controls.Add(this.textapel2);
            this.Controls.Add(this.textnom2);
            this.Controls.Add(this.textcod2);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textcod2;
        private System.Windows.Forms.TextBox textnom2;
        private System.Windows.Forms.TextBox textapel2;
        private System.Windows.Forms.TextBox textedad2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buscar2;
        private System.Windows.Forms.Button insertar2;
        private System.Windows.Forms.Button salir1;
    }
}