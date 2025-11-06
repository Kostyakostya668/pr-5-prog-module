using add_pol_library.Models;
using add_pol_library_method;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace add_pol_library
{
    internal class Program
    {
        private static Helper helper;    
    
        static void Main(string[] args)
        {
            helper = new Helper();
            helper.CreateUser();
        }

    }
}
