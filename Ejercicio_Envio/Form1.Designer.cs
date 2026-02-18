namespace Ejercicio_Envio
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
            this.btalta = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btlistar = new System.Windows.Forms.Button();
            this.tb = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btalta
            // 
            this.btalta.Location = new System.Drawing.Point(315, 12);
            this.btalta.Name = "btalta";
            this.btalta.Size = new System.Drawing.Size(75, 33);
            this.btalta.TabIndex = 0;
            this.btalta.Text = "Alta Envio";
            this.btalta.UseVisualStyleBackColor = true;
            this.btalta.Click += new System.EventHandler(this.btalta_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(-90, -25);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btlistar
            // 
            this.btlistar.Location = new System.Drawing.Point(315, 72);
            this.btlistar.Name = "btlistar";
            this.btlistar.Size = new System.Drawing.Size(75, 36);
            this.btlistar.TabIndex = 3;
            this.btlistar.Text = "Listar Envios";
            this.btlistar.UseVisualStyleBackColor = true;
            this.btlistar.Click += new System.EventHandler(this.btlistar_Click);
            // 
            // tb
            // 
            this.tb.Location = new System.Drawing.Point(12, 12);
            this.tb.Multiline = true;
            this.tb.Name = "tb";
            this.tb.Size = new System.Drawing.Size(297, 140);
            this.tb.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(403, 164);
            this.Controls.Add(this.tb);
            this.Controls.Add(this.btlistar);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btalta);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btalta;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btlistar;
        private System.Windows.Forms.TextBox tb;
    }
}

