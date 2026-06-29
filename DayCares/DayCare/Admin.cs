using ComponentFactory.Krypton.Toolkit;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DayCare
{
    public partial class Admin : KryptonForm
    {
        private string currentView = "Parents"; 
        public Admin()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            dataLoad();
            addChild.Visible = false;
            label11.Visible = false;
            CareTakersId.Visible = false;
            parentlabel.ForeColor = Color.Purple;
            childrenLbl.ForeColor = Color.Black;
            caretakerLbl.ForeColor = Color.Black;
            bookingLbl.ForeColor = Color.Black;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void newData()
        {
            Table.ClearSelection();
            ID.Text = "";
            name.Text = "";
            Email.Text = "";
            Phone.Text = "";
            Password.Text = "";
            ChildNameTxt.Text = "";
            DobText.Text = "";
            pass.Text = "";
            idOfCareTakers.Text = string.Empty;


            CareTakersNameft.Text = "";
            CaretakersEmail.Text = "";
            CaretakersPhone.Text = "";
            CareTakersAddress.Text = "";
            caretakersFrom.Text = "";
            caretakersTo.Text = "";
            CareTakersFee.Text = "";
            Verified.Checked = false;
            NotVerified.Checked = false;
            idOfCareTakers.Visible = false;
            
            //in the booking view
            paid.Checked = false;
            unpaid.Checked = false;
            pending.Checked = false;
            accepted.Checked = false;
            cancelled.Checked = false;
            nameB.Text = string.Empty;
            caretakersB.Text = string.Empty;
            childB.Text = string.Empty;
            dateB.Text = string.Empty;
            amountB.Text = string.Empty;
            fromB.Text = string.Empty;
            toB.Text = string.Empty;
        }


        private void dataLoad()
        {
            String Query = "SELECT * FROM daycare_db.parents";
            DataTable dt = DataAccess.getData(Query);
            Table.AutoGenerateColumns = false;
            Table.DataSource = dt;
            Table.Refresh();
            Table.ClearSelection();
        }

        private void childrenDataLoad()
        {
            string Query = "SELECT c.ChildID, c.Name AS ChildName, c.DateOfBirth, c.Gender, p.Name AS ParentNameInChild FROM children c LEFT JOIN parents p ON c.ParentID = p.ParentID;";

            DataTable dt = DataAccess.getData(Query);
            Table.AutoGenerateColumns = false;
            Table.DataSource = dt;
            Table.Refresh();
            Table.ClearSelection();
        }

        private void caretakersDataLoad()
        {
            string Query = "SELECT * FROM caretakers";
            DataTable dt = DataAccess.getData(Query);
            Table.AutoGenerateColumns = false;
            Table.DataSource = dt;
            Table.Refresh();
            Table.ClearSelection();
        }

        private void bookingDataLoad()
        {
            string Query = $@"Select
                            b.BookingID, p.Name AS ParentsName, ch.Name AS ChildName, c.Name AS CaretakersName, b.Date, pay.Amount, pay.Status AS PaymentStatus, b.TimeFrom, b.TimeTo, b.Status AS BookingStatus
                            From bookings b 
                            JOIN parents p ON b.ParentID = p.ParentID
                            JOIN children ch ON b.ChildID = ch.ChildID
                            JOIN caretakers c ON b.CaretakerID = c.CaretakerID
                            JOIN payments pay ON b.BookingID = pay.BookingID
                            order by b.BookingID desc";

            DataTable dt = DataAccess.getData(Query);
            Table.AutoGenerateColumns = false;
            Table.DataSource = dt;
            Table.Refresh();
            Table.ClearSelection();

        }

        private void NewButton(object sender, EventArgs e)
        {
            if (currentView == "Parents")
            {
                newData();
                addChild.Visible = false;
                label11.Visible = false;
            }
            else if (currentView == "Children")
            {
                newData();
                MessageBox.Show("New Child can be inserted only parents section", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if(currentView == "CareTakers")
            {
                addChild.Visible = false;
                label11.Visible = false;
                newData();
            }
        }

        private void setVisiblecolumns(string Table)
        { 
            foreach(DataGridViewColumn column in this.Table.Columns)
            {
                column.Visible = false;
            }
            this.Table.ColumnHeadersHeight = 35;

            if (Table == "Parents")
            {
                this.Table.Columns["dgvId"].Visible = true;
                this.Table.Columns["dgvName"].Visible = true;
                this.Table.Columns["dgvEmail"].Visible = true;
                this.Table.Columns["dgvPhone"].Visible = true;
                
            }

            else if(Table == "Children")
            {
                this.Table.Columns["ChildID"].Visible = true;
                this.Table.Columns["ChildName"].Visible = true;
                this.Table.Columns["DateOfBirth"].Visible = true;
                this.Table.Columns["Gender"].Visible = true;
                this.Table.Columns["ParentNameInChild"].Visible = true;
            }

           else if (Table == "Caretakers")
            {
                this.Table.Columns["CaretakerID"].Visible = true;
                this.Table.Columns["CaretakerName"].Visible = true;
                this.Table.Columns["CaretakerEmail"].Visible = true;
               this.Table.Columns["PhoneNumberOfCareTaker"].Visible = true;
               this.Table.Columns["CareTakerAddress"].Visible = true;
                this.Table.Columns["AvailableFrom"].Visible = true;
                this.Table.Columns["AvailableTo"].Visible = true;
                this.Table.Columns["FeePerHour"].Visible = true;
                this.Table.Columns["IsVerified"].Visible = true;
                
            }

            else if(Table == "Booking")
            {
                this.Table.Columns["BookingID"].Visible = true;
                this.Table.Columns["ParentsName"].Visible = true;
                this.Table.Columns["CaretakersName"].Visible = true;
                this.Table.Columns["Date"].Visible = true;
                this.Table.Columns["PaymentStatus"].Visible = true;
                this.Table.Columns["BookingStatus"].Visible = true;
                this.Table.ColumnHeadersHeight = 50;
            }
        }

      
        private void ChildrenBtn_Click(object sender, EventArgs e)
        {
            setVisiblecolumns("Children");
            currentView = "Children";
            newData();
            panel1.Visible = true;
            addChild.Visible = false;
            label11.Visible = false;
            pictureBox1.Visible = false;
            label8.Visible = false;
            CareTakersId.Visible = false;
            panel2.Visible = false;
            childrenDataLoad();

            // show Child controls
           
            ChildNameTxt.Visible = true;
            dobLbl.Visible = true;
            DobText.Visible = true;
            GenderLbl.Visible = true;
            GenderRadio.Visible = true;
            label10.Visible = true;

            panel5.Visible = false;
            panel4.Visible = false;


            parentlabel.ForeColor = Color.Black;
            childrenLbl.ForeColor = Color.Purple;
            caretakerLbl.ForeColor = Color.Black;
            bookingLbl.ForeColor = Color.Black;




            // Hide Parent controls
            ID.Visible = false;
            name.Visible = false;
            Email.Visible = false;
            Phone.Visible = false;
            label7.Visible = false;
            Password.Visible = false;
            label6.Visible = false; 
            label5.Visible = false; 
            showPass.Visible = false;
            label3.Visible = false;
        }

        private void ParentsBtn_Click(object sender, EventArgs e)
        {
            setVisiblecolumns("Parents");
            currentView = "Parents";
            dataLoad();
            newData();
            panel1.Visible = true;
            addChild.Visible = false;
            label11.Visible = false;
            pictureBox1.Visible = true;
            label8.Visible = true;
            label12.Visible = false;
            label12.Visible = false;
            panel2.Visible = false;

            panel2.Visible = false;
            panel5.Visible = false;
            panel4.Visible = false;


            parentlabel.ForeColor = Color.Purple;
            childrenLbl.ForeColor = Color.Black;
            caretakerLbl.ForeColor = Color.Black;
            bookingLbl.ForeColor = Color.Black;

            //Hide Child controls
            CareTakersId.Visible = false;
            ChildNameTxt.Visible = false;
            dobLbl.Visible = false;
            DobText.Visible = false;
            GenderLbl.Visible = false;
            GenderRadio.Visible = false;
            label10.Visible = false;

            // Show Parent columns
            ID.Visible = true;
            name.Visible = true;
            Email.Visible = true;
            Phone.Visible = true;
            label7.Visible = true;
            Password.Visible = true;
            label6.Visible = true;
            label5.Visible = true;
            showPass.Visible = true;
            label3.Visible = true;
        }

        private void CaretakersBtn_Click(object sender, EventArgs e)
        {
            setVisiblecolumns("Caretakers");
            currentView = "CareTakers";
            newData();
            idOfCareTakers.Visible = false;
            caretakersDataLoad();

            addChild.Visible = false;
            label11.Visible = false;
            panel1.Visible = false;
            label10.Visible = false;
            label3.Visible = false;
            pictureBox1.Visible = true;
            label8.Visible = true;
            label12.Visible = true;
            panel2.Visible = true;

            panel5.Visible = false;
            panel4.Visible = false;

            parentlabel.ForeColor = Color.Black;
            childrenLbl.ForeColor = Color.Black;
            caretakerLbl.ForeColor = Color.Purple;
            bookingLbl.ForeColor = Color.Black;

        }
        string currentBookingId = string.Empty;

        private void BookingsBtn_Click(object sender, EventArgs e)
        {
            setVisiblecolumns("Booking");
            currentView = "Booking";
            bookingDataLoad();
            newData();
            panel2.Visible = false;
            panel1.Visible = false;
            panel5.Visible = true;
            panel4.Visible = true;
            label12.Visible = false;
            label10.Visible = false;
            label10.Visible = false;
            pictureBox1.Visible = false;
            label8.Visible = false;
            addChild.Visible = false;
            label11.Visible = false;


            parentlabel.ForeColor = Color.Black;
            childrenLbl.ForeColor = Color.Black;
            caretakerLbl.ForeColor = Color.Black;
            bookingLbl.ForeColor = Color.Purple;

        }

        int parentID = -1;
        private void Parents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            

            if (currentView == "Parents")
            {
                addChild.Visible = true;
                label11.Visible = true;
               // MessageBox.Show(Parents.Rows[e.RowIndex].Cells[0].ToString());
                ID.Text = Table.Rows[e.RowIndex].Cells[0].Value.ToString();
                parentID = Convert.ToInt32(ID.Text);
                ID.Visible = true;
                name.Text = Table.Rows[e.RowIndex].Cells[1].Value.ToString();
                Email.Text = Table.Rows[e.RowIndex].Cells[2].Value.ToString();
                Phone.Text = Table.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
            else if (currentView == "Children")
            {

                addChild.Visible = false;
                label11.Visible = false;
                CareTakersId.Visible = true;
                CareTakersId.Text = Table.Rows[e.RowIndex].Cells[4].Value.ToString();
                ChildNameTxt.Text = Table.Rows[e.RowIndex].Cells[5].Value.ToString();
                DobText.Text = Table.Rows[e.RowIndex].Cells[6].Value.ToString();

                string Gender = Table.Rows[e.RowIndex].Cells[7].Value.ToString();
                if (Gender == "Male")
                    Male.Checked = true;
                else if (Gender == "Female")
                    Female.Checked = true;
            }

            else if (currentView == "CareTakers")
            {
                try
                {
                idOfCareTakers.Text = Table.Rows[e.RowIndex].Cells[9].Value.ToString();
                idOfCareTakers.Visible = true;
                CareTakersNameft.Text = Table.Rows[e.RowIndex].Cells[10].Value.ToString();
                CaretakersEmail.Text = Table.Rows[e.RowIndex].Cells[11].Value.ToString();
                CaretakersPhone.Text = Table.Rows[e.RowIndex].Cells[12].Value.ToString();
                CareTakersAddress.Text = Table.Rows[e.RowIndex].Cells[13].Value.ToString();
                caretakersFrom.Text = Table.Rows[e.RowIndex].Cells[14].Value.ToString();
                caretakersTo.Text = Table.Rows[e.RowIndex].Cells[15].Value.ToString();
                
                CareTakersFee.Value = Convert.ToDecimal(Table.Rows[e.RowIndex].Cells[16].Value);
                }

                catch (Exception ex)
                {

                }

                string verify = Table.Rows[e.RowIndex].Cells[17].Value.ToString();
                

                if (verify == "True")
                {
                    Verified.Checked = true;
                }
                else if (verify == "False")
                {
                    NotVerified.Checked = true;
                }
            }

            else if (currentView == "Booking")
            {
                idB.Text = Table.Rows[e.RowIndex].Cells[18].Value.ToString();
                idB.Visible = true;
                currentBookingId = idB.Text;
                nameB.Text = Table.Rows[e.RowIndex].Cells[19].Value.ToString();
                //childB.Text = Table.Rows[e.RowIndex].Cells[20].Value.ToString();
                caretakersB.Text = Table.Rows[e.RowIndex].Cells[20].Value.ToString();
                dateB.Text = Table.Rows[e.RowIndex].Cells[21].Value.ToString();
                //amountB.Text = Table.Rows[e.RowIndex].Cells[23].Value.ToString();
                //fromB.Text = Table.Rows[e.RowIndex].Cells[24].Value.ToString();
                //toB.Text = Table.Rows[e.RowIndex].Cells[25].Value.ToString();
                string paymentStatus = Table.Rows[e.RowIndex].Cells[22].Value.ToString();
                string bookingStatus = Table.Rows[e.RowIndex].Cells[23].Value.ToString();

                if(paymentStatus == "Paid")
                {
                    paid.Checked = true;
                }
                else if (paymentStatus == "Unpaid")
                {
                    unpaid.Checked = true;
                }
                
                if(bookingStatus == "Pending")
                {
                    pending.Checked = true;
                }
                else if (bookingStatus == "Accepted")
                {
                    accepted.Checked = true;
                }
                else if (bookingStatus == "Cancelled")
                {
                    cancelled.Checked = true;
                }

                setOtherBookingText(currentBookingId);
            }
        }

        public void setOtherBookingText(string currentBookingId)
        {
            int bookingId = Convert.ToInt32(currentBookingId);
            string Query = $@"Select
                            b.BookingID, p.Name AS ParentsName, ch.Name AS ChildName, c.Name AS CaretakersName, b.Date, pay.Amount, pay.Status AS PaymentStatus, b.TimeFrom, b.TimeTo, b.Status AS BookingStatus
                            From bookings b 
                            JOIN parents p ON b.ParentID = p.ParentID
                            JOIN children ch ON b.ChildID = ch.ChildID
                            JOIN caretakers c ON b.CaretakerID = c.CaretakerID
                            JOIN payments pay ON b.BookingID = pay.BookingID 
                            Where b.BookingID = '{bookingId}'
                            order by b.BookingID desc";

            DataTable dt = DataAccess.getData(Query);

            if (dt != null && dt.Rows.Count > 0)
            {
               
                childB.Text = dt.Rows[0]["ChildName"].ToString();
                dateB.Text = dt.Rows[0]["Date"].ToString();
                amountB.Text = dt.Rows[0]["Amount"].ToString();
                fromB.Text = dt.Rows[0]["TimeFrom"].ToString();
                toB.Text = dt.Rows[0]["TimeTo"].ToString();
            } 
        }


        private void DeleteButton(object sender, EventArgs e)
        {
            //Delete Parent information
            if (currentView == "Parents")
            {
                string id = ID.Text;
                addChild.Visible = false;
                label11.Visible = false;
                if (id == string.Empty)
                {
                    MessageBox.Show("Please select a parent to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var result = MessageBox.Show("Are you sure you want to delete this parent?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                var query = $"DELETE FROM daycare_db.parents WHERE parentID = {id}";
                if (DataAccess.ExecuteQuery(query))
                {
                    MessageBox.Show("Parent deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.dataLoad();
                    this.newData();
                }
                else
                {
                    MessageBox.Show("Failed to delete parent.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            //Delete Child information
            else if (currentView == "Children")
            {
                string ChildID = CareTakersId.Text;
                if (ChildID == string.Empty) {
                    MessageBox.Show("Please select a child to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var result = MessageBox.Show("Are you sure you want to delete this child?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    return;
                }

                var query = $"DELETE FROM daycare_db.children WHERE ChildID = {ChildID}";
                if (DataAccess.ExecuteQuery(query))
                {
                    MessageBox.Show("Child deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.childrenDataLoad();
                    this.newData();
                }
                else
                {
                    MessageBox.Show("Failed to delete child.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            //Delete CareTakers information
            else if (currentView == "CareTakers")
            {
                string id = idOfCareTakers.Text;
                if (id == string.Empty)
                {
                    MessageBox.Show("Please select any row to delete", "Error", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                }
                var reuslt = MessageBox.Show("Are you sure to delete this caretakes?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (reuslt == DialogResult.No)
                {
                    return;
                }
                var query = $"DELETE FROM daycare_db.caretakers WHERE CaretakerID = {id}";
                if (DataAccess.ExecuteQuery(query) == true)
                {
                    MessageBox.Show("Caretakers deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.newData();
                    this.caretakersDataLoad();
                }
                else
                {
                    MessageBox.Show("Failed to delete caretakers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            //Delete Booking Indormation
            else if (currentView == "Booking")
            {
                int bookingId = Convert.ToInt32(idB.Text);
                if(idB.Text  == string.Empty)
                {
                    MessageBox.Show("Please Select a Booking Id to delete booking information", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                var result = MessageBox.Show("Are you sure to delete this Booking?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    return;
                }

                string query = $"DELETE FROM `daycare_db`.`payments` WHERE (`PaymentID` = '{bookingId}')";
                if(DataAccess.ExecuteQuery(query) == true)
                {
                    MessageBox.Show("Deleted Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    bookingDataLoad();
                    newData();
                    return;
                }
                else
                {
                    MessageBox.Show("Failed to delete", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            
        }
        private void SaveButton(object sender, EventArgs e)
        {
            // Save Parent information
            if (currentView == "Parents")
            {
                string id = ID.Text;
                string parentName = name.Text;
                string email = Email.Text;
                string phone = Phone.Text;
                string password = Password.Text;
                addChild.Visible = false;
                label11.Visible = false;

                string query = string.Empty;

                if (parentName == string.Empty || email == string.Empty || phone == string.Empty)
                {
                    MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (email == "" || email == "Email" || email.Contains("@") == false || email.EndsWith(".com") == false ||
                   email.Contains(".") == false || email.Any(char.IsUpper) == true)
                {
                    MessageBox.Show("Please enter your email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (phone.Length != 11 || phone.Any(char.IsLetter) == true || !phone.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter a valid Bangladeshi phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }



                // Insert logic
                if (id == string.Empty)
                {
                    if (password == string.Empty)
                    {
                        MessageBox.Show("Please enter a password for new insert user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (password.Length <= 8 || password.Any(char.IsLower) == false || password.Any(char.IsUpper) == false)
                    {
                        MessageBox.Show("Password must be at least 8 characters and contain uppercase, lowercase.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    var result = MessageBox.Show("Are your sure to new insert the user?", "Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }

                    query = $"INSERT INTO `daycare_db`.`parents` (`Name`, `Email`, `Password`, `Phone`) VALUES ('{parentName}', '{email}', '{password}', '{phone}')";
                }

                // Update Logic
                else
                {
                    if (password != string.Empty)
                    {
                        if (password.Length < 8 || password.Any(char.IsLower) == false || password.Any(char.IsUpper) == false)
                        {
                            MessageBox.Show("Password must be at least 8 characters and contain uppercase, lowercase.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        var result = MessageBox.Show("Are your sure to update this imformation?", "Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.No)
                        {
                            return;
                        }

                        query = $"UPDATE `daycare_db`.`parents` SET `Name` = '{parentName}', `Email` = '{email}', `Password` = '{password}', `Phone` = '{phone}' WHERE (`ParentID` = '{id}');";
                    }
                    else
                    {
                        var result = MessageBox.Show("Are your sure to update this imformation?", "Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.No)
                        {
                            return;
                        }

                        query = $"UPDATE `daycare_db`.`parents` SET `Name` = '{parentName}', `Email` = '{email}', `Phone` = '{phone}' WHERE (`ParentID` = '{id}');";
                    }
                }

               

                if (DataAccess.ExecuteQuery(query) == false)
                {
                    return;
                }
                MessageBox.Show("Data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.dataLoad();
                this.newData();
            }


            // Save Child information
            else if (currentView == "Children")
            {
                string childID = CareTakersId.Text;
                string childName = ChildNameTxt.Text;
          
                string gender = string.Empty;
                DateTime dt;
                string formattedDate = string.Empty;
                try
                {
                    dt = Convert.ToDateTime(DobText.Text);
                    var days = (DateTime.Now - dt).TotalDays;
                    int age = (int)(days / 365.25);
                    formattedDate = dt.ToString("yyyy-MM-dd");

                }
                catch (FormatException)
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

                    string query = $" UPDATE `daycare_db`.`children` SET `Name` = '{childName}', `DateOfBirth` = '{formattedDate}', `Gender` = '{gender}' WHERE `ChildID` = {childID}";

                    if(DataAccess.ExecuteQuery(query) == true)
                    {
                       MessageBox.Show("Child information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.childrenDataLoad();
                        this.newData();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update child information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }


                }
            }

            //Save CareTakers Information
            // shokale check korbo

            else if(currentView == "CareTakers")
            {
                string id = idOfCareTakers.Text;
                string name = CareTakersNameft.Text;
                string email = CaretakersEmail.Text;
                string phone = CaretakersPhone.Text;
                string password = pass.Text;

               // MessageBox.Show(password);
                string address = CareTakersAddress.Text;
               //aikhane thik kora lagbe
/*
                string availableFrom = caretakersFrom.Text;
                string availableTo = caretakersTo.Text;*/

                DateTime dt, dt2;
                string availableFrom = string.Empty;
                string availableTo = string.Empty;
                try
                {
                    dt = Convert.ToDateTime(caretakersFrom.Text);
                    dt2 = Convert.ToDateTime(caretakersTo.Text);
                    availableFrom = dt.ToString("HH:mm:ss");
                    availableTo = dt2.ToString("HH:mm:ss");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Please enter a valid date in the format: yyyy-MM-dd", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                // formattedDate = dt.ToString("yyyy-MM-dd");
                //string fee = CareTakersFee.Value.ToString();
                string fee = ((int)CareTakersFee.Value).ToString(); // if your column is INT

                string isVerified = Verified.Checked ? "1" : "0";

                if (name == string.Empty || email == string.Empty || phone == string.Empty)
                {
                    MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (email == "" || email == "Email" || email.Contains("@") == false || email.EndsWith(".com") == false ||
                   email.Contains(".") == false || email.Any(char.IsUpper) == true)
                {
                    MessageBox.Show("Please enter your email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (phone.Length != 11 || phone.Any(char.IsLetter) == true || !phone.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter a valid Bangladeshi phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var query = string.Empty;
                // Insert logic
                if (id == string.Empty)
                {
                    if (password == string.Empty)
                    {
                        MessageBox.Show("Please enter a password for new insert user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (password.Length <= 8 || password.Any(char.IsLower) == false || password.Any(char.IsUpper) == false)
                    {
                        MessageBox.Show("Password must be at least 8 characters and contain uppercase, lowercase.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    var result = MessageBox.Show("Are your sure to new insert the user?", "Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }

                    query = $"INSERT INTO `daycare_db`.`caretakers` (`Name`, `Email`, `Password`, `Phone`, `Address`, `AvailableFrom`, `AvailableTo`, `FeePerHour`, `IsVerified`) VALUES ('{name}', '{email}', '{password}', '{phone}', '{address}', '{availableFrom}', '{availableTo}', '{fee}', '{isVerified}')";
                    

                }
                // Update Logic
                else
                {
                    if (password != string.Empty)
                    {
                        if (password.Length < 8 || password.Any(char.IsLower) == false || password.Any(char.IsUpper) == false)
                        {
                            MessageBox.Show("Password must be at least 8 characters and contain uppercase, lowercase.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        var result = MessageBox.Show("Are your sure to update this imformation?", "Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.No)
                        {
                            return;
                        }
                        //with password
                        query = $"UPDATE `daycare_db`.`caretakers` SET `Name` = '{name}', `Email`= '{email}', `Password` = '{password}', `Phone` = '{phone}', `Address` = '{address}', `AvailableFrom` = '{availableFrom}', `AvailableTo` = '{availableTo}', `FeePerHour` = '{fee}', `IsVerified` = '{isVerified}' WHERE (`CaretakerID` = '{id}')";
                    }
                    else
                    {
                        var result = MessageBox.Show("Are your sure to update this imformation?", "Confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.No)
                        {
                            return;
                        }
                        //without password
                        query = $"UPDATE `daycare_db`.`caretakers` SET `Name` = '{name}', `Email`= '{email}', `Phone` = '{phone}', `Address` = '{address}', `AvailableFrom` = '{availableFrom}', `AvailableTo` = '{availableTo}', `FeePerHour` = '{fee}', `IsVerified` = '{isVerified}' WHERE (`CaretakerID` = '{id}')";

                    }
                }



                if (DataAccess.ExecuteQuery(query) == false)
                {
                    return;
                }
                MessageBox.Show("Data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.caretakersDataLoad();
                this.newData();
            }

            //Save the Booking Information
            else if(currentView == "Booking")
            {
                string paymentStatus = string.Empty;
                string bookingStatus = string.Empty;
                int bookingId = Int32.Parse(idB.Text);
                if (paid.Checked == true)
                {
                    paymentStatus = "Paid";
                }
                else if (unpaid.Checked == true)
                {
                    paymentStatus = "Unpaid";
                }

                if (pending.Checked == true)
                {
                    bookingStatus = "Pending";
                }
                else if(accepted.Checked == true)
                {
                    bookingStatus = "Accepted";
                }
                else if(cancelled.Checked == true)
                {
                    bookingStatus = "Cancelled";
                }

                //update the booking status
                string query1 = $"UPDATE `daycare_db`.`bookings` SET `Status` = '{bookingStatus}' WHERE (`BookingID` = '{bookingId}')";

                //update the payment satus 
                string query2 = $"UPDATE `daycare_db`.`payments` SET `Status` = '{paymentStatus}' WHERE (`BookingID` = '{bookingId}')";
                
                if(DataAccess.ExecuteQuery(query1) && DataAccess.ExecuteQuery(query2))
                {
                    MessageBox.Show("Booking information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.bookingDataLoad();
                    this.newData();
                }
                else
                {
                    MessageBox.Show("Failed to update booking information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        

         // Show Password Logic
         private void Password_TextChanged(object sender, EventArgs e)
         {
            Password.PasswordChar = showPass.Checked ? '\0' : '*';  
        }

        private void ChildNameTxt_TextChanged(object sender, EventArgs e)
        {
            pass.PasswordChar = passShow.Checked ? '\0' : '*';  
        }

   
        private void passTextChanged(object sender, EventArgs e)
        {
            pass.PasswordChar = passShow.Checked ? '\0' : '*';
        }

        private void insertChild(object sender, EventArgs e)
        {
            AddChildByAdmin addChildForm = new AddChildByAdmin(parentID);
            addChildForm.Visible = true;    
        }

        private void TimeAvailable_Click(object sender, EventArgs e)
        {
           var result = MessageBox.Show("Are you sure to logout?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(result == DialogResult.No)
            {
                return;
            }
            Login loginForm = new Login();
            loginForm.Visible = true;
            this.Close();
        }
    }
}