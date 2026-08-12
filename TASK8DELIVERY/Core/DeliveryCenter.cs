using System;
using System.Collections.Generic;
using System.Text;
using TASK8DELIVERY.Interfaces;

namespace TASK8DELIVERY.Core
{
    internal class DeliveryCenter
    {
        #region Fields

        private Shipment?[] shipments = new Shipment?[50];
        #endregion

        #region Properties

        public string CenterName { get; set; } = string.Empty;

        #endregion

        #region Constructor

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        #endregion

        #region Indexers

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length && value != null)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i]!.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        #endregion

        #region Methods

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i]!.TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center: {CenterName}");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i]!.PrintShipment();
                    Console.WriteLine("----------------------------");
                }
            }
        }

        public void PrintShipmentSummary(Shipment shipment)
        {
            shipment.PrintShipment();
        }
        public void PrintTrackingStatus(Shipment shipment)
        {
            if (shipment is ITrackable trackable)
            {
                Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
        public void PrintInsurance(Shipment shipment)
        {
            if (shipment is IInsurable insurable)
            {
                Console.WriteLine($"Insurance: {insurable.CalculateInsurance()} EGP");
            }
        }
        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
        #endregion
    }
}