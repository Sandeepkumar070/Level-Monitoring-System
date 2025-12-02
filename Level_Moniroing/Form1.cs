using System.Data;
using System.Net;
using ActUtlType64Lib;
using System.Data.SqlClient;
using System.Reflection.PortableExecutable;
using NModbus;
using NModbus.IO;
using NModbus.Device;
using System.Net.Sockets;
using MongoDB.Driver;
using MongoDB.Bson;
using System.Globalization;
using System.Windows.Forms;
using NModbus.Extensions.Enron;
using System.ComponentModel;
using MongoDB.Driver.Core.Configuration;
using System.Net.NetworkInformation;
using System.Text;
namespace Level_Moniroing
{

    public partial class Form1 : Form
    {
        public string DB_CON = "Data Source=LOCALHOST\\SQLEXPRESS;Initial Catalog=CMR_IOT_2;Integrated Security=True";
        public string DB_Conn_cloud = "mongodb+srv://rightlabs2k22:Gp3BHvxspgvYBvzX@cluster0.ngtc5.mongodb.net/";
        public string DB_CON_Weighing = "Server = 10.250.240.101\\SQLEXPRESS; Database = laddle_weigh; User Id =otif;Password = otif";
        public Form1()
        {
            InitializeComponent();
        }

        ActUtlType64 PLC = new ActUtlType64();
        ActUtlType64 PLC_2 = new ActUtlType64();


        // Variable Decleartion ======================================================================================================

        // Machine-1 

        public class Machine
        {
            public int Sensor_value;
            public int CurrentLevel_PLC;
            public int CurrentLevel;
            public int CurrentLevelPer;
            public int CurrentLevelKg;
            public int UL;
            public int LL;
            public int DL;
            public float ConsumptionRateKg;
            public int RefilingTime;
            public string Status;
            public string Event;
            public float OTIF;
            public float WeightFactor;
            public string Machine_No;
            public int Lamp_status;  //  O - No Light , 1 - Green Lamp , 2 - Yellow Lamp , 3 - Red Lamp
            public int sensor_status;
        }

        DataTable furnace_data_dt = new DataTable();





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


        bool internate_Status = false;
        private async void timer1_Tick(object sender, EventArgs e)
        {
            textBox1.Text = DateTime.Now.ToString("yyyy-MM-dd");
            textBox2.Text = DateTime.Now.ToString("HH:mm:ss");
             Machine_status_display();
            //textBox7.Text= ReadModbusData(2122)[0].ToString();
            //textBox8.Text = ReadModbusData(2062)[0].ToString();
            //textBox9.Text = ReadModbusData(2092)[0].ToString();

            if ((login_data.user_id == "User") && (login_data.Password == "Password"))
            {
                guna2Button1.Enabled = true;
                guna2Button16.Enabled = true;
                guna2Button13.Enabled = true;
                guna2Button15.Enabled = true;
                guna2Button14.Enabled = true;
                guna2Button10.Enabled = true;
                guna2Button12.Enabled = false;
                guna2Button11.Enabled = true;
            }


            textBox4.Text = await CheckInternetConnectionAsync(new HttpClient());
            if (textBox4.Text == "OK")
            {
                textBox4.BackColor = Color.Green;
                if (internate_Status == true)
                {
                    InsertEvent("Cloud", "Internet Connection Resume");
                    LoadEventLog();
                    internate_Status = false;
                }

            }
            else
            {
                textBox4.BackColor = Color.Red;
                if (internate_Status == false)
                {

                    InsertEvent("Cloud", "Internet Connection Failure");
                    LoadEventLog();
                    internate_Status = true;
                }
            }

            if (PingTest("192.168.0.243") == "OK")
            {
                textBox6.Text = "OK";
                textBox6.BackColor = Color.Green;
            }
            else
            {
                textBox6.BackColor = Color.Red; textBox6.Text = "NG";
            }








        }

        public ushort[] ReadAndWriteModbusData(ushort channelNo, ushort writeAddress, ushort writeValue)
        {
            // Create a TCP client to connect to the Modbus server
            using (TcpClient client = new TcpClient("192.168.1.123", 502))
            {
                // Create a Modbus factory and Modbus master
                var factory = new ModbusFactory();
                var master = factory.CreateMaster(client);

                try
                {
                    // Write a single holding register to the Modbus slave
                    master.WriteSingleRegister(1, writeAddress, writeValue);

                    // Read holding registers from the Modbus slave
                    ushort[] registers = master.ReadHoldingRegisters(1, channelNo, 1);

                    return registers;
                }
                catch (Exception ex)
                {
                    // Handle exception (e.g., log the error)
                    Console.WriteLine("An error occurred: " + ex.Message);
                    return new ushort[] { 0 };
                }
            }
        }




        private void InitializeTransparency()
        {
            // Set the form opacity to 75%
            this.Opacity = 0.75;

            // Set the form background color
            this.BackColor = Color.LimeGreen;

            // Set the transparency key to the same color as the background
            //this.TransparencyKey = Color.LimeGreen;

            // Ensure the form allows transparency
            this.AllowTransparency = true;

            // Optional: Remove the border for a cleaner look
            this.FormBorderStyle = FormBorderStyle.None;
        }


        // Garbage colletion Code =====================================================

        private int DeleteOldRecordsFromMultipleTables()
        {
            int totalRowsDeleted = 0;

            // SQL query template to delete records older than 48 hours
            string deleteQueryTemplate = @"
                DELETE FROM [CMR_IOT_2].[dbo].[S_RW_{0}]
                WHERE [Time_Stamp] < DATEADD(HOUR, -48, GETDATE())";

            // Create a SQL connection
            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Loop through tables S_RW_1 to S_RW_15
                    for (int i = 1; i <= 15; i++)
                    {
                        string deleteQuery = string.Format(deleteQueryTemplate, i);

                        // Create SQL command
                        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                        {
                            // Execute the DELETE command and get the number of affected rows
                            int rowsAffected = command.ExecuteNonQuery();
                            totalRowsDeleted += rowsAffected;

                            // Log the number of deleted rows for each table
                            Console.WriteLine($"Deleted {rowsAffected} rows from S_RW_{i}");
                        }
                    }

                    return totalRowsDeleted;
                }
                catch (Exception ex)
                {
                    // Handle any potential errors here
                    MessageBox.Show("Error deleting old records: " + ex.Message);
                    return -1;
                }
            }
        }


        // WireLess Module Test Function  =======================

        static string PingTest(string ipAddress)
        {
            Ping ping = new Ping();
            try
            {
                PingReply reply = ping.Send(ipAddress);

                // Return "OK" if the ping is successful, otherwise return "NG"
                if (reply.Status == IPStatus.Success)
                {
                    return "OK";
                }
                else
                {
                    return "NG";
                }
            }
            catch (PingException)
            {
                // Return "NG" if there is any exception (e.g., network unreachable)
                return "NG";
            }
        }





















        private void Form1_Load(object sender, EventArgs e)
        {
            //  InitializeTransparency();
            timer1.Start();
            log_clean_TMR.Interval = 4 * 60 * 60 * 1000;
            log_clean_TMR.Start();
            LoadMachineNumbers();
            LoadEventLog();
            furnace_data_dt = GetFurnaceData();
            InsertEvent("Application", "Application Start");
            LoadEventLog();
            backgroundWorker_PLC.RunWorkerAsync();

            // all button diable 

            guna2Button1.Enabled = false;
            guna2Button16.Enabled = false;
            guna2Button13.Enabled = false;
            guna2Button15.Enabled = false;
            guna2Button14.Enabled = false;
            guna2Button10.Enabled = false;
            guna2Button12.Enabled = true;
            guna2Button11.Enabled = false;
        }


        // function to check the internate conncetion and return OK and NG 

        public async Task<string> CheckInternetConnectionAsync(HttpClient httpClient)
        {
            try
            {
                using (var client = httpClient)
                {
                    await client.GetAsync("http://www.google.com");
                    return "OK";
                }
            }
            catch
            {
                return "NG";
            }
        }


        // Data Log_Function_ON_Cloud-------------------------------------------------------------------------------------------------------


        public async Task DataLogCloudAsync(
         string Machine_No,
         string machine_Name,
         int current_level,
         int level_in_per,
         int Levelkg,
         int Ul,
         int ll,
         int dl,
         string status,
         int refil_time,
         float consump_rate,
         float otif,
         int sensor_status)
        {
            try
            {
                // Initialize the MongoDB client and collection
                var client = new MongoClient(DB_Conn_cloud);
                var database = client.GetDatabase("Arsti_CMR_DB");
                var collection = database.GetCollection<BsonDocument>("Sensor_Data");

                // Get the current UTC time and adjust for IST if needed
                DateTime utcTime = DateTime.UtcNow;

                // Create the BSON document
                var document = new BsonDocument
        {
            {"Time_Stamp", DateTime.Now.AddHours(-8) },
            {"Machine_No", Machine_No },
            {"Machine_Name", machine_Name },
            {"Current_Level", current_level },
            {"%_Level", level_in_per },
            {"Level_KG", Levelkg },
            {"UL", Ul },
            {"LL", ll },
            {"DL", dl },
            {"Status", status},
            {"Refilling_Time", refil_time },
            {"Consump_Rate", consump_rate },
            {"%_OTIF", otif },
            {"Event", sensor_status },
            {"Plan", 25 }
        };

                // Insert the document into the collection
                await collection.InsertOneAsync(document);
            }
            catch (Exception ex)
            {
                // Handle exceptions and log error details
                Console.WriteLine($"Error logging data to cloud: {ex.Message}");
                // Optionally, log the exception to a file or monitoring system
            }
        }


        // Actaul Weight Data Log on Cloud =================================
        public async Task DataLog_Weight_Plan()
        {

            string AIN_Plan_value = GetCurrentHourPlans();

            try
            {
                // Initialize the MongoDB client and collection
                var client = new MongoClient(DB_Conn_cloud);
                var database = client.GetDatabase("Arsti_CMR_DB");
                var collection = database.GetCollection<BsonDocument>("Actaul_Weight");

                // Get the current UTC time and adjust for IST if needed
                DateTime utcTime = DateTime.UtcNow;

                // Create the BSON document
                var document = new BsonDocument
        {
            {"Time_Stamp", DateTime.Now.AddHours(-8) },
            {"Last_Hrs_CIN_Weight", textBox7.Text },
            {"Last_Hrs_AIN_Weight", textBox8.Text },
            {"Current_Hrs_CIN_Weight", textBox9.Text },
            {"Current_Hrs_AIN_Weight", textBox11.Text },
            {"AIN_Plan",AIN_Plan_value}

        };

                // Insert the document into the collection
                await collection.InsertOneAsync(document);
            }
            catch (Exception ex)
            {
                // Handle exceptions and log error details
                Console.WriteLine($"Error logging data to cloud: {ex.Message}");
                // Optionally, log the exception to a file or monitoring system
            }
        }

























        // Get Furnace Refiling Time in Minute  and Consumption rate  and Otif ---------------------------------------------------------------------------------------------------------
        private void refiling_time()
        {
            try
            {
                Machine[] metalChannels = new Machine[]
                {
            MC_1, MC_2, MC_3, MC_4, MC_5, MC_6, MC_7, MC_8, MC_9, MC_10,
            MC_11, MC_12, MC_13, MC_14, MC_15
                };

                for (int i = 0; i < metalChannels.Length; i++)
                {
                    try
                    {
                        // Calculate and assign values for each machine
                        metalChannels[i].RefilingTime = Consumption_Rate.CalculateRefillingTime($"S_RW_{i + 1}", metalChannels[i].LL);
                        metalChannels[i].ConsumptionRateKg = Consumption_Rate.ConsumptionRateInKgPerMin($"S_RW_{i + 1}", metalChannels[i].WeightFactor);
                        metalChannels[i].OTIF = Consumption_Rate.FurnaceOtif($"S_RW_{i + 1}", metalChannels[i].LL);
                    }
                    catch (Exception ex)
                    {
                        // Handle individual machine errors
                        Console.WriteLine($"Error processing Machine S_RW_{i + 1}: {ex.Message}");
                        // Optional: Log more details or skip to the next machine
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle unexpected errors in the overall method
                Console.WriteLine($"Unexpected error in the refiling_time method: {ex.Message}");
            }
        }




        // Read Weighing Scale Data =========================================================================================


        private void LoadLaddleData()
        {
            string query = @"SELECT Top 100
                [weigh_date] as [ Weight date ], 
                [laddle_no] as [Laddle No], 
                [gwt] as [Gross Weight in KG], 
                [twt]as [Laddle Weight in KG], 
                [gwttime] as [Gross Weight Time], 
                [twttime] as [ Laddle Weight Time], 
                ([gwt] - [twt]) AS NetWeight 
            FROM 
                [laddle_weigh].[dbo].[weigh_transaction]

            ORDER BY 
                 weigh_slipno Desc";
            try
            {


                using (SqlConnection connection = new SqlConnection(DB_CON_Weighing))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            connection.Open();
                            command.CommandTimeout = 60;
                            adapter.Fill(dataTable);


                            this.BeginInvoke((MethodInvoker)delegate
                            {
                                dataGridView2.DataSource = dataTable;
                            });


                        }
                    }
                }
            }
            catch (Exception ex) { }
        }

        // get Currect and Last Hrs Material Movement Detals ======================================

        decimal cinWeightLastHour;
        decimal ainWeightLastHour;
        decimal cinWeightCurrentHour;
        decimal ainWeightCurrentHour;


        // Laddle Weight from Weighing Scale DB ============================
        private void get_ladle_weight_sun()
        {
            var weights = GetLaddleWeightSums();
            cinWeightLastHour = weights.CIN_Weight_Last_Hour;
            ainWeightLastHour = weights.AIN_Weight_Last_Hour;
            cinWeightCurrentHour = weights.CIN_Weight_Current_Hour;
            ainWeightCurrentHour = weights.AIN_Weight_Current_Hour;

        }






        private (decimal CIN_Weight_Last_Hour, decimal AIN_Weight_Last_Hour, decimal CIN_Weight_Current_Hour, decimal AIN_Weight_Current_Hour) GetLaddleWeightSums()
        {
            string query = @"
        SELECT 
            SUM(CASE WHEN [laddle_no] LIKE 'L%' AND [twttime] >= DATEADD(HOUR, DATEDIFF(HOUR, 0, GETDATE()) - 1, 0) AND [twttime] < DATEADD(HOUR, DATEDIFF(HOUR, 0, GETDATE()), 0) THEN ([gwt] - [twt]) ELSE 0 END) AS CIN_Weight_Last_Hour,
            SUM(CASE WHEN [laddle_no] LIKE 'A%' AND [twttime] >= DATEADD(HOUR, DATEDIFF(HOUR, 0, GETDATE()) - 1, 0) AND [twttime] < DATEADD(HOUR, DATEDIFF(HOUR, 0, GETDATE()), 0) THEN ([gwt] - [twt]) ELSE 0 END) AS AIN_Weight_Last_Hour,
            SUM(CASE WHEN [laddle_no] LIKE 'L%' AND [twttime] >= DATEADD(HOUR, DATEDIFF(HOUR, 0, GETDATE()), 0) THEN ([gwt] - [twt]) ELSE 0 END) AS CIN_Weight_Current_Hour,
            SUM(CASE WHEN [laddle_no] LIKE 'A%' AND [twttime] >= DATEADD(HOUR, DATEDIFF(HOUR, 0, GETDATE()), 0) THEN ([gwt] - [twt]) ELSE 0 END) AS AIN_Weight_Current_Hour
        FROM [laddle_weigh].[dbo].[weigh_transaction]
        WHERE [twt] != 0
          AND [twttime] >= DATEADD(HOUR, DATEDIFF(HOUR, 0, GETDATE()) - 1, 0)";

            decimal cinWeightLastHour = 0;
            decimal ainWeightLastHour = 0;
            decimal cinWeightCurrentHour = 0;
            decimal ainWeightCurrentHour = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(DB_CON_Weighing))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cinWeightLastHour = reader.IsDBNull(0) ? 0 : Convert.ToDecimal(reader.GetDouble(0));
                                ainWeightLastHour = reader.IsDBNull(1) ? 0 : Convert.ToDecimal(reader.GetDouble(1));
                                cinWeightCurrentHour = reader.IsDBNull(2) ? 0 : Convert.ToDecimal(reader.GetDouble(2));
                                ainWeightCurrentHour = reader.IsDBNull(3) ? 0 : Convert.ToDecimal(reader.GetDouble(3));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed
                Console.WriteLine(ex.Message); // or log the exception
            }

            return (cinWeightLastHour, ainWeightLastHour, cinWeightCurrentHour, ainWeightCurrentHour);
        }












        private async void backgroundWorker_PLC_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            PLC.ActLogicalStationNumber = 1;
            PLC_2.ActLogicalStationNumber = 2;
            while (true)
            {
                await Task.Delay(10000);
                //Invoke(new Action(() =>
                //{
                //    textBox7.Text = ((ReadAndWriteModbusData(2122,2125,16)[0])).ToString();
                //}));


                //await Task.Delay(1000);
                //Invoke(new Action(() =>
                //{
                //    textBox8.Text = ReadAndWriteModbusData(2022,2025,16)[0].ToString();
                //}));



                //await Task.Delay(1000);
                //Invoke(new Action(() =>
                //{
                //    textBox9.Text = ReadAndWriteModbusData(2042,2045,32)[0].ToString();
                //}));





                int status = PLC.Open();
                int ststus_2 = PLC_2.Open();
                if (status == 0)
                {
                    Invoke(new Action(() =>
                    {
                        textBox3.Text = "Connected";
                        textBox3.BackColor = Color.Green;
                    }));

                    if (ststus_2 == 0)
                    {
                        Invoke(new Action(() =>
                        {
                            textBox10.Text = "Connected";
                            textBox10.BackColor = Color.Green;
                        }));

                        Get_Sensor_data_from_PLC_2();// Get Sensor Data from PLC-2


                    }

                    else
                    {
                        Invoke(new Action(() =>
                        {
                            textBox10.Text = "Disconnected";
                            textBox10.BackColor = Color.Red;
                            InsertEvent("PLC-2", "PLC-2 Power Failure or Communication break ");
                            LoadEventLog();
                        }));


                    }






                    Get_Sensor_data_from_PLC(); // Sensor Level Data 
                    Get_Sensor_Status_from_PLC(); // Sensor Fault Status 
                    Display_Sensor_Raw_Value();
                    Get_Sesnor_Actual_Value();
                    Display_Sesnor_Actual_Level();
                    Progress_Bar_Display();
                    LoadLaddleData(); // get Weighing Scale Data 
                    get_ladle_weight_sun(); // Get Laddle Weight 
                    Display_Laddle_Weight_SUM();
                   // Isert_Sesnor_data_local_log();
                    Machine_Status_Update();
                    Isert_Sesnor_data_local_log();
                    get_weightlevel();
                    refiling_time();
                    sensor_status_log(); // Sensor Event Log 
                    LoadEventLog(); // Display for Log Event 






                //    write_lamp_data_to_plc();
                    await Task.Delay(50000);
                    await data_log_on_cloud();
                    await DataLog_Weight_Plan();

                }
                else
                {
                    Invoke(new Action(() =>
                    {
                        textBox3.Text = "Disconnected";
                        textBox3.BackColor = Color.Red;
                        InsertEvent("PLC-1", "PLC-1 Power Failure or Communication break ");
                        LoadEventLog();
                    }));

                }
                PLC.Close();
                PLC_2.Close();

            }


        }

        // All sesnor Data log in Cloud ==================================================================================================
        private async Task data_log_on_cloud()
        {
            try
            {
                Machine[] metalChannels = new Machine[]
                {
            MC_1, MC_2, MC_3, MC_4, MC_5, MC_6, MC_7, MC_8, MC_9, MC_10,
            MC_11, MC_12, MC_13, MC_14, MC_15
                };

                for (int i = 0; i < metalChannels.Length; i++)
                {
                    try
                    {
                        // Perform data logging for each machine
                        await DataLogCloudAsync(
                            furnace_data_dt.Rows[i]["Machine_No"].ToString(),
                            furnace_data_dt.Rows[i]["Machine_Name"].ToString(),
                            metalChannels[i].CurrentLevel,
                            metalChannels[i].CurrentLevelPer,
                            metalChannels[i].CurrentLevelKg,
                            metalChannels[i].UL,
                            metalChannels[i].LL,
                            metalChannels[i].DL,
                            metalChannels[i].Status,
                            metalChannels[i].RefilingTime,
                            metalChannels[i].ConsumptionRateKg,
                            metalChannels[i].OTIF,
                            metalChannels[i].sensor_status
                        );
                    }
                    catch (Exception ex)
                    {
                        // Log or handle individual machine errors
                        //Console.WriteLine($"Error logging data for Machine {metalChannels[i].Name}: {ex.Message}");
                        // Optionally, continue to the next machine
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle unexpected errors in the overall method
                Console.WriteLine($"Unexpected error in data logging process: {ex.Message}");
            }
        }



        // Tower Lamp Logic===========================================================================================

        private void Towerlamplogic()
        {

            Machine[] metalChannels = new Machine[]
             {
                MC_1, MC_2, MC_3, MC_4, MC_5, MC_6, MC_7, MC_8, MC_9, MC_10,
                MC_11, MC_12, MC_13, MC_14, MC_15
             };

            foreach (var mc in metalChannels)
            {
                if (mc.CurrentLevel == 0)
                {
                    mc.Lamp_status = 0;
                }
                else if (mc.CurrentLevel > mc.UL)
                {
                    mc.Lamp_status = 1;
                }
                else if (mc.CurrentLevel < mc.LL)
                {
                    mc.Lamp_status = 3;
                }
                else if (mc.CurrentLevel < mc.UL)
                {
                    mc.Lamp_status = 2;
                }
            }

        }

        private void write_lamp_data_to_plc()
        {
            Towerlamplogic();
            Machine[] metalChannels = new Machine[]
            {
                MC_1, MC_2, MC_3, MC_4, MC_5, MC_6, MC_7, MC_8, MC_9, MC_10,
                MC_11, MC_12, MC_13, MC_14, MC_15
            };

            for (int i = 0; i < metalChannels.Length; i++)
            {
                PLC.SetDevice($"D{2150 + i}", metalChannels[i].Lamp_status);
            }


        }
















        // get weight and limits 
        private void get_weightlevel()
        {
            Invoke(new Action(() =>
            {
                // Assuming that 'metalChannels' is an array of Machine objects (e.g., MC_1, MC_2, ..., MC_15)
                Machine[] metalChannels = { MC_1, MC_2, MC_3, MC_4, MC_5, MC_6, MC_7, MC_8, MC_9, MC_10, MC_11, MC_12, MC_13, MC_14, MC_15 };

                for (int i = 0; i < metalChannels.Length; i++)
                {
                    try
                    {
                        // Try to read values from the DataTable and assign to the metalChannels array
                        metalChannels[i].WeightFactor = Convert.ToSingle(furnace_data_dt.Rows[i]["Weight_Factor_per_mm"]);
                        metalChannels[i].CurrentLevelKg = Consumption_Rate.CalculateLevelInKg($"S_RW_{i + 1}", metalChannels[i].WeightFactor);

                        metalChannels[i].UL = Convert.ToInt16(furnace_data_dt.Rows[i]["Yellow_Zone"]);
                        metalChannels[i].LL = Convert.ToInt16(furnace_data_dt.Rows[i]["Red_Zone"]);
                        metalChannels[i].DL = Convert.ToInt16(furnace_data_dt.Rows[i]["No_Metal_Zone"]);
                    }
                    catch (FormatException formatEx)
                    {
                        // Handle errors related to type conversion (e.g., invalid format for numbers)
                        Console.WriteLine($"Format error at index {i}: {formatEx.Message}");
                    }
                    catch (IndexOutOfRangeException indexEx)
                    {
                        // Handle cases where the row index is out of range or DataTable columns are missing
                        Console.WriteLine($"Index error at index {i}: {indexEx.Message}");
                    }
                    catch (Exception ex)
                    {
                        // Handle any other unexpected errors
                        Console.WriteLine($"Unexpected error at index {i}: {ex.Message}");
                    }
                }
            }));
        }


        private void lamp_status()
        {

            Invoke(new Action(() =>
            {



            }));













        }















        private void sensor_status_log()
        {
            if (MC_1.sensor_status == 1)
            {
                InsertEvent(machineNos[0], "Sensor Value Out off Range");
                PLC.SetDevice("M105", 0);
            }
            if (MC_2.sensor_status == 1)
            {
                InsertEvent(machineNos[1], "Sensor Value Out off Range");
                PLC.SetDevice("M115", 0);
            }
            if (MC_3.sensor_status == 1)
            {
                InsertEvent(machineNos[2], "Sensor Value Out off Range");
                PLC.SetDevice("M125", 0);
            }
            if (MC_4.sensor_status == 1)
            {
                InsertEvent(machineNos[3], "Sensor Value Out off Range");
                PLC.SetDevice("M135", 0);
            }
            if (MC_5.sensor_status == 1)
            {
                InsertEvent(machineNos[4], "Sensor Value Out off Range");
                PLC.SetDevice("M145", 0);
            }
            if (MC_6.sensor_status == 1)
            {
                InsertEvent(machineNos[5], "Sensor Value Out off Range");
                PLC.SetDevice("M155", 0);
            }
            if (MC_7.sensor_status == 1)
            {
                InsertEvent(machineNos[6], "Sensor Value Out off Range");
                PLC.SetDevice("M165", 0);
            }
            if (MC_8.sensor_status == 1)
            {
                InsertEvent(machineNos[7], "Sensor Value Out off Range");
                PLC.SetDevice("M175", 0);
            }




        }

        private void Machine_Status_Update()
        {
            Invoke(new Action(() =>
            {
                label56.Text = Consumption_Rate.GetOperationalStatus("S_RW_1");
                label56.ForeColor = (label56.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_1.Status = label56.Text;

                label59.Text = Consumption_Rate.GetOperationalStatus("S_RW_2");
                label59.ForeColor = (label59.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_2.Status = label59.Text;

                label63.Text = Consumption_Rate.GetOperationalStatus("S_RW_3");
                label63.ForeColor = (label63.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_3.Status = label63.Text;

                label61.Text = Consumption_Rate.GetOperationalStatus("S_RW_4");
                label61.ForeColor = (label61.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_4.Status = label61.Text;

                label72.Text = Consumption_Rate.GetOperationalStatus("S_RW_5");
                label72.ForeColor = (label72.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_5.Status = label72.Text;

                label70.Text = Consumption_Rate.GetOperationalStatus("S_RW_6");
                label70.ForeColor = (label70.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_6.Status = label70.Text;

                label68.Text = Consumption_Rate.GetOperationalStatus("S_RW_7");
                label68.ForeColor = (label68.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_7.Status = label68.Text;

                label66.Text = Consumption_Rate.GetOperationalStatus("S_RW_8");
                label66.ForeColor = (label66.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_8.Status = label66.Text;

                label80.Text = Consumption_Rate.GetOperationalStatus("S_RW_9");
                label80.ForeColor = (label80.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_9.Status = label80.Text;

                label78.Text = Consumption_Rate.GetOperationalStatus("S_RW_10");
                label78.ForeColor = (label78.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_10.Status = label78.Text;

                label76.Text = Consumption_Rate.GetOperationalStatus("S_RW_11");
                label76.ForeColor = (label76.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_11.Status = label76.Text;

                label74.Text = Consumption_Rate.GetOperationalStatus("S_RW_12");
                label74.ForeColor = (label74.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_12.Status = label74.Text;

                label82.Text = Consumption_Rate.GetOperationalStatus("S_RW_13");
                label82.ForeColor = (label82.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_13.Status = label82.Text;

                label84.Text = Consumption_Rate.GetOperationalStatus("S_RW_14");
                label84.ForeColor = (label84.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_14.Status = label84.Text;

                label86.Text = Consumption_Rate.GetOperationalStatus("S_RW_15");
                label86.ForeColor = (label86.Text == "Stopped") ? Color.Red : Color.DarkGreen;
                MC_15.Status = label86.Text;

            }));
        }


        // insert sesnor data into local log ----------------------------------------------------------------------------------------------------
        private void Isert_Sesnor_data_local_log()
        {
            // Assuming you have an array or list of machine objects
            Machine[] machines = { MC_1, MC_2, MC_3, MC_4, MC_5, MC_6, MC_7, MC_8, MC_9, MC_10, MC_11, MC_12, MC_13, MC_14, MC_15 };

            int numMachines = machines.Length;
            int rowsCount = furnace_data_dt.Rows.Count;

            // First loop to populate Machine_No in the machines array
            for (int i = 0; i < Math.Min(numMachines, rowsCount); i++)
            {
                try
                {
                    machines[i].Machine_No = furnace_data_dt.Rows[i]["Machine_No"].ToString();
                }
                catch (Exception ex)
                {
                    // Log the error and continue processing
                    Console.WriteLine($"Error processing Machine_No at index {i}: {ex.Message}");
                }
            }

            // Assuming you have an array or list of machine objects
            Machine[] machines_1 = { MC_1, MC_2, MC_3, MC_4, MC_5, MC_6, MC_7, MC_8, MC_9, MC_10, MC_11, MC_12, MC_13, MC_14, MC_15 };

            // Second loop to insert data into the database
            for (int i = 0; i < machines_1.Length; i++)
            {
                try
                {
                    // Only insert if Sensor_value is greater than 0
                    if (machines[i].Sensor_value > 0)
                    {
                        string tableName = "S_RW_" + (i + 1);
                        InsertFurnaceData(tableName, machines[i].Machine_No, machines[i].CurrentLevel, machines[i].Status);
                    }
                }
                catch (SqlException sqlEx)
                {
                    // Handle database-related errors (e.g., connection issues, SQL query errors)
                    Console.WriteLine($"SQL Error while inserting data for Machine {machines[i].Machine_No}: {sqlEx.Message}");
                }
                catch (Exception ex)
                {
                    // Handle other general errors (e.g., null reference, etc.)
                    Console.WriteLine($"Error processing Machine {machines[i].Machine_No}: {ex.Message}");
                }
            }
        }


        private void Progress_Bar_Display()
        {
            Invoke(new Action(() =>
            {
                // For MC_1
                int currentLevel_1 = MC_1.CurrentLevel;
                int furnaceDepth_1 = Convert.ToInt16(furnace_data_dt.Rows[0]["Furnace_Depth"]);
                int percentage_1 = (currentLevel_1 * 100) / furnaceDepth_1;
                MC_1.CurrentLevelPer = Math.Max(0, Math.Min(percentage_1, 110));
                progressBar1.Value = MC_1.CurrentLevelPer;
                label6.Text = MC_1.CurrentLevelPer.ToString() + " %";




                // For MC_2
                int currentLevel_2 = MC_2.CurrentLevel;
                int furnaceDepth_2 = Convert.ToInt16(furnace_data_dt.Rows[1]["Furnace_Depth"]);
                int percentage_2 = (currentLevel_2 * 100) / furnaceDepth_2;
                MC_2.CurrentLevelPer = Math.Max(0, Math.Min(percentage_2, 110));
                progressBar2.Value = MC_2.CurrentLevelPer;
                label11.Text = MC_2.CurrentLevelPer.ToString() + " %";

                // For MC_3
                int currentLevel_3 = MC_3.CurrentLevel;
                int furnaceDepth_3 = Convert.ToInt16(furnace_data_dt.Rows[2]["Furnace_Depth"]);
                int percentage_3 = (currentLevel_3 * 100) / furnaceDepth_3;
                MC_3.CurrentLevelPer = Math.Max(0, Math.Min(percentage_3, 110));
                progressBar3.Value = MC_3.CurrentLevelPer;
                label14.Text = MC_3.CurrentLevelPer.ToString() + " %";

                // For MC_4
                int currentLevel_4 = MC_4.CurrentLevel;
                int furnaceDepth_4 = Convert.ToInt16(furnace_data_dt.Rows[3]["Furnace_Depth"]);
                int percentage_4 = (currentLevel_4 * 100) / furnaceDepth_4;
                MC_4.CurrentLevelPer = Math.Max(0, Math.Min(percentage_4, 110));
                progressBar6.Value = MC_4.CurrentLevelPer;
                label23.Text = MC_4.CurrentLevelPer.ToString() + " %";

                // For MC_5
                int currentLevel_5 = MC_5.CurrentLevel;
                int furnaceDepth_5 = Convert.ToInt16(furnace_data_dt.Rows[4]["Furnace_Depth"]);
                int percentage_5 = (currentLevel_5 * 100) / furnaceDepth_5;
                MC_5.CurrentLevelPer = Math.Max(0, Math.Min(percentage_5, 110));
                progressBar5.Value = MC_5.CurrentLevelPer;
                label20.Text = MC_5.CurrentLevelPer.ToString() + " %";
                // For MC_6
                int currentLevel_6 = MC_6.CurrentLevel;
                int furnaceDepth_6 = Convert.ToInt16(furnace_data_dt.Rows[5]["Furnace_Depth"]);
                int percentage_6 = (currentLevel_6 * 100) / furnaceDepth_6;
                MC_6.CurrentLevelPer = Math.Max(0, Math.Min(percentage_6, 110));
                progressBar4.Value = MC_6.CurrentLevelPer;
                label19.Text = MC_6.CurrentLevelPer.ToString() + " %";
                // For MC_7
                int currentLevel_7 = MC_7.CurrentLevel;
                int furnaceDepth_7 = Convert.ToInt16(furnace_data_dt.Rows[6]["Furnace_Depth"]);
                int percentage_7 = (currentLevel_7 * 100) / furnaceDepth_7;
                MC_7.CurrentLevelPer = Math.Max(0, Math.Min(percentage_7, 110));
                progressBar12.Value = MC_7.CurrentLevelPer;
                label41.Text = MC_7.CurrentLevelPer.ToString() + " %";
                // For MC_8
                int currentLevel_8 = MC_8.CurrentLevel;
                int furnaceDepth_8 = Convert.ToInt16(furnace_data_dt.Rows[7]["Furnace_Depth"]);
                int percentage_8 = (currentLevel_8 * 100) / furnaceDepth_8;
                MC_8.CurrentLevelPer = Math.Max(0, Math.Min(percentage_8, 110));
                progressBar11.Value = MC_8.CurrentLevelPer;
                label38.Text = MC_8.CurrentLevelPer.ToString() + " %";
                // For MC_9
                int currentLevel_9 = MC_9.CurrentLevel;
                int furnaceDepth_9 = Convert.ToInt16(furnace_data_dt.Rows[8]["Furnace_Depth"]);
                int percentage_9 = (currentLevel_9 * 100) / furnaceDepth_9;
                MC_9.CurrentLevelPer = Math.Max(0, Math.Min(percentage_9, 110));
                progressBar10.Value = MC_9.CurrentLevelPer;
                label37.Text = MC_9.CurrentLevelPer.ToString() + " %";
                // For MC_10
                int currentLevel_10 = MC_10.CurrentLevel;
                int furnaceDepth_10 = Convert.ToInt16(furnace_data_dt.Rows[9]["Furnace_Depth"]);
                int percentage_10 = (currentLevel_10 * 100) / furnaceDepth_10;
                MC_10.CurrentLevelPer = Math.Max(0, Math.Min(percentage_10, 110));
                progressBar9.Value = MC_10.CurrentLevelPer;
                label32.Text = MC_10.CurrentLevelPer.ToString() + " %";
                // For MC_11

                int currentLevel_11 = MC_11.CurrentLevel;
                int furnaceDepth_11 = Convert.ToInt16(furnace_data_dt.Rows[10]["Furnace_Depth"]);
                int percentage_11 = (currentLevel_11 * 100) / furnaceDepth_11;
                MC_11.CurrentLevelPer = Math.Max(0, Math.Min(percentage_11, 110));
                progressBar8.Value = MC_11.CurrentLevelPer;
                label29.Text = MC_11.CurrentLevelPer.ToString() + " %";
                // For MC_12
                int currentLevel_12 = MC_12.CurrentLevel;
                int furnaceDepth_12 = Convert.ToInt16(furnace_data_dt.Rows[11]["Furnace_Depth"]);
                int percentage_12 = (currentLevel_12 * 100) / furnaceDepth_12;
                MC_12.CurrentLevelPer = Math.Max(0, Math.Min(percentage_12, 110));
                progressBar7.Value = MC_12.CurrentLevelPer;
                label28.Text = MC_12.CurrentLevelPer.ToString() + " %";
                // For MC_13
                int currentLevel_13 = MC_13.CurrentLevel;
                int furnaceDepth_13 = Convert.ToInt16(furnace_data_dt.Rows[12]["Furnace_Depth"]);
                int percentage_13 = (currentLevel_13 * 100) / furnaceDepth_13;
                MC_13.CurrentLevelPer = Math.Max(0, Math.Min(percentage_13, 110));
                progressBar15.Value = MC_13.CurrentLevelPer;
                label50.Text = MC_13.CurrentLevelPer.ToString() + " %";
                // For MC_14
                int currentLevel_14 = MC_14.CurrentLevel;
                int furnaceDepth_14 = Convert.ToInt16(furnace_data_dt.Rows[13]["Furnace_Depth"]);
                int percentage_14 = (currentLevel_14 * 100) / furnaceDepth_14;
                MC_14.CurrentLevelPer = Math.Max(0, Math.Min(percentage_14, 110));
                progressBar14.Value = MC_14.CurrentLevelPer;
                label47.Text = MC_14.CurrentLevelPer.ToString() + " %";
                // For MC_15
                int currentLevel_15 = MC_15.CurrentLevel;
                int furnaceDepth_15 = Convert.ToInt16(furnace_data_dt.Rows[14]["Furnace_Depth"]);
                int percentage_15 = (currentLevel_15 * 100) / furnaceDepth_15;
                MC_15.CurrentLevelPer = Math.Max(0, Math.Min(percentage_15, 110));
                progressBar13.Value = MC_15.CurrentLevelPer;
                label46.Text = MC_15.CurrentLevelPer.ToString() + " %";


            }));
        }

        private void Get_Sensor_data_from_PLC()
        {
            PLC.GetDevice("D200", out MC_1.Sensor_value);
            PLC.GetDevice("D210", out MC_2.Sensor_value);
            PLC.GetDevice("D220", out MC_3.Sensor_value);
            PLC.GetDevice("D230", out MC_4.Sensor_value);
            PLC.GetDevice("D240", out MC_5.Sensor_value);
            PLC.GetDevice("D250", out MC_6.Sensor_value);
            PLC.GetDevice("D260", out MC_7.Sensor_value);
            PLC.GetDevice("D270", out MC_8.Sensor_value);
            //PLC.GetDevice("D2116", out MC_9.Sensor_value);
            //PLC.GetDevice("D2118", out MC_10.Sensor_value);
            //PLC.GetDevice("D2120", out MC_11.Sensor_value);
            //PLC.GetDevice("D2122", out MC_12.Sensor_value);
            //PLC.GetDevice("D2124", out MC_13.Sensor_value);
            //PLC.GetDevice("D2126", out MC_14.Sensor_value);
            //PLC.GetDevice("D2128", out MC_15.Sensor_value);
        }


        private void Get_Sensor_data_from_PLC_2()
        {
            PLC_2.GetDevice("D200", out MC_9.Sensor_value);
            PLC_2.GetDevice("D210", out MC_10.Sensor_value);
            PLC_2.GetDevice("D220", out MC_11.Sensor_value);
            PLC_2.GetDevice("D230", out MC_12.Sensor_value);
            PLC_2.GetDevice("D240", out MC_13.Sensor_value);
            PLC_2.GetDevice("D250", out MC_14.Sensor_value);
            PLC_2.GetDevice("D260", out MC_15.Sensor_value);
            //PLC.GetDevice("D270", out MC_8.Sensor_value);
            //PLC.GetDevice("D200", out MC_9.Sensor_value);
            //PLC.GetDevice("D2118", out MC_10.Sensor_value);
            //PLC.GetDevice("D2120", out MC_11.Sensor_value);
            //PLC.GetDevice("D2122", out MC_12.Sensor_value);
            //PLC.GetDevice("D2124", out MC_13.Sensor_value);
            //PLC.GetDevice("D2126", out MC_14.Sensor_value);
            //PLC.GetDevice("D2128", out MC_15.Sensor_value);
        }












        private void Get_Sensor_Status_from_PLC()
        {
            PLC.GetDevice("M105", out MC_1.sensor_status);
            PLC.GetDevice("M115", out MC_2.sensor_status);
            PLC.GetDevice("M125", out MC_3.sensor_status);
            PLC.GetDevice("M135", out MC_4.sensor_status);
            PLC.GetDevice("M145", out MC_5.sensor_status);
            PLC.GetDevice("M155", out MC_6.sensor_status);
            PLC.GetDevice("M165", out MC_7.sensor_status);
            PLC.GetDevice("M175", out MC_8.sensor_status);
            MC_9.sensor_status = 0;
            MC_10.sensor_status = 0;
            MC_11.sensor_status = 0;
            MC_12.sensor_status = 0;
            MC_13.sensor_status = 0;
            MC_14.sensor_status = 0;
            MC_15.sensor_status = 0;

            //PLC.GetDevice("D2116", out MC_9.Sensor_value);
            //PLC.GetDevice("D2118", out MC_10.Sensor_value);
            //PLC.GetDevice("D2120", out MC_11.Sensor_value);
            //PLC.GetDevice("D2122", out MC_12.Sensor_value);
            //PLC.GetDevice("D2124", out MC_13.Sensor_value);
            //PLC.GetDevice("D2126", out MC_14.Sensor_value);
            //PLC.GetDevice("D2128", out MC_15.Sensor_value);
        }
        private void Get_Sensor_Status_from_PLC_2()
        {
            PLC_2.GetDevice("M105", out MC_9.sensor_status);
            PLC_2.GetDevice("M115", out MC_10.sensor_status);
            PLC_2.GetDevice("M125", out MC_11.sensor_status);
            PLC_2.GetDevice("M135", out MC_12.sensor_status);
            PLC_2.GetDevice("M145", out MC_13.sensor_status);
            PLC_2.GetDevice("M155", out MC_14.sensor_status);
            PLC_2.GetDevice("M165", out MC_15.sensor_status);
            //PLC.GetDevice("M175", out MC_8.sensor_status);
            //MC_9.sensor_status = 0;
            //MC_10.sensor_status = 0;
            //MC_11.sensor_status = 0;
            //MC_12.sensor_status = 0;
            //MC_13.sensor_status = 0;
            //MC_14.sensor_status = 0;
            //MC_15.sensor_status = 0;

            //PLC.GetDevice("D2116", out MC_9.Sensor_value);
            //PLC.GetDevice("D2118", out MC_10.Sensor_value);
            //PLC.GetDevice("D2120", out MC_11.Sensor_value);
            //PLC.GetDevice("D2122", out MC_12.Sensor_value);
            //PLC.GetDevice("D2124", out MC_13.Sensor_value);
            //PLC.GetDevice("D2126", out MC_14.Sensor_value);
            //PLC.GetDevice("D2128", out MC_15.Sensor_value);
        }
        private void Display_Sensor_Raw_Value()
        {
            Invoke(new Action(() =>
            {
                label88.Text = MC_1.Sensor_value.ToString() + "mm";
                label89.Text = MC_2.Sensor_value.ToString() + "mm";
                label90.Text = MC_3.Sensor_value.ToString() + "mm";
                label91.Text = MC_4.Sensor_value.ToString() + "mm";
                label92.Text = MC_5.Sensor_value.ToString() + "mm";
                label93.Text = MC_6.Sensor_value.ToString() + "mm";
                label94.Text = MC_7.Sensor_value.ToString() + "mm";
                label95.Text = MC_8.Sensor_value.ToString() + "mm";
                label96.Text = MC_9.Sensor_value.ToString() + "mm";
                label97.Text = MC_10.Sensor_value.ToString() + "mm";
                label98.Text = MC_11.Sensor_value.ToString() + "mm";
                label99.Text = MC_12.Sensor_value.ToString() + "mm";
                label100.Text = MC_13.Sensor_value.ToString() + "mm";
                label101.Text = MC_14.Sensor_value.ToString() + "mm";
                label102.Text = MC_15.Sensor_value.ToString() + "mm";

            }));
        }

        private void Display_Sesnor_Actual_Level()
        {
            Invoke(new Action(() =>
            {

                label7.Text = MC_1.CurrentLevel.ToString();
                label10.Text = MC_2.CurrentLevel.ToString();
                label13.Text = MC_3.CurrentLevel.ToString();
                label22.Text = MC_4.CurrentLevel.ToString();
                label18.Text = MC_5.CurrentLevel.ToString();
                label17.Text = MC_6.CurrentLevel.ToString();
                label40.Text = MC_7.CurrentLevel.ToString();
                label36.Text = MC_8.CurrentLevel.ToString();
                label35.Text = MC_9.CurrentLevel.ToString();
                label31.Text = MC_10.CurrentLevel.ToString();
                label27.Text = MC_11.CurrentLevel.ToString();
                label26.Text = MC_12.CurrentLevel.ToString();
                label49.Text = MC_13.CurrentLevel.ToString();
                label45.Text = MC_14.CurrentLevel.ToString();
                label44.Text = MC_15.CurrentLevel.ToString();

            }));
        }

        private void Display_Laddle_Weight_SUM()
        {
            Invoke(new Action(() =>
            {
                textBox7.Text = (cinWeightLastHour / 1000).ToString();
                textBox8.Text = (ainWeightLastHour / 1000).ToString();
                textBox9.Text = (cinWeightCurrentHour / 1000).ToString();
                textBox11.Text = (ainWeightCurrentHour / 1000).ToString();

            }));
        }








        // Final Current Level Calculation -==================================================================
        private void Get_Sesnor_Actual_Value()
        {
            // Calculate the sensor actual value
            int calculatedLevel_1 = CalculateSensorActualValue(
                MC_1.Sensor_value,
                Convert.ToInt16(furnace_data_dt.Rows[0]["Sensor_Value_at_Top_Level"]),
                Convert.ToInt16(furnace_data_dt.Rows[0]["Sheet_Tinkness"]),
                Convert.ToInt16(furnace_data_dt.Rows[0]["Furnace_Gray_Height"]),
                Convert.ToInt16(furnace_data_dt.Rows[0]["Furnace_Depth_2"])
            );

            // Ensure the CurrentLevel does not exceed 600 mm
            MC_1.CurrentLevel = (calculatedLevel_1 > 600) ? 600 : calculatedLevel_1;

            int calculatedLevel_2 = CalculateSensorActualValue(
             MC_2.Sensor_value,
             Convert.ToInt16(furnace_data_dt.Rows[1]["Sensor_Value_at_Top_Level"]),
             Convert.ToInt16(furnace_data_dt.Rows[1]["Sheet_Tinkness"]),
             Convert.ToInt16(furnace_data_dt.Rows[1]["Furnace_Gray_Height"]),
             Convert.ToInt16(furnace_data_dt.Rows[1]["Furnace_Depth_2"])
         );
            MC_2.CurrentLevel = (calculatedLevel_2 > 600) ? 600 : calculatedLevel_2;
            // ... Continue similarly for MC_3 to MC_15

            int calculatedLevel_3 = CalculateSensorActualValue(
                MC_3.Sensor_value,
                Convert.ToInt16(furnace_data_dt.Rows[2]["Sensor_Value_at_Top_Level"]),
                Convert.ToInt16(furnace_data_dt.Rows[2]["Sheet_Tinkness"]),
                Convert.ToInt16(furnace_data_dt.Rows[2]["Furnace_Gray_Height"]),
                Convert.ToInt16(furnace_data_dt.Rows[2]["Furnace_Depth_2"])
            );
            MC_3.CurrentLevel = (calculatedLevel_3 > 600) ? 600 : calculatedLevel_3;

            int calculatedLevel_4 = CalculateSensorActualValue(
              MC_4.Sensor_value,
              Convert.ToInt16(furnace_data_dt.Rows[3]["Sensor_Value_at_Top_Level"]),
              Convert.ToInt16(furnace_data_dt.Rows[3]["Sheet_Tinkness"]),
              Convert.ToInt16(furnace_data_dt.Rows[3]["Furnace_Gray_Height"]),
              Convert.ToInt16(furnace_data_dt.Rows[3]["Furnace_Depth_2"])
          );
            MC_4.CurrentLevel = (calculatedLevel_4 > 600) ? 600 : calculatedLevel_4;



            int calculatedLevel_5 = CalculateSensorActualValue(
              MC_5.Sensor_value,
              Convert.ToInt16(furnace_data_dt.Rows[4]["Sensor_Value_at_Top_Level"]),
              Convert.ToInt16(furnace_data_dt.Rows[4]["Sheet_Tinkness"]),
              Convert.ToInt16(furnace_data_dt.Rows[4]["Furnace_Gray_Height"]),
              Convert.ToInt16(furnace_data_dt.Rows[4]["Furnace_Depth_2"])
          );
            MC_5.CurrentLevel = (calculatedLevel_5 > 600) ? 600 : calculatedLevel_5;


            int calculatedLevel_6 = CalculateSensorActualValue(
                MC_6.Sensor_value,
                Convert.ToInt16(furnace_data_dt.Rows[5]["Sensor_Value_at_Top_Level"]),
                Convert.ToInt16(furnace_data_dt.Rows[5]["Sheet_Tinkness"]),
                Convert.ToInt16(furnace_data_dt.Rows[5]["Furnace_Gray_Height"]),
                Convert.ToInt16(furnace_data_dt.Rows[5]["Furnace_Depth_2"])
            );

            MC_6.CurrentLevel = (calculatedLevel_6 > 600) ? 600 : calculatedLevel_6;

            int calculatedLevel_7 = CalculateSensorActualValue(
                MC_7.Sensor_value,
                Convert.ToInt16(furnace_data_dt.Rows[6]["Sensor_Value_at_Top_Level"]),
                Convert.ToInt16(furnace_data_dt.Rows[6]["Sheet_Tinkness"]),
                Convert.ToInt16(furnace_data_dt.Rows[6]["Furnace_Gray_Height"]),
                Convert.ToInt16(furnace_data_dt.Rows[6]["Furnace_Depth_2"])
            );
            MC_7.CurrentLevel = (calculatedLevel_7 > 600) ? 600 : calculatedLevel_7;


            int calculatedLevel_8 = CalculateSensorActualValue(
                MC_8.Sensor_value,
                Convert.ToInt16(furnace_data_dt.Rows[7]["Sensor_Value_at_Top_Level"]),
                Convert.ToInt16(furnace_data_dt.Rows[7]["Sheet_Tinkness"]),
                Convert.ToInt16(furnace_data_dt.Rows[7]["Furnace_Gray_Height"]),
                Convert.ToInt16(furnace_data_dt.Rows[7]["Furnace_Depth_2"])
            );

            MC_8.CurrentLevel = (calculatedLevel_8 > 600) ? 600 : calculatedLevel_8;


            int calculatedLevel_9 = CalculateSensorActualValue(
                MC_9.Sensor_value,
                Convert.ToInt16(furnace_data_dt.Rows[8]["Sensor_Value_at_Top_Level"]),
                Convert.ToInt16(furnace_data_dt.Rows[8]["Sheet_Tinkness"]),
                Convert.ToInt16(furnace_data_dt.Rows[8]["Furnace_Gray_Height"]),
                Convert.ToInt16(furnace_data_dt.Rows[8]["Furnace_Depth_2"])
            );
            MC_9.CurrentLevel = (calculatedLevel_9 > 700) ? 700 : calculatedLevel_9;

            int calculatedLevel_10 = CalculateSensorActualValue(
              MC_10.Sensor_value,
              Convert.ToInt16(furnace_data_dt.Rows[9]["Sensor_Value_at_Top_Level"]),
              Convert.ToInt16(furnace_data_dt.Rows[9]["Sheet_Tinkness"]),
              Convert.ToInt16(furnace_data_dt.Rows[9]["Furnace_Gray_Height"]),
              Convert.ToInt16(furnace_data_dt.Rows[9]["Furnace_Depth_2"])
             );

            MC_10.CurrentLevel = (calculatedLevel_10 > 700) ? 700 : calculatedLevel_10;

            int calculatedLevel_11 = CalculateSensorActualValue(
             MC_11.Sensor_value,
             Convert.ToInt16(furnace_data_dt.Rows[10]["Sensor_Value_at_Top_Level"]),
             Convert.ToInt16(furnace_data_dt.Rows[10]["Sheet_Tinkness"]),
             Convert.ToInt16(furnace_data_dt.Rows[10]["Furnace_Gray_Height"]),
             Convert.ToInt16(furnace_data_dt.Rows[10]["Furnace_Depth_2"])
            );

            MC_11.CurrentLevel = (calculatedLevel_11 > 700) ? 700 : calculatedLevel_11;


            int calculatedLevel_12 = CalculateSensorActualValue(
            MC_12.Sensor_value,
            Convert.ToInt16(furnace_data_dt.Rows[11]["Sensor_Value_at_Top_Level"]),
            Convert.ToInt16(furnace_data_dt.Rows[11]["Sheet_Tinkness"]),
            Convert.ToInt16(furnace_data_dt.Rows[11]["Furnace_Gray_Height"]),
            Convert.ToInt16(furnace_data_dt.Rows[11]["Furnace_Depth_2"])
           );

            MC_12.CurrentLevel = (calculatedLevel_12 > 700) ? 700 : calculatedLevel_12;

            int calculatedLevel_13 = CalculateSensorActualValue(
            MC_13.Sensor_value,
            Convert.ToInt16(furnace_data_dt.Rows[12]["Sensor_Value_at_Top_Level"]),
            Convert.ToInt16(furnace_data_dt.Rows[12]["Sheet_Tinkness"]),
            Convert.ToInt16(furnace_data_dt.Rows[12]["Furnace_Gray_Height"]),
            Convert.ToInt16(furnace_data_dt.Rows[12]["Furnace_Depth_2"])
           );

            MC_13.CurrentLevel = (calculatedLevel_13 > 700) ? 700 : calculatedLevel_13;

            int calculatedLevel_14 = CalculateSensorActualValue(
           MC_14.Sensor_value,
           Convert.ToInt16(furnace_data_dt.Rows[13]["Sensor_Value_at_Top_Level"]),
           Convert.ToInt16(furnace_data_dt.Rows[13]["Sheet_Tinkness"]),
           Convert.ToInt16(furnace_data_dt.Rows[13]["Furnace_Gray_Height"]),
           Convert.ToInt16(furnace_data_dt.Rows[13]["Furnace_Depth_2"])
            );
            MC_14.CurrentLevel = (calculatedLevel_14 > 700) ? 700 : calculatedLevel_14;


            int calculatedLevel_15 = CalculateSensorActualValue(
            MC_15.Sensor_value,
            Convert.ToInt16(furnace_data_dt.Rows[14]["Sensor_Value_at_Top_Level"]),
            Convert.ToInt16(furnace_data_dt.Rows[14]["Sheet_Tinkness"]),
            Convert.ToInt16(furnace_data_dt.Rows[14]["Furnace_Gray_Height"]),
            Convert.ToInt16(furnace_data_dt.Rows[14]["Furnace_Depth_2"])
          );
            MC_15.CurrentLevel = (calculatedLevel_15 > 700) ? 700 : calculatedLevel_15;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to close the form?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                var result_1 = MessageBox.Show("Are you again sure you want to close the form?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result_1 == DialogResult.Yes)
                {
                    InsertEvent("Application", "Application Shutdown");
                    backgroundWorker_PLC.CancelAsync();
                    this.Close();
                }

            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Configuration configuration = new Configuration();
            configuration.ShowDialog();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Furnace_Data furnace_Data = new Furnace_Data();
            furnace_Data.ShowDialog();
        }

        List<string> machineNos = new List<string>();


        private void LoadMachineNumbers()
        {
            // Define your connection string (update with your server and database details)


            // Define the query to get Machine_No
            string query = "SELECT Machine_No FROM Furnace_Data";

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
                    //comboBox1.Items.Clear();

                    // Iterate through the results and add them to the ComboBox
                    while (reader.Read())
                    {
                        machineNos.Add(reader["Machine_No"]?.ToString() ?? string.Empty);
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


            label8.Text = machineNos[0]; // Machine No -1 
            label105.Text = label8.Text;
            label9.Text = machineNos[1]; // Machine No -2
            label104.Text = label9.Text;
            label12.Text = machineNos[2]; // Machine No -3
            label107.Text = label12.Text;
            label21.Text = machineNos[3]; // Machine No -1 
            label110.Text = label21.Text;
            label16.Text = machineNos[4]; // Machine No -2
            label109.Text = label16.Text;
            label15.Text = machineNos[5]; // Machine No -3
            label108.Text = label15.Text;
            label39.Text = machineNos[6]; // Machine No -1 
            label116.Text = label39.Text;
            label34.Text = machineNos[7]; // Machine No -2
            label114.Text = label34.Text;
            label33.Text = machineNos[8]; // Machine No -3
            label112.Text = label33.Text;
            label30.Text = machineNos[9]; // Machine No -3
            label115.Text = label30.Text;
            label25.Text = machineNos[10]; // Machine No -3
            label113.Text = label25.Text;
            label24.Text = machineNos[11]; // Machine No -3
            label111.Text = label24.Text;
            label48.Text = machineNos[12]; // Machine No -3
            label119.Text = label48.Text;
            label43.Text = machineNos[13]; // Machine No -3
            label118.Text = label43.Text;
            label42.Text = machineNos[14]; // Machine No -3
            label117.Text = label42.Text;


            //  int current_level_1 = Consumption_Rate.GetLatestCurrentLevel(label8.Text);
            //  label7.Text = current_level_1.ToString() + " MM";













        }

        // Get Machine Ststus Function ==============================================================================


        private void Machine_status_display()
        {
            Machine[] metalChannels = new Machine[]
              {
                MC_1, MC_2, MC_3, MC_4, MC_5, MC_6, MC_7, MC_8, MC_9, MC_10,
                MC_11, MC_12, MC_13, MC_14, MC_15
              };

            Panel[][] panelSets = new Panel[][]
            {
                new Panel[] { panel3, panel4, panel5 },
                new Panel[] { panel8, panel7, panel6 },
                new Panel[] { panel12, panel11, panel10 },
                new Panel[] { panel21, panel20, panel17 },
                new Panel[] { panel19, panel18, panel16 },
                new Panel[] { panel15, panel14, panel13 },
                new Panel[] { panel39, panel37, panel31 },
                new Panel[] { panel35, panel33, panel29 },
                new Panel[] { panel27, panel25, panel23 },
                new Panel[] { panel38, panel36, panel30 },
                new Panel[] { panel34, panel32, panel28 },
                new Panel[] { panel26, panel24, panel22 },
                new Panel[] { panel48, panel47, panel44 },
                new Panel[] { panel46, panel45, panel43 },
                new Panel[] { panel42, panel41, panel40 }


            };

            for (int i = 0; i < 15; i++)
            {
                var mc = metalChannels[i];
                var panels = panelSets[i];

                panels[0].BackColor = (mc.Lamp_status == 1) ? Color.LimeGreen : Color.White;
                panels[1].BackColor = (mc.Lamp_status == 2) ? Color.DarkOrange : Color.White;
                panels[2].BackColor = (mc.Lamp_status == 3) ? Color.Red : Color.White;
            }





        }





        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Calibration calibration = new Calibration();
            calibration.ShowDialog();
        }



        private void LoadEventLog()
        {
            // Create a SQL connection
            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                // SQL query to select all fields from Event_Log and order by ID descending
                string query = "Select Time_Stamp as[Time Stamp] , Machine_No , Event as [ Message or Event] from Event_Log Order by  ID Desc";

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
                            adapter.Fill(dataTable); // Fill the DataTable with the results

                            // Bind the DataTable to the DataGridView
                            this.BeginInvoke((MethodInvoker)delegate
                            {
                                dataGridView1.DataSource = dataTable;
                            });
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


        // event log 

        public bool InsertEvent(string machineNo, string eventDescription)
        {
            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                string query = @"INSERT INTO Event_Log (Machine_No, Event) 
                         VALUES (@MachineNo, @Event)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MachineNo", machineNo);
                    // command.Parameters.AddWithValue("@TimeStamp", DateTime.Now);
                    command.Parameters.AddWithValue("@Event", eventDescription);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error inserting event: " + ex.Message);
                        return false;
                    }
                }
            }
        }




        private void button1_Click(object sender, EventArgs e)
        {
            //  textBox5.Text = Consumption_Rate.total_level_change("HPDC-1").ToString();


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {
            Tower_Lamp tower_Lamp = new Tower_Lamp();
            tower_Lamp.ShowDialog();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Plan plan = new Plan();
            plan.ShowDialog();
        }


        // get Furnace data =====================================================================================================
        public DataTable GetFurnaceData()
        {
            DataTable furnaceData = new DataTable();

            string query = @"
            SELECT TOP (1000) 
                [Machine_No], [Machine_Name], [Matrial_Density], [Furnace_Depth],
                [Furnace_Agv_ID], [Furnace_Full_Capacity], [Weight_Factor_per_mm],
                [Green_Zone], [Yellow_Zone], [Red_Zone], [No_Metal_Zone],
                [Sensor_Value_at_Top_Level], [Furnace_Depth_2], [Sheet_Tinkness],
                [Furnace_Gray_Height], [Top_Up_Limit], [Buzzer_ON_Timer],
                [Yellow_Lamp_UL], [Yellow_Lamp_LL], [Green_Lamp_UL],
                [Green_Lamp_LL], [Red_Lamp_UL], [Red_Lamp_LL]
            FROM [CMR_IOT_2].[dbo].[Furnace_Data]";

            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(furnaceData);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

            return furnaceData;
        }

        // Sensor Acual Value -------------------------------------------------------------------------------------------------------------------

        public int CalculateSensorActualValue(int sensorRawValue, int sensorTopValue, int sheetThickness, int furnaceGrayZone, int furnaceDepth)
        {
            int calculatedValue = (sensorTopValue + sheetThickness + furnaceGrayZone + furnaceDepth) - sensorRawValue;
            return Math.Max(calculatedValue, 0);
        }



        // sesnor Data Insert ----------------------------------------------------------------------------------------------------------------------

        public void InsertFurnaceData(string tableName, string furnaceNo, int currentLevel,string Machine_status)
        {
            string query = $"INSERT INTO [{tableName}] (Furnace_No, Current_Level,M_Status) VALUES (@FurnaceNo, @CurrentLevel,@M_status)";



            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FurnaceNo", furnaceNo);
                        command.Parameters.AddWithValue("@CurrentLevel", currentLevel);
                        command.Parameters.AddWithValue("@M_status", Machine_status);

                        int rowsAffected = command.ExecuteNonQuery();

                    }


                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"SQL Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

            }

        }

        private void guna2Button9_Click(object sender, EventArgs e)
        {
            try
            {
                // Disable the button to prevent multiple clicks
                guna2Button9.Enabled = false;

                // Show a loading indicator (if you have one)
                // showLoadingIndicator();

                LoadMachineNumbers();
                // Hide the loading indicator (if you have one)
                // hideLoadingIndicator();

                // Show a success message
                MessageBox.Show("Sensors Data loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Show an error message if something goes wrong
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Re-enable the button
                guna2Button9.Enabled = true;
            }

        }



        private void guna2Button12_Click(object sender, EventArgs e)
        {
            Loging loging = new Loging();
            loging.ShowDialog();
        }

        private void guna2Button11_Click(object sender, EventArgs e)
        {
            guna2Button1.Enabled = false;
            guna2Button16.Enabled = false;
            guna2Button13.Enabled = false;
            guna2Button14.Enabled = false;
            guna2Button15.Enabled = false;
            guna2Button10.Enabled = false;
            guna2Button12.Enabled = true;
            guna2Button11.Enabled = false;

            login_data.user_id = "";
            login_data.Password = "";
        }

        private void guna2Button13_Click(object sender, EventArgs e)
        {
            Furnace_Data furnace_Data = new Furnace_Data();
            furnace_Data.ShowDialog();
        }

        private void guna2Button15_Click(object sender, EventArgs e)
        {
            Calibration calibration = new Calibration();
            calibration.ShowDialog();
        }

        private void guna2Button10_Click(object sender, EventArgs e)
        {
            Tower_Lamp tl = new Tower_Lamp();
            tl.ShowDialog();
        }

        private void log_clean_TMR_Tick(object sender, EventArgs e)
        {
            int totalDeletedRows = DeleteOldRecordsFromMultipleTables();
            if (totalDeletedRows >= 0)
            {
                InsertEvent("Data_Handling", "Clean Garbage Data Sucessfully");
                LoadEventLog();
            }
            else
            {
                InsertEvent("Data_Handling", "Garbage Data Cleaning Issue");
                LoadEventLog();
            }
        }

        private void guna2Button16_Click(object sender, EventArgs e)
        {
            Plan_Update plan_Update = new Plan_Update();
            plan_Update.ShowDialog();
        }

        // get Current hrs plan of AIN 

        public string GetCurrentHourPlans()
        {
            StringBuilder plans = new StringBuilder(); // StringBuilder to concatenate the Plan values
            int currentHour = DateTime.Now.Hour; // Get the current hour

            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // SQL query to get Plan values for the current hour
                    string query = "SELECT [Plan] FROM [CMR_IOT_2].[dbo].[Plan_Data] WHERE Start_hrs = @CurrentHour";

                    // Create the SqlCommand
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CurrentHour", currentHour); // Use parameterized query for security

                        // Execute the command and process the results
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (!reader.IsDBNull(0)) // Check if the current column is not null
                                {
                                    plans.Append(reader.GetString(0)).Append(", "); // Append the Plan value
                                }
                            }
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

            // Remove trailing comma and whitespace if there are any plans found
            if (plans.Length > 0)
            {
                plans.Length -= 2; // Remove the last comma and space
            }

            return plans.ToString(); // Return the concatenated Plan values
        }




    }


}

