using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Level_Moniroing
{
    public partial class Furnace_Data : Form
    {
        string DB_CON = "Data Source=LOCALHOST\\SQLEXPRESS;Initial Catalog=CMR_IOT_2;Integrated Security=True";
        public Furnace_Data()
        {
            InitializeComponent();
        }

        private void Furnace_Data_Load(object sender, EventArgs e)
        {
            LoadMachineNumbers();
        }


        private void LoadMachineNumbers()
        {
            // Define your connection string (update with your server and database details)


            // Define the query to get Machine_No
            string query = "SELECT DISTINCT [Machine_No] FROM [dbo].[Furnace_Data]";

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

        private void button3_Click(object sender, EventArgs e)
        {
            LoadFurnaceData();
        }

        private void LoadFurnaceData()
        {
            // Define your connection string (update with your server and database details)


            // Define the query to get all the data from Furnace_Data
            string query = "SELECT TOP (1000) [Machine_No], [Machine_Name], [Matrial_Density], [Furnace_Depth], [Furnace_Agv_ID], [Furnace_Full_Capacity], [Weight_Factor_per_mm], [Green_Zone], [Yellow_Zone], [Red_Zone], [No_Metal_Zone] FROM [dbo].[Furnace_Data]";

            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Use SqlDataAdapter to fill a DataTable
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Bind the DataTable to the DataGridView
                    dataGridView1.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    // Handle exceptions (e.g., display a message)
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }

        }



        private void InsertFurnaceData()
        {
            // Define the connection string (ensure DB_CON is properly set up)


            // Define the SQL INSERT query
            string query = @"INSERT INTO [dbo].[Furnace_Data] 
                    ([Machine_No], [Machine_Name], [Matrial_Density], [Furnace_Depth], [Furnace_Agv_ID], 
                     [Furnace_Full_Capacity], [Weight_Factor_per_mm], [Green_Zone], [Yellow_Zone], [Red_Zone], [No_Metal_Zone])
                     VALUES (@MachineNo, @MachineName, @MaterialDensity, @FurnaceDepth, @FurnaceAgvId, 
                             @FurnaceFullCapacity, @WeightFactorPerMm, @GreenZone, @YellowZone, @RedZone, @NoMetalZone)";

            try
            {
                using (SqlConnection connection = new SqlConnection(DB_CON))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Open the connection
                    connection.Open();

                    // Add parameters to avoid SQL Injection
                    command.Parameters.AddWithValue("@MachineNo", comboBox1.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@MachineName", textBox1.Text);
                    command.Parameters.AddWithValue("@MaterialDensity", float.Parse(textBox2.Text));  // Use float.Parse for conversion
                    command.Parameters.AddWithValue("@FurnaceDepth", short.Parse(textBox3.Text));
                    command.Parameters.AddWithValue("@FurnaceAgvId", short.Parse(textBox4.Text));
                    command.Parameters.AddWithValue("@FurnaceFullCapacity", short.Parse(textBox5.Text));
                    command.Parameters.AddWithValue("@WeightFactorPerMm", float.Parse(textBox6.Text));
                    command.Parameters.AddWithValue("@GreenZone", short.Parse(textBox7.Text));
                    command.Parameters.AddWithValue("@YellowZone", short.Parse(textBox8.Text));
                    command.Parameters.AddWithValue("@RedZone", short.Parse(textBox9.Text));
                    command.Parameters.AddWithValue("@NoMetalZone", short.Parse(textBox10.Text));

                    // Execute the command
                    int rowsAffected = command.ExecuteNonQuery();

                    // Display a message or handle the result
                    MessageBox.Show($"Successfully inserted {rowsAffected} row(s).");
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

        private void button2_Click(object sender, EventArgs e)
        {
            InsertFurnaceData();
            LoadFurnaceData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Check that the row index is valid
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Assuming you have combobox1 and textboxes, fill them with the row data
                comboBox1.SelectedItem = row.Cells["Machine_No"].Value?.ToString();
                textBox1.Text = row.Cells["Machine_Name"].Value?.ToString();
                textBox2.Text = row.Cells["Matrial_Density"].Value?.ToString();
                textBox3.Text = row.Cells["Furnace_Depth"].Value?.ToString();
                textBox4.Text = row.Cells["Furnace_Agv_ID"].Value?.ToString();
                textBox5.Text = row.Cells["Furnace_Full_Capacity"].Value?.ToString();
                textBox6.Text = row.Cells["Weight_Factor_per_mm"].Value?.ToString();
                textBox7.Text = row.Cells["Green_Zone"].Value?.ToString();
                textBox8.Text = row.Cells["Yellow_Zone"].Value?.ToString();
                textBox9.Text = row.Cells["Red_Zone"].Value?.ToString();
                textBox10.Text = row.Cells["No_Metal_Zone"].Value?.ToString();
            }
        }



        private void UpdateFurnaceData()
        {
            // Define your connection string (update with your server and database details)
            // string connectionString = "Data Source=your_server_name;Initial Catalog=CMR_IOT_2;Integrated Security=True";

            // Define the SQL UPDATE query
            string query = @"UPDATE [dbo].[Furnace_Data] 
                     SET Machine_Name = @MachineName,
                         Matrial_Density = @MaterialDensity,
                         Furnace_Depth = @FurnaceDepth,
                         Furnace_Agv_ID = @FurnaceAgvId,
                         Furnace_Full_Capacity = @FurnaceFullCapacity,
                         Weight_Factor_per_mm = @WeightFactorPerMm,
                         Green_Zone = @GreenZone,
                         Yellow_Zone = @YellowZone,
                         Red_Zone = @RedZone,
                         No_Metal_Zone = @NoMetalZone
                     WHERE Machine_No = @MachineNo";

            try
            {
                if (comboBox1 != null)
                {
                    using (SqlConnection connection = new SqlConnection(DB_CON))
                    {
                        connection.Open();

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Add parameters with values from your form controls
                            command.Parameters.AddWithValue("@MachineNo", comboBox1.SelectedItem.ToString());
                            command.Parameters.AddWithValue("@MachineName", textBox1.Text);
                            command.Parameters.AddWithValue("@MaterialDensity", float.Parse(textBox2.Text));
                            command.Parameters.AddWithValue("@FurnaceDepth", short.Parse(textBox3.Text));
                            command.Parameters.AddWithValue("@FurnaceAgvId", short.Parse(textBox4.Text));
                            command.Parameters.AddWithValue("@FurnaceFullCapacity", short.Parse(textBox5.Text));
                            command.Parameters.AddWithValue("@WeightFactorPerMm", float.Parse(textBox6.Text));
                            command.Parameters.AddWithValue("@GreenZone", short.Parse(textBox7.Text));
                            command.Parameters.AddWithValue("@YellowZone", short.Parse(textBox8.Text));
                            command.Parameters.AddWithValue("@RedZone", short.Parse(textBox9.Text));
                            command.Parameters.AddWithValue("@NoMetalZone", short.Parse(textBox10.Text));

                            // Execute the command
                            int rowsAffected = command.ExecuteNonQuery();

                            // Display a message or handle the result
                            MessageBox.Show($"Successfully updated {rowsAffected} row(s).");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Select Machine No First....");
                }
                
                // Using statement to ensure the resource is closed after the operation
               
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

        private void button4_Click(object sender, EventArgs e)
        {
            UpdateFurnaceData();
            LoadFurnaceData();
        }
        private void CalculateAndDisplayFurnaceDetails()
        {
            try
            {
                // Parse inputs
                float materialDensityInGPerCm3 = float.Parse(textBox2.Text); // Material Density in g/cm³
                short furnaceDepth = short.Parse(textBox3.Text); // Furnace Depth in mm
                short furnaceAgvId = short.Parse(textBox4.Text); // Furnace ID (Diameter) in mm
                double furnaceFullCapacityVolume = double.Parse(textBox5.Text); // Assume this TextBox holds the full capacity in mm³

                // Convert material density from g/cm³ to g/mm³
                float materialDensity = materialDensityInGPerCm3 * 0.001f; // g/mm³

                // Calculate the radius
                double radius = furnaceAgvId / 2.0; // Radius in mm

                // Calculate the volume of the cylinder (in mm³)
                double volume = Math.PI * Math.Pow(radius, 2) * furnaceDepth; // V = πr²h

                // Calculate weight in grams (gm)
                double weightInGrams = volume * materialDensity;

                // Convert weight to kilograms (kg)
                double weightInKilograms = weightInGrams / 1000.0;

                // Calculate the weight factor in kg/mm
                double weightFactorPerMm = weightInKilograms / furnaceDepth;

                // Calculate the Furnace Full Capacity Weight (in kg)
                double fullCapacityWeightInKg = (volume * materialDensity) / 1000.0;

                // Calculate 90% Fill Weight
                double fill90WeightInKg = fullCapacityWeightInKg * 0.9;

                // Calculate 80% Fill Weight
                double fill80WeightInKg = fullCapacityWeightInKg * 0.8;

                // Display the results
                //textBox5.Text = volume.ToString("F4"); // Volume display
                //textBox6.Text = weightInKilograms.ToString("F4"); // Weight in kg display
                textBox6.Text = weightFactorPerMm.ToString("F4"); // Weight factor display
                //textBox3.Text = furnaceDepth.ToString(); // Display Furnace Depth
                //textBox4.Text = furnaceAgvId.ToString(); // Display Furnace ID
                //textBox12.Text = fullCapacityWeightInKg.ToString("F4"); // Display Full Capacity Weight
                //textBox13.Text = fill90WeightInKg.ToString("F4"); // Display 90% Fill Weight
                //textBox14.Text = fill80WeightInKg.ToString("F4"); // Display 80% Fill Weight

                // Optionally, show a message box with the results
                MessageBox.Show($"Furnace Volume: {volume:F4} mm³\n" +
                                $"Weight: {weightInKilograms:F4} kg\n" +
                                $"Weight Factor: {weightFactorPerMm:F4} kg/mm\n" +
                                $"Furnace Depth: {furnaceDepth} mm\n" +
                                $"Furnace ID (Diameter): {furnaceAgvId} mm\n" +
                                $"Furnace Full Capacity Weight: {fullCapacityWeightInKg:F4} kg\n" +
                                $"Furnace 90% Fill Weight: {fill90WeightInKg:F4} kg\n" +
                                $"Furnace 80% Fill Weight: {fill80WeightInKg:F4} kg", "Furnace Details");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteFurnaceData()
        {
            // Define the SQL DELETE query
            string query = @"DELETE FROM [dbo].[Furnace_Data]
                     WHERE Machine_No = @MachineNo";

            try
            {
                // Using statement ensures the connection is closed properly after the operation
                using (SqlConnection connection = new SqlConnection(DB_CON))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add the parameter with the value selected from the ComboBox
                        command.Parameters.AddWithValue("@MachineNo", comboBox1.SelectedItem.ToString());

                        // Execute the command
                        int rowsAffected = command.ExecuteNonQuery();

                        // Display a message or handle the result
                        MessageBox.Show($"{rowsAffected} row(s) deleted successfully.");
                    }
                }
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




        private void button1_Click(object sender, EventArgs e)
        {
            CalculateAndDisplayFurnaceDetails();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UpdateFurnaceData();
            LoadFurnaceData();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DeleteFurnaceData();
            LoadFurnaceData();
        }
    }
}
