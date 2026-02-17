using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Envio
{
    public class Fijo : Costo
    {
        public Fijo(string concepto,double valorfinal): base(concepto)
        {
            ValorFinal = valorfinal;
        }
        public override string VerDetalle()
        {
            return $"{Concepto}-{ValorFinal}";
        }
    }
}
