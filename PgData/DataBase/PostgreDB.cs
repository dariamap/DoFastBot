using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;

namespace PgData.DataBase
{
    public class PostgreDB
    {
        private readonly string _connectionString;
        public PostgreDB(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PGDataBase");
        }
        public DataTable GetData(string query, params NpgsqlParameter[] pgParameters)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {

                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {

                        if (pgParameters != null)
                        {
                            foreach (var prm in pgParameters)
                            {
                                command.Parameters.Add(prm);
                            }
                        }
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var dataTable = new DataTable();
                return dataTable;
            }
        }
        public DataTable GetData(string query, List<NpgsqlParameter> pgParameters)
        {
           return GetData(query,pgParameters.ToArray());
        }
        public object GetValue(string query, params NpgsqlParameter[] pgParameters )
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {

                connection.Open();
                using (var command = new NpgsqlCommand(query, connection))
                {

                    if (pgParameters != null)
                    {
                        foreach (var prm in pgParameters)
                        {
                            command.Parameters.Add(prm);
                        }
                    }
                    object scalarValue = command.ExecuteScalar();
                    return scalarValue;
                }
            }
        }
        public object GetValue(string query, List<NpgsqlParameter> pgParameters)
        {
            return GetValue(query,pgParameters.ToArray());
        }
        public bool ExecuteNonQuery(string query, params NpgsqlParameter[] pgParameters)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {

                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {

                        if (pgParameters != null)
                        {
                            foreach (var prm in pgParameters)
                            {
                                command.Parameters.Add(prm);
                            }
                        }
                        var exec = command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool ExecuteNonQuery(string query, List<NpgsqlParameter> pgParameters)
        {
            return ExecuteNonQuery(query, pgParameters.ToArray());
            
        }

        public long ExecuteNonQueryInsert(string query, params NpgsqlParameter[] pgParameters)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {

                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {

                        if (pgParameters != null)
                        {
                            foreach (var prm in pgParameters)
                            {
                                command.Parameters.Add(prm);
                            }
                        }
                        var result = command.ExecuteScalar();

                        if (result != null)
                        {
                            int insertedSerial = Convert.ToInt32(result);
                            return insertedSerial;
                        }
                        return -1;
                    }
                }
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        public long ExecuteNonQueryInsert(string query, List<NpgsqlParameter> pgParameters)
        {
            return ExecuteNonQueryInsert(query, pgParameters.ToArray());

        }

    }
}
