using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test1_N1.Sobreescritura
{
    public class NumericInput : TextInput
    {
        // Sobrescribimos Add para aceptar solo dígitos
        public override void Add(char c)
        {
            if (char.IsDigit(c))
            {
                base.Add(c); // llamamos al Add de la clase base
            }
            // Si no es dígito, ignoramos
        }
    }
}
