
//Q01 Object Copying      



//a) El reference bas byetnesekh, fa el etnen variables byshawro 3ala nafs el object fel memory

//b) La2, 3ashan el classes reference types fa byensakh el reference bas mesh byekhla2 object gedeed

//c) Copying reference bykhalli variable tany yeshawer 3ala nafs el object, amma copying object byekhla2 object gedeed mostakel bnafs el data




//Q2 Shallow Copy vs Deep Copy



//a) Copy byekhla2 object gedeed we byensakh el value types zay ma heya, bas el reference types byensakh el reference bta3ha bas

//b) Copy byekhla2 object gedeed we byekhla2 nosakh gedeeda we mostakela men kol el reference types elly gowah

//c) Byetnesekh el reference bta3hom bas, fa el asly wel copy byshawro 3ala nafs el objects

//d) Byetkhele2 lehom objects gedeeda mostakela fel memory, fa ay ta3deel fel copy mesh by2assar 3al asly




//Q3 Static Members




//a) El static field taba3 el class nafso we moshtarak ben kol el objects, amma el instance field taba3 kol object lewahdo

//b) Method taba3 el class we betetnada b esm el class. La2, ma te2darsh tewsal lel instance members mobasharatan 3ashan mafesh this

//c) Constructor b static men gher parameters beygehez el static members, we byetnafez marra wahda automatically abl awel estekhdam lel class

//d) Class b static byesheel static members bas we mayenfa3sh yetweres. La2, mayenfa3sh te3mel meno object



//Q4 Extension Methods




//a) Static method betdeef methods gedeeda l type mawgood men gher ma te3adel fel code bta3o aw tewreso, we betetnada ka2enaha instance method

//b) Keyword this

//c) Gowa top-level non-generic static class

//d) La2, 3ashan heya barra el class fa betshoof el public wel internal members bas





//Q5 Partial Classes and Partial Methods


//a) Class met2assem 3ala aktar men file b keyword partial wel compiler byegma3hom f class wahed

//b) 3ashan nenzam el code el kebeer, we aktar men developer yeshtaghal 3ala nafs el class f nafs el wa2t, we nefssel el auto-generated code

//c) Method gowa partial class el declaration bta3ha f goz2 wel implementation bta3ha ekhtiyary f goz2 tany

//d) El compiler byemsah el declaration we kol el calls bta3etha wa2t el compile men gher ay errors






using System;

namespace SmartDeliveryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment.GetTotalShipmentsCreated();
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment shipment1 = new StandardShipment("Code01", 3, new DeliveryAddress("Cairo"), "In Transit");
            Shipment shipment2 = new ExpressShipment("Code02", 2, new DeliveryAddress("Alexandria"), "Out For Delivery");
            Shipment shipment3 = new InternationalShipment("Code03", 8, new DeliveryAddress("Dubai"), "Delivered");

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            
         
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            shipment1.PrintShipment();
            shipment2.PrintShipment();
            shipment3.PrintShipment();
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment assignedShipment = shipment1;
            Shipment copiedShipment = shipment1.CopyShipment();

            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Copied Shipment   : {copiedShipment.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object (Assigned) : {ReferenceEquals(shipment1, assignedShipment)}");
            Console.WriteLine($"Same Object (Copied)   : {ReferenceEquals(shipment1, copiedShipment)}");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment shallowCopy = shipment1.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Address.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();

            shallowCopy.Address.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Address.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Address, shallowCopy.Address)}");
            Console.WriteLine();

            shipment1.Address.City = "Cairo";

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment deepCopy = shipment1.DeepCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Address.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();

            deepCopy.Address.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Address.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Address, deepCopy.Address)}");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2.GetSummary());
            Console.WriteLine(shipment3.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"{shipment1.TrackingCode} Is Delivered : {shipment1.IsDelivered()}");
            Console.WriteLine($"{shipment3.TrackingCode} Is Delivered : {shipment3.IsDelivered()}");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            shipment1.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            shipment1.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
        }
    }
}