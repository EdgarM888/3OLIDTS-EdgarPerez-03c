using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3OLIDTS_EdgarPerez_03c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtCelsius.Text != "" || txtFahrenheit.Text != "" || txtKelvin.Text != "")
            {
                //MessageBox.Show("Inicio");
                if (!string.IsNullOrEmpty(txtCelsius.Text))
                {
                    MessageBox.Show("Celsius");
                    //Se pasa lo ingresado en el txt de Celsius a float
                    float Ce = float.Parse(txtCelsius.Text);
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    txtFahrenheit.Text = Fa.ToString();
                    float Ke = Ce + 273;
                    // Se pasa el resultado a txt de Kevin
                    txtKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(txtFahrenheit.Text))
                {
                    MessageBox.Show("Fahrenhait");
                    float Fa = float.Parse(txtFahrenheit.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    txtCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    txtKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(txtKelvin.Text))
                {
                    MessageBox.Show("Kelvin");
                    float Ke = float.Parse(txtKelvin.Text);
                    float Ce = Ke - 273;
                    txtCelsius.Text = Ce.ToString();
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    txtFahrenheit.Text = Fa.ToString();
                }
            }
            else
            {
                MessageBox.Show("Ingrese valores en los TextBox para el calculo de temperatura");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Text = "0.0";
            txtFahrenheit.Text = "0.0";
            txtKelvin.Text = "0.0";
            //txtCelsius.Clear();
            //txtFahrenhait.Clear();
            //txtKevin.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lbTemperatura_Click(object sender, EventArgs e)
        {

        }

        private void lbCelsius_Click(object sender, EventArgs e)
        {

        }

        private void lbKelvin_Click(object sender, EventArgs e)
        {

        }

        private void txtCelsius_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtFahrenheit_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtKelvin_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
