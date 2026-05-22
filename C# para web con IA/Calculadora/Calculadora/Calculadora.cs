using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    public class Calculadora
    {
        public int calculadoraAccion(int num1, int num2, int accion)
        {
            int resultado = 0;

            #region suma
            if (accion == 1)
            {
                resultado = num1 + num2;                
            }
            #endregion

            #region resta
            if (accion == 2)
            {
                return  num1 - num2;
            }
            #endregion

            #region multiplicacion
            if (accion == 3)
            {
                return num1 * num2;
            }
            #endregion

            #region devicion
            if (accion == 4)
            {
                return num1/num2;
            }
            #endregion

            return resultado;
        }
    }
}
