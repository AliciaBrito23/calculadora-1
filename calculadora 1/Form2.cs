using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora_1
{
    public partial class Form2 : Form
    {
        private string resta;

        public Form2(string resta)
        {
            this.resta = resta;
        }

        public Form2()
        {
            InitializeComponent();
        }
        private void BtnResta_Click(object sender, EventArgs e)
        {
            int n1 = int.Parse(textnum1.Text);
            int n2 = int.Parse(textnum2.Text);

            int resta = n1 -n2;
            MessageBox.Show("el resultado de la suma es" + resta);


             }
        private void BtnSuma_Click(object sender, EventArgs e)
        {
            float n1 = float.Parse(textnum1.Text);
            float n2 = float .Parse(textnum2.Text);
            if (n2 > 0)
            {
                float division = n1 / n2;
                MessageBox.Show("el resultado de la division es " + division);
            }
            else
            {

            }
            MessageBox.Show("la division es indefinida");

        }
    }
}
