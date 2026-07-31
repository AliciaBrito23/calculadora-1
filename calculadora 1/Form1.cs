using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Btningresar_Click(object sender, EventArgs e)
        {
            if(textuser1.Text=="petrona" && textconcontraseña.Text=="5446")
            { 
        this.Hide();
        Form2 app = new Form2(); 
                app.Show();

                 }
            else
            {
                MessageBox.Show ("sus datos son invalidos por favor intente de nuevo");
                 }
        }
    }
}


