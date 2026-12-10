namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("OOP 02 – Smart Delivery Management");

            //Console.WriteLine("\n Part 01 : Theoretical Questions");

            #region Question 1
            //Console.WriteLine("\n Question 2");

            //a) The difference between Class & Struct

            // Class: 
            //- is Refrence Type 
            //- stored in heap
            //- we use it for huge apps
            //- it supports inheritence
            //- it copies the ref (if I changed the value in one variable it changes in the other variable which copies it)
            //- the default parameterless constructor disappears if I created a constructor with parameters

            // Struct: 
            //- is value Type 
            //- stored in stack
            //- we use it for small apps
            //- it doesn't support inheritence
            //- it copies the value (if I changed the value in one variable it doesn't change in the other variable which copies it)
            //- the default parameterless constructor doesn't disappear if I created a constructor with parameters && in new versions I can create a parameterless constructor

            //=====================================================================================================

            //b) Why are classes more suitable than structs for large applications?

            // Because it supports inheritence so we don't duplicate the same code several times so it makes the code messy in large apps
            // so with class the code is more maintainable and easier to be organized


            #endregion


            #region Question 2
            //Console.WriteLine("\n Question 2");

            //public class Shipment
            //{
            //    public string TrackingCode { get; set; }
            //}


            //public class ExpressShipment : Shipment
            //{
            //    public decimal ExtraFee { get; set; }

            //}

            //a) Which class is the parent class?
            //Answer: Shipment


            //b) Which class is the child class?
            //Answer: ExpressShipment



            //c) What members are inherited by ExpressShipment?
            //Answer: ExpressShipment (child) inherites TrackingCode from Shipment (parent)



            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Answer: it's easier for maintain and organize, if you want to edit you do it only one time




            #endregion


            Console.WriteLine("\n Part 02 : Practical Questions");

            Shipment sh1 = new Shipment("TRK123");
            Shipment sh2 = new Shipment();

            //sh2.TrackingCode = "TRk123";
            sh2.Description = "TRk123 Desc";
            sh2.Destination = new DeliveryAddress("cairo", "tahreer streer", 10);
            sh2.Weight = 67.5m;

            Console.Write("sh1: ");
            sh1.PrintShipment();

            Console.WriteLine("\nsh2: ");
            sh2.PrintShipment();

            sh2.UpdateDeliveryFee(47m);

            Console.WriteLine($"sh2-EstimatedCost: {sh2.EstimatedCost}");


            Shipment sh = new ExpressShipment(
                "SH802", "Mobile", 2, 60,
                new DeliveryAddress(), 30
            );

            Console.WriteLine($"\nsh.EstimatedCost : {sh.EstimatedCost}");



        }
    }
}

