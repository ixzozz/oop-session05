using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem
{
    public class DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        public DeliveryAddress()
        {
        }

        public DeliveryAddress(string city)
        {
            City = city;
        }

        public DeliveryAddress(string street, string city, string country)
        {
            Street = street;
            City = city;
            Country = country;
        }
    }
}