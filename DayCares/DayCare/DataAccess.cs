using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;


namespace DayCare
{

    internal static class DataAccess
    {
        
        //static String ConString = "Server=localhost;uid=root;pwd=MamaBhaya2002;database=daycare_db";
        public static bool ExecuteQuery(string query)
        {
            try
            {
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = "Server=localhost;uid=root;pwd=MamaBhaya2002;database=daycare_db";
                con.Open();

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = con;
                cmd.CommandText = query;
                cmd.ExecuteNonQuery();

                con.Close();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static DataTable getData(string query)
        {
            try
            {
                MySqlConnection con = new MySqlConnection();
                con.ConnectionString = "Server=localhost;uid=root;pwd=MamaBhaya2002;database=daycare_db";
                con.Open();

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = con;
                cmd.CommandText = query;

                MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds);

                DataTable dt = ds.Tables[0];
                con.Close();
                return dt;
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }



        }
    }
}
