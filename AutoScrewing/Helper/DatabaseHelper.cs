using AutoScrewing.Model;
using AutoScrewing.Service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace AutoScrewing.Helper
{
    public static class DatabaseHelper
    {
        public static bool InsertProductionLog(DataModel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(modGlobal.connectStr))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        LogService.AddLog("Database connection opened for ProductionLog insert.");

                        string query = @"
                                        INSERT INTO ProductionLog
                                        (
                                            DateTime,
                                            CustomerName,
                                            Division,
                                            SerialNumber,
                                            AssemblyNumber,
                                            TesterName,
                                            Shifts,
                                            Result
                                        )
                                        VALUES
                                        (
                                            @DateTime,
                                            @CustomerName,
                                            @Division,
                                            @SerialNumber,
                                            @AssemblyNumber,
                                            @TesterName,
                                            @Shifts
                                            @Result
                                        )";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@DateTime", model.dateTime);
                            cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName ?? string.Empty);
                            cmd.Parameters.AddWithValue("@Division", model.Division ?? string.Empty);
                            cmd.Parameters.AddWithValue("@SerialNumber", model.SerialNumber ?? string.Empty);
                            cmd.Parameters.AddWithValue("@AssemblyNumber", model.AssemblyNumber ?? string.Empty);
                            cmd.Parameters.AddWithValue("@TesterName", model.TesterName ?? string.Empty);
                            cmd.Parameters.AddWithValue("@Shifts", model.Shift ?? string.Empty);
                            cmd.Parameters.AddWithValue("@Result", model.Result ?? string.Empty);

                            int rowsAffected = cmd.ExecuteNonQuery();

                            LogService.AddLog(
                                $"ProductionLog insert executed. Rows affected: {rowsAffected}, " +
                                $"Serial Number: {model.SerialNumber}, Result: {model.Result}");
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.AddException("ProductionLog insert failed", ex);
                return false;
            }
        }
    }
}
