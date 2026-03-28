using System;
using System.Collections.Generic;
using System.Text;

namespace generic_method
{
    internal class DataGeneric<T>
    {
        T data;

        public DataGeneric (T data)
        {
            this.data = data;
        }

        public void printData()
        {
            Console.WriteLine(data.ToString());
        }
    }
}
