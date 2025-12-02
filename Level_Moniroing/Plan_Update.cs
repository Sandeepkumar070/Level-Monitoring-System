using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Level_Moniroing
{
    public partial class Plan_Update : Form
    {
        private static readonly string DB_CON_1 = "Data Source=LOCALHOST\\SQLEXPRESS;Initial Catalog=CMR_IOT_2;Integrated Security=True";

        public Plan_Update()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {




        }

        private void Plan_Update_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {


            DataTable planData = GetPlanData();
            textBox1.Text = planData.Rows[0]["Plan"].ToString();
            textBox2.Text = planData.Rows[1]["Plan"].ToString();
            textBox4.Text = planData.Rows[2]["Plan"].ToString();
            textBox3.Text = planData.Rows[3]["Plan"].ToString();
            textBox8.Text = planData.Rows[4]["Plan"].ToString();
            textBox7.Text = planData.Rows[5]["Plan"].ToString();
            textBox6.Text = planData.Rows[6]["Plan"].ToString();
            textBox22.Text = planData.Rows[7]["Plan"].ToString();
            textBox15.Text = planData.Rows[8]["Plan"].ToString();
            textBox14.Text = planData.Rows[9]["Plan"].ToString();
            textBox13.Text = planData.Rows[10]["Plan"].ToString();
            textBox12.Text = planData.Rows[11]["Plan"].ToString();
            textBox11.Text = planData.Rows[12]["Plan"].ToString();
            textBox10.Text = planData.Rows[13]["Plan"].ToString();
            textBox9.Text = planData.Rows[14]["Plan"].ToString();
            textBox23.Text = planData.Rows[15]["Plan"].ToString();
            textBox21.Text = planData.Rows[16]["Plan"].ToString();
            textBox20.Text = planData.Rows[17]["Plan"].ToString();
            textBox19.Text = planData.Rows[18]["Plan"].ToString();
            textBox18.Text = planData.Rows[19]["Plan"].ToString();
            textBox17.Text = planData.Rows[20]["Plan"].ToString();
            textBox16.Text = planData.Rows[21]["Plan"].ToString();
            textBox5.Text = planData.Rows[22]["Plan"].ToString();
            textBox24.Text = planData.Rows[23]["Plan"].ToString();
        }

        public DataTable GetPlanData()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(DB_CON_1))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // SQL query
                    string query = "SELECT TOP (1000) [Start_hrs], [Time_Slot], [Plan] FROM [CMR_IOT_2].[dbo].[Plan_Data] ORDER BY Start_hrs ASC";

                    // Create the SqlCommand
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use SqlDataAdapter to fill the DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Handle SQL exceptions here (e.g., log the error)
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    // Handle other exceptions here
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

            return dataTable;
        }

        private void UpdatePlanData(DataTable planData)
        {
            using (SqlConnection connection = new SqlConnection(DB_CON_1))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Loop through each text box to update the corresponding records
                    for (int i = 0; i < Math.Min(24, planData.Rows.Count); i++)
                    {
                        string query = "UPDATE Plan_Data SET [Plan] = @Plan WHERE Start_hrs = @StartHrs";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Get the plan value directly from the text boxes
                            string planValue = GetTextBoxValue(i);
                            command.Parameters.AddWithValue("@Plan", planValue);

                            // Retrieve the Start_hrs from the DataTable
                            command.Parameters.AddWithValue("@StartHrs", planData.Rows[i]["Start_hrs"]);

                            // Execute the update command
                            command.ExecuteNonQuery();
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Handle SQL exceptions here (e.g., log the error)
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    // Handle other exceptions here
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        private string GetTextBoxValue(int index)
        {
            switch (index)
            {
                case 0: return textBox1.Text;
                case 1: return textBox2.Text;
                case 2: return textBox4.Text;
                case 3: return textBox3.Text;
                case 4: return textBox8.Text;
                case 5: return textBox7.Text;
                case 6: return textBox6.Text;
                case 7: return textBox22.Text;
                case 8: return textBox15.Text;
                case 9: return textBox14.Text;
                case 10: return textBox13.Text;
                case 11: return textBox12.Text;
                case 12: return textBox11.Text;
                case 13: return textBox10.Text;
                case 14: return textBox9.Text;
                case 15: return textBox23.Text;
                case 16: return textBox21.Text;
                case 17: return textBox20.Text;
                case 18: return textBox19.Text;
                case 19: return textBox18.Text;
                case 20: return textBox17.Text;
                case 21: return textBox16.Text;
                case 22: return textBox5.Text;
                case 23: return textBox24.Text;
                default: return string.Empty;
            }
        }

     

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable planData = GetPlanData(); // Get current plan data

            // Update the database using values from text boxes
            UpdatePlanData(planData);

            // Optionally notify the user
            MessageBox.Show("Plans updated successfully.");
        }
    }
}
