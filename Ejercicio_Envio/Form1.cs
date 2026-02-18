using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio_Envio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Envio envio1;
        Envio envio2;
        private void btalta_Click(object sender, EventArgs e)
        {
            envio1 = new Envio();
            Costo fijo = new Fijo("Peaje puente zarate", 300);
            Costo variable = new Variable("Combustible-Litros", 1500.50, 500);
            envio1.AgregarCosto(fijo);
            envio1.AgregarCosto(variable);
            envio2 = new Envio();
            Costo fijo2 = new Fijo("Peaje Tunel", 300);
            Costo variable2 = new Variable("Horas conduccion", 500, 10);
            envio2.AgregarCosto(fijo2);
            envio2.AgregarCosto(variable2);


        }

        private void btlistar_Click(object sender, EventArgs e)
        {
            tb.Text=envio1.VerDetalle();
            tb.Text=envio2.VerDetalle();
        }
    }
}
