using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MAZRAN_IT201WM_LABACT1_FINAL
{
    public partial class SmartParkingManagementSystem : Form
    {
        public SmartParkingManagementSystem()
        {
            InitializeComponent();
        }
        private void SmartParkingManagementSystem_Load(object sender, EventArgs e)
        {
        }

        private void A1_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "A1";
        }

        private void A2_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "A2";
        }

        private void A3_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "A3";
        }

        private void A4_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "A4";
        }

        private void A5_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "A5";
        }

        private void B1_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "B1";
        }

        private void B2_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "B2";
        }

        private void B3_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "B3";
        }

        private void B4_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "B4";
        }

        private void B5_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "B5";
        }

        private void C1_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "C1";
        }

        private void C2_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "C2";
        }

        private void C3_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "C3";
        }

        private void C4_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "C4";
        }

        private void C5_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "C5";
        }

        private void D1_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "D1";
        }

        private void D2_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "D2";
        }

        private void D3_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "D3";
        }

        private void D4_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "D4";
        }

        private void D5_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "D5";
        }

        private void E1_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "E1";
        }

        private void E2_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "E2";
        }

        private void E3_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "E3";
        }

        private void E4_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "E4";
        }

        private void E5_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "E5";
        }

        private void F1_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "F1";
        }

        private void F2_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "F2";
        }

        private void F3_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "F3";
        }

        private void F4_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "F4";
        }

        private void F5_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "F5";
        }

        private void G1_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "G1";
        }

        private void G2_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "G2";
        }

        private void G3_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "G3";
        }

        private void G4_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "G4";
        }

        private void G5_Click(object sender, EventArgs e)
        {
            tbx_assignedSlot.Text = "G5";
        }

        // This method updates the UI to reflect that a parking slot has been occupied by a vehicle.
        private void OccupySlot(string assignedSlot, string plateNumber)
        {
            Button targetButton = this.Controls.Find(assignedSlot, true).FirstOrDefault() as Button;
            targetButton.BackColor = Color.Salmon;
            targetButton.Enabled = false;
            targetButton.Text = plateNumber;
        }

        private void btn_registerVehicle_Click(object sender, EventArgs e)
        {
            string plateNumber = tbx_plateNumber.Text;
            string vehicleType = cbx_vehicleType.Text;
            double hoursParked = Convert.ToDouble(tbx_hoursParked.Text);
            string assignedSlot = tbx_assignedSlot.Text;

            ParkingReservation newRecord = new ParkingReservation();
            newRecord.RegisterVehicle(
                plateNumber,
                vehicleType,
                hoursParked,
                assignedSlot
            );

            OccupySlot(assignedSlot, plateNumber);
        }

    }
}
