using ActUtlType64Lib;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Level_Moniroing
{
    public partial class Tower_Lamp : Form
    {
        string DB_CON = "Data Source=LOCALHOST\\SQLEXPRESS;Initial Catalog=CMR_IOT_2;Integrated Security=True";
        ActUtlType64 PLC = new ActUtlType64();
        ActUtlType64 PLC_2 = new ActUtlType64();

        public Tower_Lamp()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BindGridView();
        }

        protected void BindGridView()
        {
            string connectionString = DB_CON;
            string query = @"SELECT TOP (1000) 
                        [Machine_No]
                        ,[Top_Up_Limit]
                        ,[Buzzer_ON_Timer]
                        ,[Yellow_Lamp_UL]
                        ,[Yellow_Lamp_LL]
                        ,[Green_Lamp_UL]
                        ,[Green_Lamp_LL]
                        ,[Red_Lamp_UL]
                        ,[Red_Lamp_LL]
                    FROM [CMR_IOT_2].[dbo].[Furnace_Data]";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridView1.DataSource = dataTable;
                    }
                    catch (Exception ex)
                    {
                        // Handle any exceptions here
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        // get lamp setting to write into PLC 
        private DataTable get_setting_data()
        {
            string connectionString = DB_CON;
            DataTable dataTable = new DataTable();
            string query = @"SELECT TOP (1000) 
                        [Machine_No]
                        ,[Top_Up_Limit]
                        ,[Buzzer_ON_Timer]
                        ,[Yellow_Lamp_UL]
                        ,[Yellow_Lamp_LL]
                        ,[Green_Lamp_UL]
                        ,[Green_Lamp_LL]
                        ,[Red_Lamp_UL]
                        ,[Red_Lamp_LL]
                    FROM [CMR_IOT_2].[dbo].[Furnace_Data]";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);

                        adapter.Fill(dataTable);

                    }
                    catch (Exception ex)
                    {
                        // Handle any exceptions here
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }

            return dataTable;
        }



        private void LoadMachineNumbers()
        {
            // Define your connection string (update with your server and database details)


            // Define the query to get Machine_No
            string query = "SELECT DISTINCT [Machine_No] FROM [dbo].[Furnace_Data] Order by [Machine_No]";

            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Use SqlCommand to execute the query
                    SqlCommand command = new SqlCommand(query, connection);

                    // Execute the query and use a SqlDataReader to fetch the results
                    SqlDataReader reader = command.ExecuteReader();

                    // Clear existing items from the ComboBox
                    comboBox1.Items.Clear();

                    // Iterate through the results and add them to the ComboBox
                    while (reader.Read())
                    {
                        comboBox1.Items.Add(reader["Machine_No"].ToString());
                    }

                    // Close the reader
                    reader.Close();
                }
                catch (Exception ex)
                {
                    // Handle exceptions (e.g., display a message)
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }

        private void Tower_Lamp_Load(object sender, EventArgs e)
        {
            LoadMachineNumbers();
        }

        private void radioButton1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                radioButton2.Checked = false;
            }
            else
            {
                radioButton1.Checked = true;
                radioButton2.Checked = false;
            }

        }

        private void radioButton2_Click(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                radioButton1.Checked = false;
            }
            else
            {
                radioButton1.Checked = false;
                radioButton2.Checked = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || string.IsNullOrWhiteSpace(comboBox1.SelectedItem.ToString()))
            {
                MessageBox.Show("Please select a Machine Number from the dropdown.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                UpdateFurnaceData();
            }
            BindGridView();
        }


        private void UpdateFurnaceData()
        {
            // Define your connection string (update with your server and database details)
            // string connectionString = "Data Source=your_server_name;Initial Catalog=CMR_IOT_2;Integrated Security=True";

            // Define the SQL UPDATE query
            string query = @"UPDATE [CMR_IOT_2].[dbo].[Furnace_Data]
                         SET [Top_Up_Limit] = @TopUpLimit,
                             [Buzzer_ON_Timer] = @BuzzerOnTimer,
                             [Yellow_Lamp_UL] = @YellowLampUL,
                             [Yellow_Lamp_LL] = @YellowLampLL,
                             [Green_Lamp_UL] = @GreenLampUL,
                             [Green_Lamp_LL] = @GreenLampLL,
                             [Red_Lamp_UL] = @RedLampUL,
                             [Red_Lamp_LL] = @RedLampLL
                         WHERE [Machine_No] = @MachineNo";

            try
            {
                // Using statement to ensure the resource is closed after the operation
                using (SqlConnection connection = new SqlConnection(DB_CON))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters with values from your form controls
                        command.Parameters.AddWithValue("@MachineNo", comboBox1.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@TopUpLimit", int.Parse(textBox9.Text));
                        command.Parameters.AddWithValue("@BuzzerOnTimer", int.Parse(textBox8.Text));
                        command.Parameters.AddWithValue("@YellowLampUL", int.Parse(textBox3.Text));
                        command.Parameters.AddWithValue("@YellowLampLL", int.Parse(textBox4.Text));
                        command.Parameters.AddWithValue("@GreenLampUL", int.Parse(textBox5.Text));
                        command.Parameters.AddWithValue("@GreenLampLL", int.Parse(textBox6.Text));
                        command.Parameters.AddWithValue("@RedLampUL", int.Parse(textBox2.Text));
                        command.Parameters.AddWithValue("@RedLampLL", int.Parse(textBox1.Text));


                        // Execute the command
                        int rowsAffected = command.ExecuteNonQuery();

                        // Display a message or handle the result
                        MessageBox.Show($"Successfully updated {rowsAffected} row(s).");
                    }
                }
            }
            catch (FormatException fe)
            {
                // Handle conversion errors
                MessageBox.Show("Data conversion error: " + fe.Message);
            }
            catch (SqlException sqle)
            {
                // Handle possible SQL related issues
                MessageBox.Show("Database error: " + sqle.Message);
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string query = @"SELECT TOP 1 
                        [Top_Up_Limit], [Buzzer_ON_Timer], 
                        [Yellow_Lamp_UL], [Yellow_Lamp_LL], 
                        [Green_Lamp_UL], [Green_Lamp_LL], 
                        [Red_Lamp_UL], [Red_Lamp_LL]
                     FROM [CMR_IOT_2].[dbo].[Furnace_Data]
                     WHERE [Machine_No] = @MachineNo";

            try
            {
                using (SqlConnection connection = new SqlConnection(DB_CON))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MachineNo", comboBox1.SelectedItem.ToString());

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textBox9.Text = reader["Top_Up_Limit"].ToString();
                                textBox7.Text = reader["Top_Up_Limit"].ToString();
                                textBox8.Text = reader["Buzzer_ON_Timer"].ToString();
                                textBox3.Text = reader["Yellow_Lamp_UL"].ToString();
                                textBox4.Text = reader["Yellow_Lamp_LL"].ToString();
                                textBox5.Text = reader["Green_Lamp_UL"].ToString();
                                textBox6.Text = reader["Green_Lamp_LL"].ToString();
                                textBox2.Text = reader["Red_Lamp_UL"].ToString();
                                textBox1.Text = reader["Red_Lamp_LL"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No data found for the selected Machine No.");
                                textBox1.Clear();
                                textBox2.Clear();
                                textBox3.Clear();
                                textBox4.Clear();
                                textBox5.Clear();
                                textBox6.Clear();
                                textBox7.Clear();
                                textBox8.Clear();
                                textBox9.Clear();
                            }
                        }
                    }
                }
            }
            catch (SqlException sqle)
            {
                MessageBox.Show("Database error: " + sqle.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }







        }

        private void button4_Click(object sender, EventArgs e)
        {
            PLC.ActLogicalStationNumber = 1;
            PLC_2.ActLogicalStationNumber = 2;
            int s = PLC.Open();
            int S2 = PLC_2.Open();
            if ((s == 0)&&(S2 == 0))
            {

                if (radioButton1.Checked)
                {
                    switch (comboBox1.SelectedIndex)
                    {
                        case 0:
                            PLC.SetDevice("M700", 1);
                            break;
                        case 1:
                            PLC.SetDevice("M701", 1);
                            break;
                        case 2:
                            PLC.SetDevice("M702", 1);
                            break;
                        case 3:
                            PLC.SetDevice("M703", 1);
                            break;
                        case 4:
                            PLC.SetDevice("M704", 1);
                            break;
                        case 5:
                            PLC.SetDevice("M705", 1);
                            break;
                        case 6:
                            PLC.SetDevice("M706", 1);
                            break;
                        case 7:
                            PLC.SetDevice("M707", 1);
                            break;
                        case 8:
                            PLC.SetDevice("M708", 1);
                            break;
                        case 9:
                            PLC.SetDevice("M709", 1);
                            break;
                        case 10:
                            PLC.SetDevice("M710", 1);
                            break;
                        case 11:
                            PLC.SetDevice("M711", 1);
                            break;
                        case 12:
                            PLC.SetDevice("M712", 1);
                            break;
                        case 13:
                            PLC.SetDevice("M713", 1);
                            break;
                        case 14:
                            PLC.SetDevice("M714", 1);
                            break;
                        default:
                            // Handle case when no valid selection is made
                            MessageBox.Show("Please select a valid machine.");
                            break;
                    }





                }
                else
                {

                    switch (comboBox1.SelectedIndex)
                    {
                        case 0:
                            PLC.SetDevice("M700", 0);
                            break;
                        case 1:
                            PLC.SetDevice("M701", 0);
                            break;
                        case 2:
                            PLC.SetDevice("M702", 0);
                            break;
                        case 3:
                            PLC.SetDevice("M703", 0);
                            break;
                        case 4:
                            PLC.SetDevice("M704", 0);
                            break;
                        case 5:
                            PLC.SetDevice("M705", 0);
                            break;
                        case 6:
                            PLC.SetDevice("M706", 0);
                            break;
                        case 7:
                            PLC.SetDevice("M707", 0);
                            break;
                        case 8:
                            PLC.SetDevice("M708", 0);
                            break;
                        case 9:
                            PLC.SetDevice("M709", 0);
                            break;
                        case 10:
                            PLC.SetDevice("M710", 0);
                            break;
                        case 11:
                            PLC.SetDevice("M711", 0);
                            break;
                        case 12:
                            PLC.SetDevice("M712", 0);
                            break;
                        case 13:
                            PLC.SetDevice("M713", 0);
                            break;
                        case 14:
                            PLC.SetDevice("M714", 0);
                            break;
                        default:
                            // Handle case when no valid selection is made
                            MessageBox.Show("Please select a valid machine.");
                            break;
                    }



                }




            }

            PLC.Close();
            PLC_2.Close();
        }

        short[] myArray = new short[] { 10, 20, 30, 40, 50 };

        private void button2_Click(object sender, EventArgs e)
        {
            PLC.ActLogicalStationNumber = 1;
            PLC_2.ActLogicalStationNumber = 2;

            int s = PLC.Open();
            int S2= PLC_2.Open();

            if ((s == 0)&&(S2 == 0))
            {
                DataTable dt = new DataTable();
                dt = get_setting_data();
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int baseAddress = 1000 + (i * 20); // Start from D1020 and increment by 20 for each row

                        PLC.SetDevice($"D{baseAddress}", Convert.ToInt16(dt.Rows[i]["Top_Up_Limit"]));
                        PLC.SetDevice($"D{baseAddress + 2}", Convert.ToInt16(dt.Rows[i]["Buzzer_ON_Timer"]));
                        PLC.SetDevice($"D{baseAddress + 4}", Convert.ToInt16(dt.Rows[i]["Yellow_Lamp_UL"]));
                        PLC.SetDevice($"D{baseAddress + 6}", Convert.ToInt16(dt.Rows[i]["Yellow_Lamp_LL"]));
                        PLC.SetDevice($"D{baseAddress + 8}", Convert.ToInt16(dt.Rows[i]["Green_Lamp_UL"]));
                        PLC.SetDevice($"D{baseAddress + 10}", Convert.ToInt16(dt.Rows[i]["Green_Lamp_LL"]));
                        PLC.SetDevice($"D{baseAddress + 12}", Convert.ToInt16(dt.Rows[i]["Red_Lamp_UL"]));
                        PLC.SetDevice($"D{baseAddress + 14}", Convert.ToInt16(dt.Rows[i]["Red_Lamp_LL"]));

                        PLC_2.SetDevice($"D{baseAddress}", Convert.ToInt16(dt.Rows[i]["Top_Up_Limit"]));
                        PLC_2.SetDevice($"D{baseAddress + 2}", Convert.ToInt16(dt.Rows[i]["Buzzer_ON_Timer"]));
                        PLC_2.SetDevice($"D{baseAddress + 4}", Convert.ToInt16(dt.Rows[i]["Yellow_Lamp_UL"]));
                        PLC_2.SetDevice($"D{baseAddress + 6}", Convert.ToInt16(dt.Rows[i]["Yellow_Lamp_LL"]));
                        PLC_2.SetDevice($"D{baseAddress + 8}", Convert.ToInt16(dt.Rows[i]["Green_Lamp_UL"]));
                        PLC_2.SetDevice($"D{baseAddress + 10}", Convert.ToInt16(dt.Rows[i]["Green_Lamp_LL"]));
                        PLC_2.SetDevice($"D{baseAddress + 12}", Convert.ToInt16(dt.Rows[i]["Red_Lamp_UL"]));
                        PLC_2.SetDevice($"D{baseAddress + 14}", Convert.ToInt16(dt.Rows[i]["Red_Lamp_LL"]));






                    }

                    MessageBox.Show("Tower Lamp Setting data has been successfully written into PLC memory", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else
                {
                    MessageBox.Show("No data available to write to PLC memory", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }


            PLC.Close();
            PLC_2.Close();


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0) // Check that the row index is valid
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Assuming you have combobox1 and textboxes, fill them with the row data
                comboBox1.SelectedItem = row.Cells["Machine_No"].Value?.ToString();
                textBox9.Text = row.Cells["Top_Up_Limit"].Value?.ToString();
                textBox8.Text = row.Cells["Buzzer_ON_Timer"].Value?.ToString();
                textBox4.Text = row.Cells["Yellow_Lamp_UL"].Value?.ToString();
                textBox3.Text = row.Cells["Yellow_Lamp_LL"].Value?.ToString();
                textBox6.Text = row.Cells["Green_Lamp_UL"].Value?.ToString();
                textBox5.Text = row.Cells["Green_Lamp_LL"].Value?.ToString();
                textBox1.Text = row.Cells["Red_Lamp_UL"].Value?.ToString();
                textBox2.Text = row.Cells["Red_Lamp_LL"].Value?.ToString();
                //textBox9.Text = row.Cells["Red_Zone"].Value?.ToString();
                //textBox10.Text = row.Cells["No_Metal_Zone"].Value?.ToString();
            }
        }
    }
}
