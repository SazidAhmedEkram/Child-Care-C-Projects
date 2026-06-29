using ComponentFactory.Krypton.Toolkit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.IO;


namespace DayCare
{
    public partial class CaretakersPanel : KryptonForm
    {
        private int caretakerId;
        public CaretakersPanel(int caretakerId)
        {
            InitializeComponent();
            this.caretakerId = caretakerId;
            LoadProfilePic();
            LoadCaretakerInformation();

            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void CaretakersPanel_Load(object sender, EventArgs e)
        {
            LoadCaretakerInformation();
            LoadBookings();
            LoadProfilePic();
        }

        string currentPassword = string.Empty;
        public void LoadCaretakerInformation()
        {
            try
            {
                var query = $"SELECT * FROM daycare_db.caretakers Where CaretakerId = '{caretakerId}'";
                DataTable dt = DataAccess.getData(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    currentPassword = row["Password"].ToString();

                    caretakersName.Text = row["Name"].ToString();
                    nameLbl.Text = row["Name"].ToString();

                    emailLbl.Text = row["Email"].ToString();
                    email.Text = row["Email"].ToString();

                    phoneLbl.Text = row["Phone"].ToString();
                    phone.Text = row["Phone"].ToString();

                    addressLbl.Text = row["Address"].ToString();
                    address.Text = row["Address"].ToString();

                    string from = row["AvailableFrom"].ToString();
                    string to = row["AvailableTo"].ToString();
                    fee.Text = row["FeePerHour"].ToString();

                    TimeSpan startTime = TimeSpan.Zero;
                    TimeSpan endTime = TimeSpan.Zero;

                    if (from != "")
                    {
                        startTime = TimeSpan.Parse(from);
                    }
                    
                    if (to != "")
                    {
                        endTime = TimeSpan.Parse(to);
                    }
                    startdtp.Value = DateTime.Today.Add(startTime);
                    enddtp.Value = DateTime.Today.Add(endTime);
                    feetlbl.Text = row["FeePerHour"].ToString();

                    int isVerified = Convert.ToInt32(row["IsVerified"]);
                    

                    if (isVerified == 1)
                    {
                        verified.Text = "Yes";
                    }
                    else
                    { 
                        verified.Text = "No";
                    }

                    Sazid.Text = row["Name"].ToString();
                    start.Text = startTime.ToString(@"hh\:mm");
                    end.Text = endTime.ToString(@"hh\:mm"); 
                    start.Visible = true;   
                    end.Visible = true;
                    fee.Visible = true;

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading caretaker info: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;

        }

        public void LoadBookings()
        {
            try
            {
                var query = $@"SELECT b.BookingID, p.Name AS ParentName, c.Name AS ChildName, b.Date, b.TimeFrom, b.TimeTo, pay.Amount, b.Status 
            FROM bookings b JOIN children c ON b.ChildID = c.ChildID
            JOIN parents p ON c.ParentID = p.ParentID
            LEFT JOIN payments pay ON b.BookingID = pay.BookingID
            WHERE b.CaretakerID = '{caretakerId}'
            ORDER BY b.Date ASC";

                DataTable dt = DataAccess.getData(query);
                Bookings.AutoGenerateColumns = false;
                Bookings.DataSource = dt;
                Bookings.Refresh();
                Bookings.ClearSelection();
            }
            catch (Exception ex)
            {


            }
        }

        public void newData()
        {
            childName.Visible = false;
            from.Visible = false;
            to.Visible = false;
            pending.Checked = false;
            accepted.Checked = false;
            cancelled.Checked = false;
        }
        string bookingId;
        string currentStatus = "Pending";
        private void Parents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
       
            if (e.RowIndex < 0)
            {
                return;
            }
            bookingId = Bookings.Rows[e.RowIndex].Cells[0].Value.ToString();
            childName.Text = Bookings.Rows[e.RowIndex].Cells[2].Value.ToString();
            childName.Visible = true;
            from.Text = Bookings.Rows[e.RowIndex].Cells[4].Value.ToString();
            from.Visible = true;
            to.Text = Bookings.Rows[e.RowIndex].Cells[5].Value.ToString();
            to.Visible = true;
            string status = Bookings.Rows[e.RowIndex].Cells[7].Value.ToString();
            // ENUM('Pending', 'Accepted', 'Cancelled')
            if (status == "Pending")
            {
                pending.Checked = true;
                currentStatus = "Pending";

            }
            else if (status == "Accepted")
            {
                accepted.Checked = true;
                currentStatus = "Accepted";
            }
            else if (status == "Cancelled")
            {
                cancelled.Checked = true;
                currentStatus = "Cancelled";
            }
        }

        private void booking_Click(object sender, EventArgs e)
        {
            Bookings.Visible = true;
            YourInformationPanel.Visible = false;
            bookingsPanel.Visible = true;
            panel4.Visible = false;
            info.ForeColor = Color.Black;
            Update.ForeColor = Color.Black;
            booking.ForeColor = Color.Purple;
            profile.Visible = true;
        }


        private void Save_Click(object sender, EventArgs e)
        {
            string status = "Pending";
            int BookingId = Int32.Parse(bookingId);
            if (pending.Checked == true)
            {
               if(currentStatus == "Pending")
                {
                    MessageBox.Show("This booking is already in pending status", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
               if(currentStatus == "Accepted")
                {
                    MessageBox.Show("This booking is already accepted, you cannot change it to pending", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
               if(currentStatus == "Cancelled")
                {
                    MessageBox.Show("This booking is already cancelled, you cannot change it to pending", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                newData();


            }
           if (accepted.Checked == true)
            {
                if (currentStatus == "Pending")
                {
                    var result = MessageBox.Show("Are you sure to accept this proposal?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                    status = "Accepted";
                }
                if(currentStatus == "Accepted")
                {
                    MessageBox.Show("This booking is already accepted. You cannot update it.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if(currentStatus == "Cancelled")
                {
                    MessageBox.Show("This booking is already cancelled. You cannot update it. Please delete this proposal.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                newData();

            }
           if (cancelled.Checked == true)
            {
                if(currentStatus == "Pending" || currentStatus == "Accepted")
                {
                    var result = MessageBox.Show("Are you sure to reject this proposal?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                    status = "Cancelled";
                }
                if (currentStatus == "Cancelled")
                {
                    MessageBox.Show("This booking is already cancelled. You cannot update it. Please delete this proposal.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                newData();
            }

            string query = $"UPDATE `daycare_db`.`bookings` SET `Status` = '{status}' WHERE (`BookingID` = '{BookingId}');";
            if (DataAccess.ExecuteQuery(query) == true)
            {
                MessageBox.Show("Booking status updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBookings();
                newData(); 
                return;
            }
            else
            {
                MessageBox.Show("Failed to update booking status", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (currentStatus == "Accepted")
            {
                MessageBox.Show("You cannot delete a booking that is already accepted. Please cancel it first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int BookingId = Int32.Parse(bookingId);
            var result = MessageBox.Show("Are you sure to delete this proposal?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }
            string query = $"DELETE FROM `daycare_db`.`bookings` WHERE (`BookingID` = '{BookingId}');";
            if (DataAccess.ExecuteQuery(query) == true)
            {
                MessageBox.Show("Booking deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBookings();
                newData();
                return;
            }
            else
            {
                MessageBox.Show("Failed to delete booking", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void info_Click(object sender, EventArgs e)
        {
            profile.Visible = false;
            YourInformationPanel.Visible = true;
            bookingsPanel.Visible = false; 
            Bookings.Visible = false;
            panel4.Visible = false;
            info.ForeColor = Color.Purple;
            Update.ForeColor = Color.Black;
            booking.ForeColor = Color.Black;
            verified.Visible = true;
        }

        private void Update_Click(object sender, EventArgs e)
        {
            YourInformationPanel.Visible = false;
            profile.Visible = true;
            Bookings.Visible = false;
            bookingsPanel.Visible = false;
            panel4.Visible = true;
            info.ForeColor = Color.Black;
            Update.ForeColor = Color.Purple;
            booking.ForeColor = Color.Black;
        }

        
        private void sup_Click(object sender, EventArgs e)
        {
            string name = nameLbl.Text;
            string email = emailLbl.Text;
            string phone = phoneLbl.Text;
            string address = addressLbl.Text;
            string newPass = newpass.Text;
            string oldPass = oldpass.Text;


            if (name == "" || email == "" || phone == "" || address == "")
            {
                MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (phone == "" || phone.Length != 11 || phone.Any(char.IsLetter) == true || !phone.All(char.IsDigit))
            {
                MessageBox.Show("Please enter your valid Bangladeshi phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                phoneLbl.Focus();
                return;
            }
            if (address == "" || address == "Address" || address.Length < 3)
            {
                MessageBox.Show("Please enter your valid address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                addressLbl.Focus();
                return;
            }

            try
            {
                var result = MessageBox.Show("Are you sure to update your information?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if(result == DialogResult.No)
                {
                    return;
                }
                //update without password
                if (newPass == "")
                {
                    string query = $"UPDATE `daycare_db`.`caretakers` SET `Name` = '{name}', `Email` = '{email}', `Phone` = '{phone}', `Address` = '{address}' WHERE (`CaretakerID` = '{caretakerId}')";

                    if (DataAccess.ExecuteQuery(query) == true)
                    {
                        MessageBox.Show("Updated without password successfully", "Inform", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadCaretakerInformation();
                        
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Not Updated", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                //update with Password
                else if (newPass != "")
                {
                    if(oldPass != currentPassword)
                    {
                        MessageBox.Show("Wrong old password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2);
                    }
                    else if(oldPass == currentPassword)
                    {
                        if (newPass == "")
                        {
                            MessageBox.Show("Please enter your password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            newpass.Focus();
                            return;
                        }

                        if (newPass.Length <= 8 || newPass.Any(char.IsLower) == false || newPass.Any(char.IsUpper) == false)
                        {
                            MessageBox.Show("Password must be at least 8 characters and contain uppercase, lowercase.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            newpass.Focus();
                            return;
                        }

                        string querywithpass = $"UPDATE `daycare_db`.`caretakers` SET `Name` = '{name}', `Email` = '{email}', `Password` = '{newPass}', `Phone` = '{phone}', `Address` = '{address}' WHERE (`CaretakerID` = '{caretakerId}')";
                        if (DataAccess.ExecuteQuery(querywithpass) == true)
                        {
                            MessageBox.Show("Updated without password successfully", "Inform", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCaretakerInformation();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Not Updated", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    
                }
               
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private void showPass_CheckedChanged(object sender, EventArgs e)
        {
            if(showPass.Checked)
            {
                oldpass.PasswordChar = '\0';
                newpass.PasswordChar = '\0';
            }
            else
            {
                oldpass.PasswordChar = '*';
                newpass.PasswordChar = '*';
            }
        }

        private void oldpass_TextChanged(object sender, EventArgs e)
        {
            if (showPass.Checked)
            {
                oldpass.PasswordChar = '\0';
                newpass.PasswordChar = '\0';
            }
            else
            {
                oldpass.PasswordChar = '*';
                newpass.PasswordChar = '*';
            }
        }

        private void newpass_TextChanged(object sender, EventArgs e)
        {
            if (showPass.Checked)
            {
                oldpass.PasswordChar = '\0';
                newpass.PasswordChar = '\0';
            }
            else
            {
                oldpass.PasswordChar = '*';
                newpass.PasswordChar = '*';
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            string availableFrom = startdtp.Value.ToString("HH:mm");
            string availableTo = enddtp.Value.ToString("HH:mm");
            string feePerHour = feetlbl.Text;

            if (startdtp.Value >= enddtp.Value)
            {
                MessageBox.Show("Available To time must be later than Available From time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (availableFrom != availableTo)
            {
                string query = $"UPDATE `daycare_db`.`caretakers` SET `AvailableFrom` = '{availableFrom}', `AvailableTo` = '{availableTo}', `FeePerHour` = '{feePerHour}' WHERE (`CaretakerID` = '{caretakerId}')";
                if (DataAccess.ExecuteQuery(query) == true)
                {
                    MessageBox.Show("Updated successfully", "Inform", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCaretakerInformation();
                    return;
                }
                else
                {
                    MessageBox.Show("Not Updated", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

        }
        private void uploadProfilePic()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {

                    profilepic.Image = Image.FromFile(ofd.FileName);
                    prp.Image = Image.FromFile(ofd.FileName);

                    string query = $"UPDATE caretakers SET ProfilePic = '{ofd.FileName.Replace("\\", "\\\\")}' WHERE CaretakerID = {caretakerId}";
                    // Turns \ into \\ so SQL can accept the path
                    if (DataAccess.ExecuteQuery(query) == true)
                    {
                        MessageBox.Show("Profile picture updated successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Failed to update profile picture.");

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message);
                }
            }
        }

        //pore korbo
            private void LoadProfilePic()
            {
                string query = $"Select ProfilePic From caretakers Where CaretakerID = '{caretakerId}'";
                DataTable dt = DataAccess.getData(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    string path = dt.Rows[0]["ProfilePic"].ToString();
                    
                    if (File.Exists(path))
                    {
                        profilepic.Image = Image.FromFile(path);
                        prp.Image = Image.FromFile(path);
                    }
                }
            }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            uploadProfilePic();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to logout?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }
            Login loginForm = new Login();
            loginForm.Visible = true;
            this.Close();
        }

        private void TimeAvailable_Click(object sender, EventArgs e)
        {

        }
    }
}