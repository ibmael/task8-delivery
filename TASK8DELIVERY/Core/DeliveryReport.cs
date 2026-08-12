using System;
using System.Collections.Generic;
using System.Text;
using TASK8DELIVERY.Interfaces;

namespace TASK8DELIVERY.Core
{
    internal sealed class DeliveryReport
    {
        #region Properties

        public DateTime GeneratedAt { get; }

        #endregion

        #region Constructor

        public DeliveryReport()
        {
            GeneratedAt = DateTime.Now;
        }

        #endregion

        #region Methods

        public void PrintReport(DeliveryCenter center)
        {
            Console.WriteLine("===== Delivery Report =====");
            Console.WriteLine($"Generated At: {GeneratedAt}");
            Console.WriteLine($"Center: {center.CenterName}");
            Console.WriteLine("===========================");

            center.PrintAllShipments();
        }

        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance: {shipment.CalculateInsurance():0.00} EGP");
        }

        #endregion
    }
}