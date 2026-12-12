using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace SmartDeliveryManagementSystem
{
    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("----------------------------------------");
        }

        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Delivery Center");
            PrintSeparator();
        }
    }
}