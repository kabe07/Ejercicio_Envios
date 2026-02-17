using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Envio
{
    public class Variable : Costo
    {
        public double PrecioPorUnidad { get; }
        public double Unidades { get; }
        public override double ValorFinal
        {
            get
            {
                return PrecioPorUnidad * Unidades;
            }
        }
        public Variable(string concepto, double precioporunidad, double unidades):base(concepto)
        {
            PrecioPorUnidad = precioporunidad;
            Unidades = unidades;
        }
        public override string VerDetalle()
        {
            return $"Concepto:{Concepto}-Precio por unidad:{PrecioPorUnidad}-Unidades:{Unidades}-Valor Final{ValorFinal}";
        }
    }
}
