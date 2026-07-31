namespace calculadora_1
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
            this.btningresar = new System.Windows.Forms.Button();
            this.textuser1 = new System.Windows.Forms.TextBox();
            this.textconcontraseña = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btningresar
            // 
            this.btningresar.Location = new System.Drawing.Point(313, 75);
            this.btningresar.Name = "btningresar";
            this.btningresar.Size = new System.Drawing.Size(75, 23);
            this.btningresar.TabIndex = 0;
            this.btningresar.Text = "ingresar";
            this.btningresar.UseVisualStyleBackColor = true;
            this.btningresar.Click += new System.EventHandler(this.btningresar_Click);
            // 
            // textuser1
            // 
            this.textuser1.Location = new System.Drawing.Point(169, 75);
            this.textuser1.Name = "textuser1";
            this.textuser1.Size = new System.Drawing.Size(100, 20);
            this.textuser1.TabIndex = 1;
            // 
            // textconcontraseña
            // 
            this.textconcontraseña.Location = new System.Drawing.Point(169, 127);
            this.textconcontraseña.Name = "textconcontraseña";
            this.textconcontraseña.Size = new System.Drawing.Size(100, 20);
            this.textconcontraseña.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textconcontraseña);
            this.Controls.Add(this.textuser1);
            this.Controls.Add(this.btningresar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btningresar;
        private System.Windows.Forms.TextBox textuser1;
        private System.Windows.Forms.TextBox textconcontraseña;
    }
}

