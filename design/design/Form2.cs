using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace design
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM student_list where username=@usernameValue and password=@passwordValue";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@usernameValue", username);
                cmd.Parameters.AddWithValue("@passwordValue", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0) {
                    MessageBox.Show("Wrong username or password!");
                        }
                else
                {
                    MessageBox.Show("Login successfully!");
                    new Form2().Show();
                    this.Hide();                  
                }
            }
            catch
            {
                MessageBox.Show("Something went wrong!");
            }
            finally
            {
                db.Close();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
