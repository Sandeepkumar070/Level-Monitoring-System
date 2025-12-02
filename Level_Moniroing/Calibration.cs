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
    public partial class Calibration : Form
    {


        public class Machine
        {
            public int Sensor_value;
            public int CurrentLevel_PLC;

        }


        // Create instances for each machine

        Machine MC_1 = new Machine();
        Machine MC_2 = new Machine();
        Machine MC_3 = new Machine();
        Machine MC_4 = new Machine();
        Machine MC_5 = new Machine();
        Machine MC_6 = new Machine();
        Machine MC_7 = new Machine();
        Machine MC_8 = new Machine();
        Machine MC_9 = new Machine();
        Machine MC_10 = new Machine();
        Machine MC_11 = new Machine();
        Machine MC_12 = new Machine();
        Machine MC_13 = new Machine();
        Machine MC_14 = new Machine();
        Machine MC_15 = new Machine();



        string DB_CON = "Data Source=LOCALHOST\\SQLEXPRESS;Initial Catalog=CMR_IOT_2;Integrated Security=True";
        ActUtlType64 PLC = new ActUtlType64();
        ActUtlType64 PLC_2 = new ActUtlType64();
        public Calibration()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Calibration_Load(object sender, EventArgs e)
        {
            LoadMachineNumbers();
            LoadData();
            timer1.Start();
        }


        // Variable 


        private void LoadMachineNumbers()
        {
            // Define your connection string (update with your server and database details)


            // Define the query to get Machine_No
            string query = "SELECT [Machine_No] FROM [dbo].[Furnace_Data] Order by [Sensor_No]";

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


        private void LoadData()
        {
            // Create a SQL connection
            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                // SQL query to select the desired fields
                string query = "SELECT [Machine_No], [Machine_Name], [Sensor_Value_at_Top_Level], [Furnace_Depth_2], [Sheet_Tinkness], [Furnace_Gray_Height] FROM [CMR_IOT_2].[dbo].[Furnace_Data]";

                // Create SQL command
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        // Open the connection
                        connection.Open();

                        // Create a data adapter to fill the DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable); // Fill the DataTable with query results

                            // Bind the DataTable to the DataGridView
                            dataGridView1.DataSource = dataTable;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle any potential errors here
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CalculateMatchingPercentage();
            LoadData();
        }


        private int Actual_Level_Sesnor()
        {

            int sensor_Actual_Value = int.Parse(label4.Text);
            int Total_Distance_from_sesnor = int.Parse(textBox1.Text) + int.Parse(textBox2.Text) + int.Parse(textBox4.Text) + int.Parse(textBox5.Text);
            int Metal_Level = Total_Distance_from_sesnor - sensor_Actual_Value;
            return Metal_Level;
        }

        private void CalculateMatchingPercentage()
        {

            try
            {
                int Metal_Level_Actual = Actual_Level_Sesnor();
                label19.Text = Metal_Level_Actual.ToString() + " mm";
                int Measured_Level = int.Parse(textBox3.Text);
                int Error = Metal_Level_Actual - Measured_Level;
                double errorPercentage = (double)Error * 100 / Measured_Level;


                // Display the result
                MessageBox.Show($"Error Percentage: {errorPercentage:F2}%");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            PLC.ActLogicalStationNumber = 1;
            PLC_2.ActLogicalStationNumber = 2;
            int status = PLC.Open();
            if (status == 0)
            {
               

                PLC.GetDevice("D200", out MC_1.Sensor_value);
                PLC.GetDevice("D210", out MC_2.Sensor_value);
                PLC.GetDevice("D220", out MC_3.Sensor_value);
                PLC.GetDevice("D230", out MC_4.Sensor_value);
                PLC.GetDevice("D240", out MC_5.Sensor_value);
                PLC.GetDevice("D250", out MC_6.Sensor_value);
                PLC.GetDevice("D260", out MC_7.Sensor_value);
                PLC.GetDevice("D270", out MC_8.Sensor_value);

                int Status_2 = PLC_2.Open();
                if (Status_2 == 0)
                {
                    PLC_2.GetDevice("D200", out MC_9.Sensor_value);
                    PLC_2.GetDevice("D210", out MC_10.Sensor_value);
                    PLC_2.GetDevice("D220", out MC_11.Sensor_value);
                    PLC_2.GetDevice("D230", out MC_12.Sensor_value);
                    PLC_2.GetDevice("D240", out MC_13.Sensor_value);
                    PLC_2.GetDevice("D250", out MC_14.Sensor_value);
                    PLC_2.GetDevice("D260", out MC_15.Sensor_value);

                }

              


                switch (comboBox1.SelectedIndex)
                {
                    case 0:
                        label4.Text = MC_1.Sensor_value.ToString();
                        break;
                    case 1:
                        label4.Text = MC_2.Sensor_value.ToString();
                        break;
                    case 2:
                        label4.Text = MC_3.Sensor_value.ToString();
                        break;
                    case 3:
                        label4.Text = MC_4.Sensor_value.ToString();
                        break;
                    case 4:
                        label4.Text = MC_5.Sensor_value.ToString();
                        break;
                    case 5:
                        label4.Text = MC_6.Sensor_value.ToString();
                        break;
                    case 6:
                        label4.Text = MC_7.Sensor_value.ToString();
                        break;
                    case 7:
                        label4.Text = MC_8.Sensor_value.ToString();
                        break;
                    case 8:
                        label4.Text = MC_9.Sensor_value.ToString();
                        break;
                    case 9:
                        label4.Text = MC_10.Sensor_value.ToString();
                        break;
                    case 10:
                        label4.Text = MC_11.Sensor_value.ToString();
                        break;
                    case 11:
                        label4.Text = MC_12.Sensor_value.ToString();
                        break;
                    case 12:
                        label4.Text = MC_13.Sensor_value.ToString();
                        break;
                    case 13:
                        label4.Text = MC_14.Sensor_value.ToString();
                        break;
                    case 14:
                        label4.Text = MC_15.Sensor_value.ToString();
                        break;
                    default:
                        label4.Text = "0"; // Default value with suffix
                        break;
                }


            }

            PLC.Close();
            PLC_2.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            // Display a confirmation dialog
            DialogResult result = MessageBox.Show(
                "Are you sure you want to copy the Sensor Data to Furnace Top Level?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Check the result of the confirmation dialog
            if (result == DialogResult.Yes)
            {
                // Proceed with copying text if the user clicked 'Yes'
                textBox1.Text = label4.Text;
            }
            else
            {
                textBox1.Text = "0";
            }
        }

        public int? GetFurnaceDepth(string machineNo)
        {
            const string query = @"
            SELECT TOP 1 [Furnace_Depth]
            FROM [CMR_IOT_2].[dbo].[Furnace_Data]
            WHERE [Machine_No] = @MachineNo";

            using (SqlConnection connection = new SqlConnection(DB_CON))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@MachineNo", machineNo);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar(); // Execute the SQL command

                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt16(result);
                    }
                    else
                    {
                        return null; // Return null if no data is found
                    }
                }
                catch
                {
                    // Handle exceptions (e.g., log the error or rethrow the exception)
                    // Console.WriteLine($"An error occurred: {ex.Message}");
                    return null;
                }
            }

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                // Display a confirmation dialog
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to fetch the Furnace Depth for the selected machine?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                // Check the result of the confirmation dialog
                if (result == DialogResult.Yes)
                {
                    // Only execute if user confirms
                    string selectedMachineNo = comboBox1.SelectedItem.ToString();
                    double? furnaceDepth = GetFurnaceDepth(selectedMachineNo);

                    if (furnaceDepth.HasValue)
                    {
                        textBox2.Text = furnaceDepth.Value.ToString();
                    }
                    else
                    {
                        MessageBox.Show("No furnace depth data found for the selected machine.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBox2.Text = string.Empty;
                    }
                }
                // Optionally, handle the case where the user clicked 'No'
            }
            else
            {
                // Handle the case where no item is selected
                MessageBox.Show("Please select a machine from the list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null && !string.IsNullOrEmpty(comboBox1.SelectedItem.ToString()))
            {
                UpdateFurnaceData();
                MessageBox.Show($"Machine No {comboBox1.SelectedItem.ToString()} updated successfully.", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();


            }

            else
            {
                MessageBox.Show("Please select a Machine Number from the dropdown.");
            }
        }

        public void UpdateFurnaceData()
        {
            string updateQuery = @"UPDATE [CMR_IOT_2].[dbo].[Furnace_Data]

                               SET [Sensor_Value_at_Top_Level] = @SensorValueAtTopLevel,
                                   [Furnace_Depth_2] = @FurnaceDepth2,
                                   [Sheet_Tinkness] = @SheetThickness,
                                   [Furnace_Gray_Height] = @FurnaceGrayHeight
                               WHERE [Machine_No] = @MachineNo";

            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@MachineNo", comboBox1.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@SensorValueAtTopLevel", int.Parse(textBox1.Text));
                    command.Parameters.AddWithValue("@FurnaceDepth2", int.Parse(textBox2.Text));
                    command.Parameters.AddWithValue("@SheetThickness", int.Parse(textBox5.Text));
                    command.Parameters.AddWithValue("@FurnaceGrayHeight", int.Parse(textBox4.Text));

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                       // MessageBox.Show($"{rowsAffected} row(s) updated.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error updating data: {ex.Message}");
                    }
                }


            }
        }
    }
}