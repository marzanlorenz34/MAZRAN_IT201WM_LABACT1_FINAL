using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MAZRAN_IT201WM_LABACT1_FINAL
{
    internal class ParkingReservation
    {
        public string plateNumber;
        public string vehicleType;
        public double hoursParked;
        public string assignedSlot;

        public void RegisterVehicle(string pnm, string vty, double hpr, string asg)
        {
            plateNumber = pnm;
            vehicleType = vty;
            hoursParked = hpr;
            assignedSlot = asg;

        }
    }
}
