using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test1_N1
{
    public class MergeNames
    {
        public static string[] UniqueNames(string[] names1, string[] names2)
        {
            // Usamos HashSet para eliminar duplicados automáticamente
            HashSet<string> unique = new HashSet<string>();

            foreach (var name in names1)
            {
                unique.Add(name);
            }

            foreach (var name in names2)
            {
                unique.Add(name);
            }

            // Convertimos el HashSet de nuevo a un arreglo
            return new List<string>(unique).ToArray();
        }

        //public static void Main(string[] args)
        //{
        //    string[] names1 = new string[] { "Ava", "Emma", "Olivia" };
        //    string[] names2 = new string[] { "Olivia", "Sophia", "Emma" };
        //    Console.WriteLine(string.Join(", ", MergeNames.UniqueNames(names1, names2))); // should print Ava, Emma, Olivia, Sophia
        //}
    }
}
