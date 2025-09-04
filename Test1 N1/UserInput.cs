using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test1_N1.Sobreescritura;

namespace Test1_N1
{
    public class UserInput
    {
        public static void Main(string[] args)
        {
            TextInput input = new NumericInput();
            input.Add('1');
            input.Add('a'); // ignorado
            input.Add('0');

            Console.WriteLine(input.GetValue()); // Salida: 10
        }
    }
}
