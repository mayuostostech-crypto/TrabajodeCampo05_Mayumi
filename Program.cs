using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica5_Mayumi
{
    internal class Program
    {
        // Método que calcula promedio por valor
        static double CalcularPromedioPorValor(int n1, int n2, int n3)
        {
            double promedio = (n1 + n2 + n3) / 3;
            Console.WriteLine($"[Dentro del método por valor] Promedio calculado: {promedio}");
            return promedio;
        }

        // Método que calcula promedio por referencia
        static void CalcularPromedioPorReferencia(int n1, int n2, int n3, ref double promedio)
        {
            Console.WriteLine($"[Antes de modificar] promedioRef vale: {promedio}");
            promedio = (n1 + n2 + n3) / 3;
            Console.WriteLine($"[Dentro del método por referencia] Promedio calculado: {promedio}");
        }

        static void Main(string[] args)
        {
            // Valores fijos
            int nota1 = 15, nota2 = 12, nota3 = 17;

            Console.WriteLine("Notas: 15, 12, 17");

            Console.WriteLine("\n---- Promedio por valor ----");
            double promedioValor = CalcularPromedioPorValor(nota1, nota2, nota3);
            Console.WriteLine($"[Después del método por valor] Variable promedioValor: {promedioValor}");

            Console.WriteLine("\n---- Promedio por referencia ----");
            double promedioRef = 0; // inicializa en 0
            Console.WriteLine($"[Antes de llamar al método] promedioRef: {promedioRef}");
            CalcularPromedioPorReferencia(nota1, nota2, nota3, ref promedioRef);
            Console.WriteLine($"[Después del método por referencia] Variable promedioRef: {promedioRef}");
        }
    }
}
