using TASK8DELIVERY.Core;
using TASK8DELIVERY.Interfaces;


namespace TASK8DELIVERY
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Abstraction

            /*
            a) What is Abstraction in Object-Oriented Programming?

            Answer:
            Abstraction is the process of hiding unnecessary implementation details
            and showing only the essential features of an object.

            In C#, abstraction can be achieved using abstract classes and interfaces.


            b) Why is abstraction considered one of the four pillars of OOP?

            Answer:
            Abstraction reduces complexity and makes the code easier to understand,
            maintain, and extend.

            It allows programmers to focus on what an object does
            instead of how it does it.
            */

            #endregion


            #region Q2 - Abstract Classes vs Interfaces

            /*
            a) What is the difference between an Abstract Class and an Interface?

            Answer:
            An abstract class can contain both implemented and abstract members.
            It can also contain fields, properties, and constructors.

            An interface mainly defines a contract that tells a class
            what functionality it must provide.

            A class can inherit from only one class,
            but it can implement multiple interfaces.


            b) When would you choose an Interface instead of an Abstract Class?

            Answer:
            I would choose an interface when different classes need to share
            the same behavior or contract without sharing the same base class.

            Interfaces are also useful when a class needs to implement
            multiple behaviors.


            c) Can a class inherit from multiple abstract classes?
            Can it implement multiple interfaces?

            Answer:
            No. A class cannot inherit from multiple abstract classes
            because C# does not support multiple class inheritance.

            However, a class can implement multiple interfaces.

            Example:
            StandardShipment inherits from Shipment
            and implements ITrackable and IInsurable.
            */

            #endregion


            #region Create Delivery Address

            DeliveryAddress address1 = new DeliveryAddress();

            #endregion


            #region Create Standard Shipment

            StandardShipment standardShipment = new StandardShipment(
                "STD001",
                "Laptop",
                3,
                100,
                address1
            );

            standardShipment.PrintShipment();

            Console.WriteLine("----------------------------");

            #endregion


            #region Create Express Shipment

            ExpressShipment expressShipment = new ExpressShipment(
                "EXP001",
                "Mobile Phone",
                2,
                120,
                address1,
                50
            );

            expressShipment.PrintShipment();

            Console.WriteLine("----------------------------");

            #endregion


            #region Create International Shipment

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    "INT001",
                    "Documents",
                    4,
                    150,
                    address1,
                    "UAE",
                    75
                );

            internationalShipment.PrintShipment();

            #endregion


            #region Delivery Center

            Console.WriteLine("\n===== DELIVERY CENTER =====");

            DeliveryCenter center =
                new DeliveryCenter("Cairo Main Center");

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            center.PrintAllShipments();

            #endregion


            #region Tracking Status

            Console.WriteLine("\n===== TRACKING STATUS =====");

            center.PrintTrackingStatuses();

            #endregion


            #region Insurance

            Console.WriteLine("\n===== INSURANCE =====");

            center.PrintInsurance(standardShipment);
            center.PrintInsurance(expressShipment);
            center.PrintInsurance(internationalShipment);

            #endregion


            #region Indexer By Number

            Console.WriteLine("\n===== INDEXER BY NUMBER =====");

            Shipment? shipmentByIndex = center[0];

            if (shipmentByIndex != null)
            {
                shipmentByIndex.PrintShipment();
            }

            #endregion


            #region Indexer By Tracking Code

            Console.WriteLine("\n===== INDEXER BY TRACKING CODE =====");

            Shipment? shipmentByCode = center["EXP001"];

            if (shipmentByCode != null)
            {
                shipmentByCode.PrintShipment();
            }

            #endregion


            #region Delivery Report

            Console.WriteLine("\n===== DELIVERY REPORT =====");

            DeliveryReport report = new DeliveryReport();

            report.PrintReport(center);

            #endregion


            #region Interface Polymorphism - ITrackable

            Console.WriteLine(
                "\n===== INTERFACE POLYMORPHISM - ITRACKABLE =====");

            ITrackable[] trackableShipments =
            {
    standardShipment,
    expressShipment,
    internationalShipment
};

            foreach (ITrackable shipment in trackableShipments)
            {
                report.PrintShipment(shipment);
            }

            #endregion


            #region Interface Polymorphism - IInsurable

            Console.WriteLine(
                "\n===== INTERFACE POLYMORPHISM - IINSURABLE =====");

            IInsurable[] insurableShipments =
            {
    standardShipment,
    expressShipment,
    internationalShipment
};

            foreach (IInsurable shipment in insurableShipments)
            {
                report.PrintInsurance(shipment);
            }

            #endregion


            #region Final Message

            Console.WriteLine(
                "\nInterface Polymorphism Demonstrated Successfully.");

            #endregion
        }
    }
}
