using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment05
{
    public class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[10];

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                else
                    return null;
            }
            set
            {
                if(index>=0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for(int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode && shipments[i]!=null) 
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for(int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
    }  
}
