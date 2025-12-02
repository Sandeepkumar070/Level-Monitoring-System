using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Level_Moniroing
{

   

    internal class Consumption_Rate
    {
        private static readonly string DB_CON = "Data Source=LOCALHOST\\SQLEXPRESS;Initial Catalog=CMR_IOT_2;Integrated Security=True";

        public static int total_level_change(string tableName) // get level Chanage in last 1hrs 
        {
            int Total_Level_Change = 0;

                string query = $@"
                WITH RankedData AS (
                    SELECT 
                        ID,
                        Time_Stamp,
                        Current_Level,
                        ROW_NUMBER() OVER (ORDER BY Time_Stamp) AS RowNum
                    FROM [CMR_IOT_2].[dbo].[{tableName}]
                    WHERE Time_Stamp >= DATEADD(MINUTE, -30, GETDATE()) 

                )

                SELECT 
                    SUM(CASE WHEN Level_Change < 0 THEN Level_Change ELSE 0 END) AS Total_Negative_Change
                FROM (
                    SELECT 
                        r1.ID,
                        r1.Time_Stamp,
                        r1.Current_Level AS Current_Level,
                        r2.Current_Level AS Previous_Level,
                        r1.Current_Level - r2.Current_Level AS Level_Change
                    FROM RankedData r1
                    LEFT JOIN RankedData r2 
                        ON r1.RowNum = r2.RowNum + 1
                ) AS Changes";


            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        Total_Level_Change = Convert.ToInt32(result)*2;
                        Total_Level_Change = -Total_Level_Change;
                    }
                    else
                    {
                        Total_Level_Change = 0; // Handle the case when there's no data
                    }
                }
            }

            return Total_Level_Change;

        }
        public static int GetLatestCurrentLevel(string tableName)
        {
            // Validate tableName to avoid SQL injection
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be null or empty.", nameof(tableName));

            // Assuming tableName is validated or whitelisted elsewhere
            string query = $@"
            SELECT TOP 1 
                [Current_Level]
            FROM 
                [CMR_IOT_2].[dbo].[{tableName}]
            ORDER BY 
                [Time_Stamp] DESC";

            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result); // Use Int32 to handle standard range
                        }
                        else
                        {
                            return 0; // Indicating no data was found
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception if logging is implemented
                        // e.g., LogError(ex);

                        return 0; // Alternatively, rethrow the exception for higher-level handling
                    }
                }
            }
        }



        public static int CalculateRefillingTime(string table_no, int lowLevel)
        {
            const int MINUTES_PERIOD = 60;

            if (string.IsNullOrEmpty(table_no) || lowLevel < 0)
            {
                return 0;  // Return 0 for invalid table name or negative low level
            }

            int currentLevel = GetLatestCurrentLevel(table_no);

            if (currentLevel <= lowLevel)
            {
                return 0;  // If the current level is already at or below the low level, return 0
            }

            int totalChangeInLevel = total_level_change(table_no);

            if (totalChangeInLevel <= 0)
            {
                return 1000;  // To avoid division by zero or if change of level is non-positive
            }

            float levelChangePerMinute = (float)totalChangeInLevel / MINUTES_PERIOD;
            int levelDifference = currentLevel - lowLevel;

            return (int)Math.Ceiling(levelDifference / levelChangePerMinute);
        }





        public static int CalculateLevelInKg(string tableName, float weightFactor)
        {
            if (string.IsNullOrEmpty(tableName) || weightFactor <= 0)
            {
                return 0;  // Return 0 if the table name is invalid or weight factor is non-positive
            }

            int currentLevel = GetLatestCurrentLevel(tableName);

            if (currentLevel <= 0)
            {
                return 0;  // Return 0 if the current level is zero or negative
            }

            // Calculate the weight in kg by multiplying the level by the weight factor
            double calculatedWeight = weightFactor * currentLevel;

            // Ensure the result is non-negative and round it to the nearest integer
            return (int)Math.Max(0, Math.Round(calculatedWeight));
        }

        // Convert this function to get consumption in kg / Hrs 
        public static float ConsumptionRateInKgPerMin(string tableName, float weightFactor)
        {
            try
            {
                // Assuming total_level_change accepts a table name as a parameter and returns the total change in level
                int totalChangeInLevel = total_level_change(tableName);

                // Calculate the total change in level in kilograms
                float totalChangeInLevelKg = totalChangeInLevel * weightFactor;

                // Calculate the consumption rate in kg per minute, assuming a 30-minute period
                return totalChangeInLevelKg / 1f; // Ensure the division results in a float
            }
            catch (Exception ex)
            {
                // Optionally log the exception, e.g., LogError(ex);

                return 0f; // Return 0 or appropriate default value if an error occurs
            }
        }



        // get time duration of current level below the Low Level 


        //public static int GetLowLevelDuration(string tableName, int furnaceLowLevel)
        //{
        //    string query = @"
        //    DECLARE @EndTime DATETIME = GETDATE();
        //    DECLARE @StartTime DATETIME = DATEADD(HOUR, -8, @EndTime);

        //    WITH CTE AS (
        //        SELECT 
        //            [Time_Stamp],
        //            [Furnace_No],
        //            [Current_Level],
        //            LEAD([Time_Stamp]) OVER (ORDER BY [Time_Stamp]) AS NextTimeStamp
        //        FROM 
        //            [CMR_IOT_2].[dbo].[" + tableName + @"]
        //        WHERE 
        //            [Time_Stamp] BETWEEN @StartTime AND @EndTime
        //    )
        //    SELECT 
        //        ISNULL(SUM(DATEDIFF(MINUTE, [Time_Stamp], ISNULL(NextTimeStamp, @EndTime))), 0) AS DurationInMinutes
        //    FROM 
        //        CTE
        //    WHERE 
        //        [Current_Level] < @LowLevel;";

        //    using (SqlConnection connection = new SqlConnection(DB_CON))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            command.Parameters.AddWithValue("@LowLevel", furnaceLowLevel);

        //            try
        //            {
        //                connection.Open();
        //                object result = command.ExecuteScalar();
        //                return result == DBNull.Value ? 0 : Convert.ToInt32(result);
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"Error getting low level duration: {ex.Message}");
        //                return -1; // Return -1 to indicate an error
        //            }
        //        }
        //    }
        //}
        public static int GetLowLevelDuration(string tableName, int furnaceLowLevel)
        {
            string query = @"
            DECLARE @EndTime DATETIME = GETDATE();
            DECLARE @StartTime DATETIME = DATEADD(HOUR, -8, @EndTime);

            WITH CTE AS (
                SELECT 
                    [Time_Stamp],
                    [Furnace_No],
                    [Current_Level],
                    LEAD([Time_Stamp]) OVER (ORDER BY [Time_Stamp]) AS NextTimeStamp
                FROM 
                    [CMR_IOT_2].[dbo].[" + tableName + @"]
                WHERE 
                    [Time_Stamp] BETWEEN @StartTime AND @EndTime
                    AND [M_Status] = 'Stopped'  -- Added condition for M_Status
            )
            SELECT 
                ISNULL(SUM(DATEDIFF(MINUTE, [Time_Stamp], ISNULL(NextTimeStamp, @EndTime))), 0) AS DurationInMinutes
            FROM 
                CTE
            WHERE 
                [Current_Level] < @LowLevel;";

                    using (SqlConnection connection = new SqlConnection(DB_CON))
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@LowLevel", furnaceLowLevel);

                            try
                            {
                                connection.Open();
                                object result = command.ExecuteScalar();
                                return result == DBNull.Value ? 0 : Convert.ToInt32(result);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error getting low level duration: {ex.Message}");
                                return -1; // Return -1 to indicate an error
                            }
                        }
                    }
                }


        // Calculate Furnace OTIF 

        public static float FurnaceOtif(string tableName, int lowLevel)
        {
            const int TotalMinutesInEightHours = 8 * 60;

            if (string.IsNullOrEmpty(tableName) || lowLevel < 0)
            {
                return 0f; // Return 0 if table name is invalid or low level is negative
            }

            int timeDuration = GetLowLevelDuration(tableName, lowLevel);

            if (timeDuration < 0)
            {
                // If the GetLowLevelDuration function returns -1 indicating an error
                Console.WriteLine("Error calculating low level duration.");
                return 0f;
            }

            return 100f - ((timeDuration / (float)TotalMinutesInEightHours) * 100f);
        }

        //public static string GetOperationalStatus(string tableName) // Machine Start stop checking after 6 sample 
        //{
        //        string query = $@"
        //        SELECT TOP 6 [Current_Level]
        //        FROM [CMR_IOT_2].[dbo].[{tableName}]
        //        ORDER BY [Time_Stamp] DESC";

        //    using (SqlConnection connection = new SqlConnection(DB_CON))
        //    {
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            try
        //            {
        //                connection.Open();
        //                List<int> levels = new List<int>();

        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        if (reader["Current_Level"] != DBNull.Value)
        //                        {
        //                            levels.Add(Convert.ToInt32(reader["Current_Level"]));
        //                        }
        //                    }
        //                }

        //                if (levels.Count < 3)
        //                {
        //                    // If there are fewer than 3 entries, handle as needed (could assume running, etc.)
        //                    return "Insufficient data";
        //                }

        //                // Check if all the retrieved levels are the same
        //                if (levels.Distinct().Count() == 1)
        //                {
        //                    return "Stopped";
        //                }
        //                else
        //                {
        //                    return "Running";
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                // Optionally log the exception

        //                return "Error";
        //            }
        //        }
        //    }
        //}
        public static string GetOperationalStatus(string tableName)
        {
            string query = $@"
        SELECT TOP 6 [Current_Level]
        FROM [CMR_IOT_2].[dbo].[{tableName}]
        ORDER BY [Time_Stamp] DESC";

            using (SqlConnection connection = new SqlConnection(DB_CON))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        List<int> levels = new List<int>();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (reader["Current_Level"] != DBNull.Value)
                                {
                                    levels.Add(Convert.ToInt32(reader["Current_Level"]));
                                }
                            }
                        }

                        if (levels.Count < 3)
                        {
                            return "Insufficient data";
                        }

                        // Check for negative trends in the levels
                        bool isDecreasing = true;
                        for (int i = 0; i < levels.Count - 1; i++)
                        {
                            if (levels[i] < levels[i + 1])
                            {
                                isDecreasing = false;
                                break;
                            }
                        }

                        return isDecreasing ? "Stopped" : "Running";
                    }
                    catch (Exception ex)
                    {
                        // Optionally log the exception

                        return "Error";
                    }
                }
            }
        }


    }

}
