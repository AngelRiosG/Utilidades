using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilidades.Maquinas;
using Utilidades.Numerico;

namespace Utilidades
{
    public partial class Form1 : Form
    {
        private NumerosLetras num;
        private Validaciones val;
        private Monitoreo mon;
        public Form1()
        {
            num = new NumerosLetras();
            val = new Validaciones();
            mon = new Monitoreo();
            InitializeComponent();
        }


        #region PAGINA 1

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                if (!string.IsNullOrEmpty(textBox1.Text))
                    textBox2.Text = num.ConvertirDecimalALetras(decimal.Parse(double.Parse(textBox1.Text).ToString()));
            }
            else if(radioButton3.Checked)
                label1.Text = "Es "+val.EsCodigoPostalValido(textBox3.Text);
            else if(radioButton2.Checked)
                label2.Text = "El Promedio es: " + val.CalcularPromedio(textBox4.Text).ToString();
            else if(radioButton4.Checked)
                label3.Text = "El Formato es: " + val.FormatearMoneda(decimal.Parse(textBox5.Text), textBox6.Text);
            else if(radioButton5.Checked)
                label4.Text = "Resultado: " + val.ConvertirBases(textBox7.Text, textBox8.Text);
        }

        #endregion

        private void button2_Click(object sender, EventArgs e)
        {
            mon.ObtenerInfoRendimiento();
            mon.Main();
            mon.cargarE();
        }
    }
}
