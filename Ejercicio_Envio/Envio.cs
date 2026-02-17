using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Envio
{
    public class Envio
    {
        List<Costo> costos;
        public double ValorTotal
        { 
            get
            {
                double total=0;
                foreach(Costo costo in costos)
                {
                    total += costo.ValorFinal;
                }
                return total;
            } 
        }
        public Envio()
        {
            costos = new List<Costo>();
        }
        public string VerDetalle()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Detalle de envio");
            foreach (Costo costo in costos)
            {
                sb.AppendLine(costo.VerDetalle());
            }
            sb.AppendLine($"Valor Total:{ValorTotal}");
            return sb.ToString();
        }
        public void AgregarCosto(Costo costo)
        {
            costos.Add(costo);
        }
    }
}
