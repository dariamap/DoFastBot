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
        public DataTable getData(string query, params NpgsqlParameter[] pgParameters)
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
        public DataTable getData(string query, List<NpgsqlParameter> pgParameters)
        {
           return getData(query,pgParameters.ToArray());
        }
        public object getValue(string query, params NpgsqlParameter[] pgParameters )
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
        public object getValue(string query, List<NpgsqlParameter> pgParameters)
        {
            return getValue(query,pgParameters.ToArray());
        }
        public bool execNonQuery(string query, params NpgsqlParameter[] pgParameters)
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
        public bool execNonQuery(string query, List<NpgsqlParameter> pgParameters)
        {
            return execNonQuery(query, pgParameters.ToArray());
            
        }

        public long execNonQueryInsert(string query, params NpgsqlParameter[] pgParameters)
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
        public long execNonQueryInsert(string query, List<NpgsqlParameter> pgParameters)
        {
            return execNonQueryInsert(query, pgParameters.ToArray());

        }

    }
}
