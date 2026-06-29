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


namespace DayCare
{
    public partial class Login : KryptonForm
    {
        public Login()
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.Dpi;

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void sup_Click(object sender, EventArgs e)
        {
            
            string passwordText = password.Text;
            string email = emailText.Text;

            if (email == "Admin" || passwordText == "Admin")
            {
                MessageBox.Show("Welcome Admin!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Admin admin = new Admin();
                admin.Visible = true;
                this.Hide();
                return;
            }

            if(email == "Email" || email == "")
            {
                MessageBox.Show("Please enter your email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                emailText.Focus();
                return;
            }

            if (passwordText == "Password" || passwordText == "")
            {
                MessageBox.Show("Please enter your password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                password.Focus();
                return;
            }

            if (passwordText.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                password.Focus();
                return;
            }
            
            if (passwordText.Any(char.IsLower) == false || passwordText.Any(char.IsUpper) == false)
            {
                MessageBox.Show("Password must contain both uppercase and lowercase letters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                password.Focus();
                return;
            }

            if(parents.Checked == false && caretaker.Checked == false)
            {
                MessageBox.Show("Please select a role (Parent or Caretaker).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            
            if(parents.Checked == true)
            {
                var query = $"SELECT * FROM daycare_db.parents where Password = '{passwordText}' and Email = '{email}'";

                DataTable dt = DataAccess.getData(query);
                if(dt != null && dt.Rows.Count == 1)
                {
                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int parentId = Convert.ToInt32(dt.Rows[0]["ParentID"]);
                    Form1 parent = new Form1(parentId);
                    parent.Visible = true;
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid email or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else if(caretaker.Checked == true)
            {
                var query = $"SELECT * FROM daycare_db.caretakers where Password = '{passwordText}' and Email = '{email}'";

                DataTable dt = DataAccess.getData(query);
                if(dt != null && dt.Rows.Count == 1)
                {
                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int caretakerId = Convert.ToInt32(dt.Rows[0]["CaretakerID"]);
                    CaretakersPanel caretaker = new CaretakersPanel(caretakerId);
                    caretaker.Visible = true;
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid email or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
               
            }

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            close sup = new close();
            sup.Visible = true;
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void email_Enter(object sender, EventArgs e)
        {
            if(emailText.Text == "Email")
            {
                emailText.Text = "";
            }
        }

        private void email_Leave(object sender, EventArgs e)
        {
            if(emailText.Text == "")
            {
                emailText.Text = "Email";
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

      
        private void Login_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void password_TextChanged(object sender, EventArgs e)
        {
            if (showPass.Checked == true)
            {
                password.PasswordChar = '\0';

            }
            else
            {
                if (password.Text != "Password")

                {
                    password.PasswordChar = '*';
                }
            }
        }

        private void showPass_CheckedChanged(object sender, EventArgs e)
        {
            if (password.Text != "Password" && password.Text != "")
            {
                password.PasswordChar = showPass.Checked ? '\0' : '*';
            }
        }

        private void Login_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }
    }
}
