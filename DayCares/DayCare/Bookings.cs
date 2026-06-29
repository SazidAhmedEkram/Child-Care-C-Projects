using ComponentFactory.Krypton.Toolkit;
using Mysqlx.Crud;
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
    public partial class Bookings : KryptonForm
    {
        string name = string.Empty;
        string fee = string.Empty;
        string Time = string.Empty;
        Image Image = null;

        string from = string.Empty;
        string to = string.Empty;

        int parentId, careTakerId, childId;
        public Bookings(int parentId, int careTakerId, int childId, string name, string fee, string Time, Image Image, string from, string to)
        {
            InitializeComponent();
            this.name = name;
            this.fee = fee;
            this.Time = Time;
            this.Image = Image;
            this.from = from;
            this.to = to;

            this.parentId = parentId;
            this.careTakerId = careTakerId;
            this.childId = childId;
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }
      
        private void Bookings_Load(object sender, EventArgs e)
        {
            nameLabel.Text = name;
            rate.Text = fee + " BDT. Per Hour";

            profile.Image = Image;

            startTime.Value = Convert.ToDateTime(from);
            endTime.Value = Convert.ToDateTime(to);

            var query = $"SELECT * FROM daycare_db.children where ParentID = {parentId};";
            DataTable dt = DataAccess.getData(query);

            showChild.DisplayMember = "Name";
            showChild.ValueMember = "ChildID";
           
            showChild.DataSource = dt;
           


            updateData();

        }

        public void updateData()
        {
            if (endTime.Value <= startTime.Value)
            { 
                duration.Text = "Invalid Time Range";
                estimatedFee.Text = "0 BDT";
                return;
            }

            
            TimeSpan durationValue = endTime.Value - startTime.Value;
            duration.Text = $"{durationValue.Hours} hrs {durationValue.Minutes} mins";


            double ratePerHour = double.Parse(fee); 
            double hoursBooked = durationValue.TotalHours;
            double totalFee = ratePerHour * hoursBooked;
            estimatedFee.Text = $"{totalFee} BDT";
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        int selectedChildId;
        
        private void BookButton_Click(object sender, EventArgs e)
        {
            if (endTime.Value <= startTime.Value)
            {
                MessageBox.Show("Please select a valid time range.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            TimeSpan durationValue = endTime.Value - startTime.Value;
            string timeFrom = startTime.Value.ToString("HH:mm:ss");
            string timeTo = endTime.Value.ToString("HH:mm:ss");
            string today = DateTime.Today.ToString("yyyy-MM-dd");


            double ratePerHour = double.Parse(fee);
            double hoursBooked = durationValue.TotalHours;
            double totalFee = ratePerHour * hoursBooked;

            int bookingId = 0;

            if (totalFee == 0)
            { 
                MessageBox.Show("The total fee cannot be zero. Please select a valid time range.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show("Are you sure to hire this caretakers?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                MessageBox.Show("Booking cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            else if (result == DialogResult.Yes)
            {
                //get the child id and insert into the booking table and payment table
                try
                {
                    if (showChild.SelectedValue != null)
                    {
                        selectedChildId = Convert.ToInt32(showChild.SelectedValue);


                        string query = $"INSERT INTO daycare_db.bookings (ParentID, CaretakerID, ChildID, Date, TimeFrom, TimeTo) VALUES ({parentId}, {careTakerId}, {selectedChildId}, '{today}', '{timeFrom}', '{timeTo}')";


                        if (DataAccess.ExecuteQuery(query) == true)
                        {

                            // Get the last inserted booking ID
                            string getBookingIdQuery = "SELECT LAST_INSERT_ID() AS BookingID";
                            DataTable dt = DataAccess.getData(getBookingIdQuery);

                            if (dt.Rows.Count > 0)
                            {
                                bookingId = Convert.ToInt32(dt.Rows[0]["BookingID"]);
                            }

                            // Insert into payment table
                            string paymentQuery = $"INSERT INTO daycare_db.payments(BookingID, Amount, PaymentDate) VALUES('{bookingId}', '{totalFee}', '{today}');";

                            if (DataAccess.ExecuteQuery(paymentQuery) == true)
                            {
                                MessageBox.Show("Booking and Payment successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Payment failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        }
                        else
                        {
                            MessageBox.Show("Booking failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please select a child first.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error getting child ID:\n" + ex.Message);
                }

            }
        }

        private void endTime_ValueChanged(object sender, EventArgs e)
        {
          updateData();
        }

        private void startTime_ValueChanged(object sender, EventArgs e)
        {
          updateData();
        }
    }
}
