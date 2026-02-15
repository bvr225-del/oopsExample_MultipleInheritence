using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_MultipleInheritence
{
    internal class Child : IFather,IMother
    {
         void IFather.Show()
        {
            Console.WriteLine("Father Show");
        }
        void IMother.Show()
        {
            Console.WriteLine(" mother show");
        }
    }
}
