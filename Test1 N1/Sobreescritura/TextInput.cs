using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test1_N1.Sobreescritura
{
    public class TextInput
    {
        // Almacena el valor actual
        protected string value = "";

        // Agrega cualquier carácter
        public virtual void Add(char c)
        {
            value += c;
        }

        // Regresa el valor actual
        public string GetValue()
        {
            return value;
        }
    }
}
