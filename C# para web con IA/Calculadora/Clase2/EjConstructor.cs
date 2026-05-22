using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Clase2
{
    public class EjConstructor
    {
        int a;
        int b;
        int c;

         public EjConstructor(int a, int b)
        {
            this.a = a;
            this.b = b;
        }

        public EjConstructor() 
        {
            
        }

        public int suma () => a + b;


    }
}
