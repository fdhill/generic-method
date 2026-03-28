using System;
using System.Collections.Generic;
using System.Text;

namespace generic_method
{
    internal class HalloGeneric
    {
        public void SapaUser <T> (T user)
        {
            Console.WriteLine("Halo user " + user);
        }
    }
}
