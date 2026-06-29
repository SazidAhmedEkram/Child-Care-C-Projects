using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DayCare
{
    public partial class CareTakerCard : UserControl
    {

        int caretakerId;
        int parentId;
        int childId;
        public CareTakerCard(int parentId, int childId)
        {
            InitializeComponent();
            this.parentId = parentId;
            this.childId = childId;
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }
        string name = string.Empty;
        string fee = string.Empty;
        string time = string.Empty;
        Image pic = null;

        string from = string.Empty;
        string to = string.Empty;

        public void setCaretakerId(int id)
        {
           caretakerId = id;
        }
        public void SetName(string name)
        {
            caretakersName.Text = name;
            this.name = name;
        }
        public void setFeePerHour(string fee)
        {
            feePerHour.Text = "Fee: " + fee + " Per Hour";
            this.fee = fee;
        }
        public void setAvailableTime(string time)
        {
            TimeAvailable.Text = time;
            this.time = time;
        }
        public void setImage(Image image)
        {
            profilepic.Image = image;
            pic = profilepic.Image;
        }
        public void getAvailableTime(string from, string to)
        {
            this.from = from;
            this.to = to;
        }

        private void CareTakerCard_Load(object sender, EventArgs e)
        {

        }

        private void BookButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Booking functionality is not implemented yet.");
        }

        private void BookButton_Click_1(object sender, EventArgs e)
        {
            Bookings bookingsForm = new Bookings(parentId, caretakerId, childId, name, fee, time, pic, from, to);
            bookingsForm.Visible = true;
        }
    }
}
