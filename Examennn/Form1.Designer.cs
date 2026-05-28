namespace Examennn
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
			this.Textusuario = new System.Windows.Forms.TextBox();
			this.Textcontraseña = new System.Windows.Forms.TextBox();
			this.ingresar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// Textusuario
			// 
			this.Textusuario.Location = new System.Drawing.Point(304, 70);
			this.Textusuario.Name = "Textusuario";
			this.Textusuario.Size = new System.Drawing.Size(100, 20);
			this.Textusuario.TabIndex = 0;
			// 
			// Textcontraseña
			// 
			this.Textcontraseña.Location = new System.Drawing.Point(304, 133);
			this.Textcontraseña.Name = "Textcontraseña";
			this.Textcontraseña.Size = new System.Drawing.Size(100, 20);
			this.Textcontraseña.TabIndex = 1;
			// 
			// ingresar
			// 
			this.ingresar.Location = new System.Drawing.Point(219, 99);
			this.ingresar.Name = "ingresar";
			this.ingresar.Size = new System.Drawing.Size(75, 23);
			this.ingresar.TabIndex = 2;
			this.ingresar.Text = "insertar ";
			this.ingresar.UseVisualStyleBackColor = true;
			this.ingresar.Click += new System.EventHandler(this.button1_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.ingresar);
			this.Controls.Add(this.Textcontraseña);
			this.Controls.Add(this.Textusuario);
			this.Name = "Form1";
			this.Text = "Form1";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Textusuario;
        private System.Windows.Forms.TextBox Textcontraseña;
        private System.Windows.Forms.Button ingresar;
    }
}

