using ComponentFactory.Krypton.Toolkit;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.IO;


namespace DayCare
{
    public partial class Form1 : KryptonForm
    {

        private int parentId;
        int childId = 0;
        string userPassword = string.Empty;
        public Form1(int parentId)
        {
            InitializeComponent();
            this.parentId = parentId;
            LoadData();
            LoadProfilePic();
            dataLoadForCaretakers();
            editInformationPanel.Visible = false;
            myInformationPanel.Visible = false;
            caretakerFlowPanel.Visible = true;
            dataLoadForChildren();
            idOfChildren.Text = string.Empty;


            label34.ForeColor = Color.Black;
            Information.ForeColor = Color.Black;
            childrenLbl.ForeColor = Color.Black;
            caretakerLbl.ForeColor = Color.Purple;
            label12.ForeColor = Color.Purple;
            bookingLbl.ForeColor = Color.Black;
            label33.ForeColor = Color.Black;

            this.AutoScaleMode = AutoScaleMode.Dpi;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            string query = "SELECT * FROM caretakers Where IsVerified = 1";
            DataTable dt = DataAccess.getData(query);
            if (dt != null)
            {
                caretakerFlowPanel.Controls.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    CareTakerCard card = new CareTakerCard(parentId, childId);

                    card.setCaretakerId(Convert.ToInt32(row["CareTakerID"]));
                    card.SetName(row["Name"].ToString());
                    card.setFeePerHour(row["FeePerHour"].ToString());


                    string from = string.Empty;
                    string to = string.Empty;

                    try
                    {
                        TimeSpan AvailableFrom = (TimeSpan)row["AvailableFrom"];
                        TimeSpan AvailableTo = (TimeSpan)row["AvailableTo"];

                        DateTime dateFrom = DateTime.Today.Add(AvailableFrom);
                        DateTime dateTo = DateTime.Today.Add(AvailableTo);

                        from = dateFrom.ToString("hh: mm  tt");
                        to = dateTo.ToString("hh: mm tt");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Time error: " + ex.Message);
                    }


                    card.setAvailableTime(from + " - " + to);
                    card.getAvailableTime(from, to);

                    string path = row["ProfilePic"].ToString();
                    if (File.Exists(path))
                    {
                        card.setImage(Image.FromFile(path));
                    }


                    caretakerFlowPanel.Controls.Add(card);

                }
            }
        }

        public void LoadData()
        {
           
            var query = $"SELECT * FROM daycare_db.parents WHERE ParentID = {parentId}";
            DataTable dt = DataAccess.getData(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                name.Text = row["Name"].ToString();
                caretakersName.Text = row["Name"].ToString();
                id.Text = row["ParentID"].ToString();
                email.Text = row["Email"].ToString();
                number.Text = row["Phone"].ToString();

                nameTf.Text = row["Name"].ToString();
                emailTf.Text = row["Email"].ToString();
                numberTf.Text = row["Phone"].ToString();
                idParent.Text = row["ParentID"].ToString();

                userPassword = row["Password"].ToString();
            }
            else
            {
                MessageBox.Show("Parent not found");
            }
        }

        


        public void dataLoadForCaretakers()
        {
            var query = $@"SELECT
            b.BookingID,
            c.Name AS CaretakerName,
            b.Date AS BookingDate,
            b.TimeFrom,
            b.TimeTo,
            p.Amount,
            b.Status
            FROM bookings b
            Left JOIN payments p ON p.BookingID = b.BookingID
            JOIN caretakers c ON b.CaretakerID = c.CaretakerID
            WHERE b.ParentID = {parentId}
            ORDER BY b.Date DESC";
            
            DataTable dt = DataAccess.getData(query);
            caretakersTable.AutoGenerateColumns = false;
            caretakersTable.DataSource = dt;
            caretakersTable.ClearSelection();
            caretakersTable.Refresh();
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void profilepic_Click(object sender, EventArgs e)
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

        private void info_Click(object sender, EventArgs e)
        {
            myInformationPanel.Visible = true;
            caretakerFlowPanel.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            profile.Visible = false;
            editInformationPanel.Visible = true;

            alreadyBooked.Visible = false;

            label34.ForeColor = Color.Purple;
            Information.ForeColor = Color.Purple;
            childrenLbl.ForeColor = Color.Black;
            caretakerLbl.ForeColor = Color.Black;
            label12.ForeColor = Color.Black;
            bookingLbl.ForeColor = Color.Black;
            label33.ForeColor = Color.Black;
        }

        private void caretakersName_Click(object sender, EventArgs e)
        {

        }

        private void pic_Click(object sender, EventArgs e)
        {
            uploadProfilePic();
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
                    picture.Image = Image.FromFile(ofd.FileName);
                    prp.Image = Image.FromFile(ofd.FileName);

                    string query = $"UPDATE parents SET ProfilePic = '{ofd.FileName.Replace("\\", "\\\\")}' WHERE ParentID = {parentId}";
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
        private void LoadProfilePic()
        {
            string query = $"Select ProfilePic From parents Where ParentID = '{parentId}'";
            DataTable dt = DataAccess.getData(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                string path = dt.Rows[0]["ProfilePic"].ToString();
                if (File.Exists(path))
                {
                    profilepic.Image = Image.FromFile(path);
                    picture.Image = Image.FromFile(path);
                    prp.Image = Image.FromFile(path);
                }
            }
        }

        private void myInformationPanel_Paint(object sender, PaintEventArgs e)
        {

        }


        private void label2_Click(object sender, EventArgs e)
        {
            //idParent.Text = parentId.ToString();
        }

        private void editInformationPanel_Paint(object sender, PaintEventArgs e)
        {
            //idParent.Text = parentId.ToString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            //uploadProfilePic();
        }

        private void SaveInformation(object sender, EventArgs e)
        {
            string name = nameTf.Text;
            string email = emailTf.Text;
            string phn = numberTf.Text;
            string newPass = Password.Text;
            string oldPass = oldPassword.Text;


            if (name == "")
            {
                MessageBox.Show("Please enter your name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                nameTf.Focus();
                return;
            }

            if (phn == "" || phn.Length != 11 || phn.Any(char.IsLetter) == true || !phn.All(char.IsDigit))
            {
                MessageBox.Show("Please enter your valid Bangladeshi phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                numberTf.Focus();
                return;
            }

            if (email == "" || email.Contains("@") == false || email.EndsWith(".com") == false ||
                email.Contains(".") == false || email.Any(char.IsUpper) == true)
            {
                MessageBox.Show("Please enter your email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                emailTf.Focus();
                return;
            }
            var result1 = MessageBox.Show("Are you sure to update your information?", "Sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result1 == DialogResult.No)
            {
                return;
            }
            var queryWithoutPass = $"UPDATE `daycare_db`.`parents` SET `Name` = '{name}', `Email` = '{email}', `Phone` = '{phn}' WHERE (`ParentID` = '{parentId}')";
            if (newPass == string.Empty && oldPass == string.Empty)
            {
                if (DataAccess.ExecuteQuery(queryWithoutPass) == true)
                {
                    MessageBox.Show("Information Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Failed to update information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            else
            {
                if (oldPass != userPassword)
                {
                    MessageBox.Show("Invalid Password Given", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (newPass.Length <= 8 || newPass.Any(char.IsLower) == false || newPass.Any(char.IsUpper) == false)
                {
                    MessageBox.Show("Password must be at least 8 characters and contain uppercase, lowercase.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Password.Focus();
                    return;
                }

                var result = MessageBox.Show("Are you sure to update your information?", "Sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return;
                }

                var queryWithPass = $"UPDATE `daycare_db`.`parents` SET `Name` = '{name}', `Email` = '{email}', `Password` = '{newPass}', `Phone` = '{phn}' WHERE (`ParentID` = '{parentId}')";

                if (DataAccess.ExecuteQuery(queryWithPass) == true)
                {
                    MessageBox.Show("Information Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Failed to update information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

        }

        private void Password_TextChanged(object sender, EventArgs e)
        {
            Password.PasswordChar = '\0';
            oldPassword.PasswordChar = '\0';

            if (showPass.Checked == true)
            {

                Password.PasswordChar = '\0';
                oldPassword.PasswordChar = '\0';
            }
            else
            {
                Password.PasswordChar = '*';
                oldPassword.PasswordChar = '*';

            }
        }
        private void showPass_CheckedChanged(object sender, EventArgs e)
        {
            if (showPass.Checked == true)
            {

                Password.PasswordChar = '\0';
                oldPassword.PasswordChar = '\0';
            }
            else
            {
                Password.PasswordChar = '*';
                oldPassword.PasswordChar = '*';

            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            editInformationPanel.Visible = true;
        }

        private void panelclose(object sender, EventArgs e)
        {
            caretakerFlowPanel.Visible = true;
            panel3.Visible = false;
            myInformationPanel.Visible = false;
            profile.Visible = true;
            panel2.Visible = true;
            alreadyBooked.Visible = false;
        }

        private void availabeCaretakers_Click(object sender, EventArgs e)
        {
            caretakerFlowPanel.Visible = true;
            panel3.Visible = false;
            myInformationPanel.Visible = false;
            profile.Visible = true;
            panel2.Visible = true;
            alreadyBooked.Visible = false;
            panel3.Visible = false;


            label34.ForeColor = Color.Black;
            Information.ForeColor = Color.Black;
            childrenLbl.ForeColor = Color.Black;
            caretakerLbl.ForeColor = Color.Purple;
            label12.ForeColor = Color.Purple;
            bookingLbl.ForeColor = Color.Black;
            label33.ForeColor = Color.Black;
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            caretakerFlowPanel.Visible = true;
            editInformationPanel.Visible = false;
            panel2.Visible = true;
            profile.Visible = true;
            myInformationPanel.Visible = false;
        }

        private void dataLoadForChildren()
        {
            var query = $"SELECT * FROM daycare_db.children where ParentID = '{parentId}'";
            DataTable dt = DataAccess.getData(query);
            ChildrenTable.AutoGenerateColumns = false;
            ChildrenTable.DataSource = dt;
            ChildrenTable.Refresh();
            ChildrenTable.ClearSelection();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ChildrenTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            idOfChildren.Text = ChildrenTable.Rows[e.RowIndex].Cells[0].Value.ToString();
            idOfChildren.Visible = true;
            ChildNameTxt.Text = ChildrenTable.Rows[e.RowIndex].Cells[1].Value.ToString();
            DobText.Text = ChildrenTable.Rows[e.RowIndex].Cells[2].Value.ToString();
            string gender = ChildrenTable.Rows[e.RowIndex].Cells[3].Value.ToString();

            if (gender == "Male")
            {
                Male.Checked = true;
            }
            else if (gender == "Female")
            {
                Female.Checked = true;
            }
        }
        public void newData()
        {
            idOfChildren.Text = "";
            idOfChildren.Visible = false;
            ChildNameTxt.Text = "";
            DobText.Text = "";
            Male.Checked = false;
            Female.Checked = false;
        }
        private void pictureBox9_Click(object sender, EventArgs e)
        {
            newData();
        }

        private void label21_Click(object sender, EventArgs e)
        {
            newData();
        }

        private void deleteData(object sender, EventArgs e)
        {
            string ChildID = idOfChildren.Text;
            if (ChildID == string.Empty)
            {
                MessageBox.Show("Please select a child to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show("Are you sure to delete this child?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }

            var query = $"DELETE FROM daycare_db.children WHERE ChildID = {ChildID}";
            if (DataAccess.ExecuteQuery(query))
            {
                MessageBox.Show("Child deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.dataLoadForChildren();
                this.newData();
            }
            else
            {
                MessageBox.Show("Failed to delete child.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Update(object sender, EventArgs e)
        {
            string childID = idOfChildren.Text;
            string childName = ChildNameTxt.Text;

            string gender = string.Empty;
            DateTime dt;
            string formattedDate = string.Empty;
            try
            {
                dt = Convert.ToDateTime(DobText.Text);
                formattedDate = dt.ToString("yyyy-MM-dd");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Please enter a valid date in the format: yyyy-MM-dd", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Male.Checked == true)
            {
                gender = "Male";
            }
            else if (Female.Checked == true)
            {
                gender = "Female";
            }

            if (childName == string.Empty || gender == string.Empty)
            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            //update logic
           if (childID != string.Empty)
            {
                var result = MessageBox.Show("Are your sure to update this child information?", "Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }
                MessageBox.Show ("Updating child information...", "Please wait" , MessageBoxButtons.OK, MessageBoxIcon.Information);
                string query = $" UPDATE `daycare_db`.`children` SET `Name` = '{childName}', `DateOfBirth` = '{formattedDate}', `Gender` = '{gender}' WHERE `ChildID` = {childID}";

                if (DataAccess.ExecuteQuery(query) == true)
                {
                    MessageBox.Show("Child information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.dataLoadForChildren();
                    this.newData();
                }
                else
                {
                    MessageBox.Show("Failed to update child information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            //Insert Logic

            if (childID == string.Empty)
            {
                MessageBox.Show("Adding child...", "Please wait", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string query = $"INSERT INTO `daycare_db`.`children` (`ParentID`, `Name`, `DateOfBirth`, `Gender`) VALUES ('{parentId}', '{childName}', '{formattedDate}', '{gender}')";
                if (DataAccess.ExecuteQuery(query) == true)
                {
                    MessageBox.Show("Child added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                }
                else
                {
                    MessageBox.Show("Failed to add child. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                dataLoadForChildren();
            }

        }

        private void pictureBox9_Click_1(object sender, EventArgs e)
        {
            newData();
        }

        private void Children_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;
            myInformationPanel.Visible = false;
            profile.Visible = true;
            editInformationPanel.Visible = false;
            alreadyBooked.Visible = false;
            dataLoadForChildren();


            label34.ForeColor = Color.Black;
            Information.ForeColor = Color.Black;
            childrenLbl.ForeColor = Color.Purple;
            caretakerLbl.ForeColor = Color.Black;
            label12.ForeColor = Color.Black;
            bookingLbl.ForeColor = Color.Black;
            label33.ForeColor = Color.Black;
        }

        private void bookings_Click(object sender, EventArgs e)
        {
            alreadyBooked.Visible = true;
            myInformationPanel.Visible = false;
            profile.Visible = true;
            editInformationPanel.Visible = false;
            panel3.Visible = false;
            caretakerFlowPanel.Visible = false;
            panel2.Visible = false;
            caretakersTable.Visible = true;
            dataLoadForCaretakers();
            // book.Visible = true;


            label34.ForeColor = Color.Black;
            Information.ForeColor = Color.Black;
            childrenLbl.ForeColor = Color.Black;
            caretakerLbl.ForeColor = Color.Black;
            label12.ForeColor = Color.Black;
            bookingLbl.ForeColor = Color.Purple;
            label33.ForeColor = Color.Purple;
        }

        string bookingId;
        string currentStatus = "Pending";
        private void label23_Click(object sender, EventArgs e)
        {

        }
        
        private void caretakersTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            { 
                return;
            }

                bookingId = caretakersTable.Rows[e.RowIndex].Cells[0].Value.ToString();
                sazid.Text = caretakersTable.Rows[e.RowIndex].Cells[1].Value.ToString();
                date.Text = caretakersTable.Rows[e.RowIndex].Cells[2].Value.ToString();
                from.Text = caretakersTable.Rows[e.RowIndex].Cells[3].Value.ToString();
                to.Text = caretakersTable.Rows[e.RowIndex].Cells[4].Value.ToString();
                Money.Text = caretakersTable.Rows[e.RowIndex].Cells[5].Value.ToString();

                sazid.Visible = true;
                from.Visible = true;
                date.Visible = true;
                from.Visible = true;
                to.Visible = true;
                Money.Visible = true;

                string status = caretakersTable.Rows[e.RowIndex].Cells[6].Value.ToString();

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
                else if(status == "Cancelled")
                {
                    cancelled.Checked = true;
                    currentStatus = "Cancelled";
            }
            
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            string status = "Pending";
            int BookingId = Int32.Parse(bookingId);
           
            if (pending.Checked == true)
            {
                if (currentStatus == "Pending")
                {
                    MessageBox.Show("This booking is already in pending status", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (currentStatus == "Accepted")
                {
                    MessageBox.Show("This booking is already accepted, you cannot change it to pending", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (currentStatus == "Cancelled")
                {
                    MessageBox.Show("This booking is already cancelled, you cannot change it to pending", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                dataLoadForCaretakers();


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
                if (currentStatus == "Accepted")
                {
                    MessageBox.Show("This booking is already accepted. You cannot update it.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (currentStatus == "Cancelled")
                {
                    MessageBox.Show("This booking is already cancelled. You cannot update it. Please delete this proposal.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                dataLoadForCaretakers();

            }
            if (cancelled.Checked == true)
            {

                if (currentStatus == "Accepted")
                {
                    MessageBox.Show("You cannot cancel a booking that is already accepted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (currentStatus == "Pending")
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
                dataLoadForCaretakers();
                newData();
                return;
            }
            else
            {
                MessageBox.Show("Failed to update booking status", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void deletecaretakerInformation(object sender, EventArgs e)
        {
            
            if(currentStatus == "Accepted")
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
                dataLoadForCaretakers();
                newData();
                return;
            }
            else
            {
                MessageBox.Show("Failed to delete booking", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void alreadyBooked_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TimeAvailable_Click(object sender, EventArgs e)
        {

        }
    }
}

