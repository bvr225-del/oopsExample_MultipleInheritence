using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_MultipleInheritence
{
    //Error:Class 'c' cannot have multiple base classes: 'a' and 'b'
    //By using Interface we can implement this multiple inheritence concept.
   /* internal class c : a, b //Through classes not supported multiple inheitence.
    {
    }
    */
}
/*
 1.can we inherit 2 base class to child class?
A)No.It will throw compiletime error.   why?
beacuse child class don't know which constructor i need to call.that one main reason
second reason is if 2 parent classes having same method (like add()).
which method i need to call.this is also one issue.this situation is called "ambigity error"
Hence class does not support multiple inheritances throgh classes.
By using Interface we can implement this multiple inheritence concept.
=============================or ===================================
Explanation: -Here method add ( ) is declared in two classes, 
so the main class will get confused to take methods of which class and it may give error output. 
Hence class does not support multiple inheritances and that situation is called ambiguity.
=========================================
2.can we implement multiple inheritence through classes?
A)no.multiple base classes can't support to inherit child class.
if you try to inherit it will throw compile time error.
*/