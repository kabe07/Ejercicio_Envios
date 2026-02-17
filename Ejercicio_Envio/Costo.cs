using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Envio
{
    public abstract class Costo
    {
        public string Concepto { get; }
        public virtual double ValorFinal { get; protected set; }
        public Costo(string concepto)
        {
            Concepto = concepto;
        }
        public abstract string VerDetalle();

    }
}
