using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliverySystem
{



    
    
        public class DeliveryCenter
        {
            private Shipment[] shipments;

            public string CenterName { get; set; }

            public DeliveryCenter()
            {
                shipments = new Shipment[20];
            }

            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < 20)
                        return shipments[index];

                    return null;
                }

                set
                {
                    if (index >= 0 && index < 20)
                        shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < 20; i++)
                    {
                        if (shipments[i] != null &&
                            shipments[i].TrackingCode == trackingCode)
                        {
                            return shipments[i];
                        }
                    }

                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null)
                    return false;

                for (int i = 0; i < 20; i++)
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
                for (int i = 0; i < 20; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < 19; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }

                        shipments[19] = null;

                        return true;
                    }
                }

                return false;
            }

            public void PrintAllShipments()
            {
                Console.WriteLine("Delivery Center: " + CenterName);

                for (int i = 0; i < 20; i++)
                {
                    if (shipments[i] != null)
                    {
                        shipments[i].PrintShipment();
                        Console.WriteLine("----------------------");
                    }
                }
            }
        }
    

}
