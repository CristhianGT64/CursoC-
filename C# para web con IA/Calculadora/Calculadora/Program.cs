using Calculadora;

namespace Calculadora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;

            var arreglo = new Arreglo();

            arreglo.ArregloMuestra();

            // crear calculadora en C#

            // Menu
            string queQuieresHacer;
            Console.WriteLine("Si quieres sumar pulsa 1, 2 para restar, 3 para multiplicar y 4 para dividir");

            queQuieresHacer = Console.ReadLine();

            // Pedir numeros

            Console.WriteLine("Ingresa el primer numero");
            num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingresa el segundo numero");
            num2 = int.Parse(Console.ReadLine());

            var calculadora = new Calculadora();

            Console.WriteLine(calculadora.calculadoraAccion(num1, num2, int.Parse(queQuieresHacer)));
        }
    }
}
