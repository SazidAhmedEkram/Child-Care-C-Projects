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
    public partial class AddChildByAdmin : KryptonForm
    {
        int id;
        public AddChildByAdmin(int parentId)
        {
            InitializeComponent();
            id = parentId;

            this.AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void AddChildByAdmin_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddChild_Click_1(object sender, EventArgs e)
        {
            string name = ChildNameTxt.Text;
            DateTime dob = Convert.ToDateTime(DobText.Text);
            string formattedDob = dob.ToString("yyyy-MM-dd");
            string gender = string.Empty;

            if (Male.Checked == true)
            {
                gender = "Male";
            }
            else if (Female.Checked == true)
            {
                gender = "Female";
            }

            if (name == string.Empty || formattedDob == string.Empty || gender == string.Empty)
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Adding child...", "Please wait", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string query = $"INSERT INTO `daycare_db`.`children` (`ParentID`, `Name`, `DateOfBirth`, `Gender`) VALUES ('{id}', '{name}', '{formattedDob}', '{gender}')";
                if (DataAccess.ExecuteQuery(query) == true)
                {
                    MessageBox.Show("Child added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add child. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
