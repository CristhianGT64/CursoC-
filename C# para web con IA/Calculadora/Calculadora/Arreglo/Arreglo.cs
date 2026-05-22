using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    public class Arreglo
    {
        public void ArregloMuestra()
        {
            // asignamos dos valores a los array al mismo tiempo que la declaro

            string[] array ={ "Hola", "Mundo", "Desde", "Arreglo"};

            foreach (var item in array)
            {
                Console.WriteLine(item);
            }
        }
    }
}
