using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_MultipleInheritence
{
    internal class Program
    {
        static void Main(string[] args)
        {
           /* c C1 = new c();
            C1.add();
           */
           // ==============================
           Child child = new Child();
            IFather Father = new Child();
            Father.Show();
            IMother Mother = new Child();
            Mother.Show();  
            Console.ReadLine();
        }
    }
}
