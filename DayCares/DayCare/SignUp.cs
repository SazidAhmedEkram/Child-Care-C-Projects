using ComponentFactory.Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DayCare
{
    public partial class close : KryptonForm
       
    {
        
        public close()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void close_Load(object sender, EventArgs e)
        {
            name.Focus();
        }

       
      

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        
        private void sup_Click(object sender, EventArgs e)
        {
            String Name = name.Text;
            String Email = email.Text;
            String Password = password.Text;
            String Phone = number.Text;
            string ConfirmPassword = cpassword.Text;

            if (Name == "" || Name == "Your Name" || Name == "Name" || Name == "Your")
            {
                MessageBox.Show("Please enter your name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                name.Focus();
                return;
            }

            if (Phone == "" || Phone == "Phone Number" || Phone.Length != 11 || Phone.Any(char.IsLetter) == true || !Phone.All(char.IsDigit))
            {
                MessageBox.Show("Please enter your valid Bangladeshi phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                number.Focus();
                return;
            }

            if (Email == "" || Email == "Email" || Email.Contains("@") == false || Email.EndsWith(".com") == false ||
                Email.Contains(".") == false || Email.Any(char.IsUpper) == true)
            {
                MessageBox.Show("Please enter your email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                email.Focus();
                return;
            }

            if (Password == "" || Password == "Password")
            {
                MessageBox.Show("Please enter your password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                password.Focus();
                return;
            }

            if (Password.Length <= 8 || Password.Any(char.IsLower) == false || Password.Any(char.IsUpper) == false)
            {
                MessageBox.Show("Password must be at least 8 characters and contain uppercase, lowercase.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                password.Focus();
                return;
            }

            if (ConfirmPassword == "" || ConfirmPassword == "Confirm Password" || ConfirmPassword != Password)
            {
                MessageBox.Show("Please confirm your password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cpassword.Focus();
                return;
            }

            if (!parents.Checked && !caretaker.Checked)
            {
                MessageBox.Show("Please select a role (Parent or Caretaker).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (parents.Checked == true)
            {
                string Query = $"INSERT INTO PARENTS (NAME, EMAIL, PASSWORD, PHONE) VALUES ('{Name}', '{Email}', '{Password}', '{Phone}');";
                DataAccess.ExecuteQuery(Query);
                MessageBox.Show("You have successfully signed up as a parent.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if (caretaker.Checked == true)
            {
                string Query = $"INSERT INTO CARETAKERS (NAME, EMAIL, PASSWORD, PHONE) VALUES ('{Name}', '{Email}', '{Password}', '{Phone}');";
                DataAccess.ExecuteQuery(Query);
                MessageBox.Show("You have successfully signed up as a caretaker.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Login login = new Login();
            login.Visible = true;
            this.Hide();
        }

        private void login_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Visible = true;
            this.Hide();
        }

        private void name_Enter(object sender, EventArgs e)
        {
            if(name.Text == "Your Name" || name.Text == "Name" || name.Text == "Your")
            {
                name.Text = "";
            }
        }

        private void name_Leave(object sender, EventArgs e)
        {
            if(name.Text == "")
            {
                name.Text = "Your Name";
            }
        }

        private void number_Enter(object sender, EventArgs e)
        {
            if(number.Text == "Phone Number")
            {
               number.Text = "";
            }
        }

        private void number_Leave(object sender, EventArgs e)
        {
            if (number.Text == "")
            {
                number.Text = "Phone Number";
            }
        }

        private void email_Enter(object sender, EventArgs e)
        {
            if (email.Text == "Email")
            {
                email.Text = "";
            }
        }

        private void email_Leave(object sender, EventArgs e)
        {
            if (email.Text == "")
            {
                email.Text = "Email";
            }
        }

        private void password_Enter(object sender, EventArgs e)
        {
            if(password.Text == "Password")
            {
                password.Text = "";
                password.PasswordChar = showPass.Checked ? '\0' : '*';
            }
        }

        private void password_Leave(object sender, EventArgs e)
        {
            if(password.Text == "")
            {
                password.Text = "Password";
                password.PasswordChar = '\0';
            }
        }

        private void cpassword_Enter(object sender, EventArgs e)
        {
            if(cpassword.Text =="Confirm Password")
            {
                cpassword.Text = "";
                cpassword.PasswordChar = showPass.Checked ? '\0' : '*';
            }
        }

        private void cpassword_Leave(object sender, EventArgs e)
        {
            if(cpassword.Text == "")
            {
                cpassword.Text = "Confirm Password";
                cpassword.PasswordChar = '\0';
            }
        }

        private void close_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void showPass_CheckedChanged(object sender, EventArgs e)
        {
            if (password.Text != "Password")
                password.PasswordChar = showPass.Checked ? '\0' : '*';

            if (cpassword.Text != "Confirm Password")
                cpassword.PasswordChar = showPass.Checked ? '\0' : '*';
        }

        private void close_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
