using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Level_Moniroing
{
    public partial class Configuration : Form
    {

        string connectionString = "Data Source=LOCALHOST\\SQLEXPRESS;Initial Catalog=CMR_IOT_2;Integrated Security=True";


        public Configuration()
        {
            InitializeComponent();
        }

        private void Configuration_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadData_View();
        }

        private void LoadData_View()
        {
            const string query = @"
        SELECT TOP (1000) 
            [Sensor_No],
            [Machine_No],
            [Machine_Name] 
        FROM 
            [CMR_IOT_2].[dbo].[Furnace_Data]";

            try
            {
                using (SqlConnection dbConn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, dbConn);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    // Bind the DataTable to the DataGridView
                    dataGridView1.DataSource = dataTable;
                }
            }
            catch (SqlException sqlEx) // More specific exception than the general "Exception"
            {
                MessageBox.Show("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }



        private void InsertData(string sensorNo, string machineNo, string machineName, string channelNo)

        {


            using (SqlConnection db_conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO [CMR_IOT_2].[dbo].[Sensor_Config] (Sensor_No, Machine_No, Machine_Name, Channel_No) " +
                               "VALUES (@SensorNo, @MachineNo, @MachineName, @ChannelNo)";

                using (SqlCommand cmd = new SqlCommand(query, db_conn))
                {
                    cmd.Parameters.AddWithValue("@SensorNo", sensorNo);
                    cmd.Parameters.AddWithValue("@MachineNo", machineNo);
                    cmd.Parameters.AddWithValue("@MachineName", machineName);
                    cmd.Parameters.AddWithValue("@ChannelNo", channelNo);

                    try
                    {
                        db_conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Data Saved successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Insertion failed.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // InsertData(comboBox1.Text, textBox1.Text, textBox2.Text, textBox3.Text);
           // UpdateData(comboBox1.Text, textBox1.Text, textBox2.Text, textBox3.Text);
            UpdateFurnaceData(Convert.ToInt16(comboBox1.Text), textBox1.Text, textBox2.Text);
            LoadData_View();
        }

        private void UpdateFurnaceData(int sensorNo, string machineNo, string machineName)
        {
            string query = @"
        UPDATE [CMR_IOT_2].[dbo].[Furnace_Data]
        SET 
            [Machine_No] = @MachineNo,
            [Machine_Name] = @MachineName
        WHERE 
            [Sensor_No] = @SensorNo";

            try
            {
                using (SqlConnection dbConn = new SqlConnection(connectionString))
                {
                    dbConn.Open();

                    using (SqlCommand command = new SqlCommand(query, dbConn))
                    {
                        // Define parameters for the query
                        command.Parameters.AddWithValue("@MachineNo", machineNo);
                        command.Parameters.AddWithValue("@MachineName", machineName);
                        command.Parameters.AddWithValue("@SensorNo", sensorNo);

                        // Execute the query
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Update succeeded. Rows affected: " + rowsAffected);
                        }
                        else
                        {
                            MessageBox.Show("No rows were updated.");
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            InsertData(comboBox1.Text, textBox1.Text, textBox2.Text, textBox3.Text);
            LoadData_View();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            // Get the selected row
            DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

            // Populate the controls with the selected row's data
            comboBox1.Text = selectedRow.Cells["Sensor_No"].Value.ToString();
            textBox1.Text = selectedRow.Cells["Machine_No"].Value.ToString();
            textBox2.Text = selectedRow.Cells["Machine_Name"].Value.ToString();
           // textBox3.Text = selectedRow.Cells["Channel_No"].Value.ToString();
        }
    }
}
