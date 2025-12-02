using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Level_Moniroing
{
    public partial class Loging : Form
    {
        public Loging()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if ((textBox1.Text == "User")&&(textBox2.Text == "Password"))
            {
                login_data.user_id = "User";
                login_data.Password = "Password";   
                this.Close();
            }
            else
            {
                MessageBox.Show("Invilid User ID and Password");
            }
        }
    }
}
