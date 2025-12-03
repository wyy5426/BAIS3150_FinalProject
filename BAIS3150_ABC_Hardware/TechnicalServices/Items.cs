using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using BAIS3150_ABC_Hardware.Domain;

namespace BAIS3150_ABC_Hardware.TechnicalServices
{
    public class Items
    {
        private string? _connectionString;
        public Items()
        {
            // constructor logic
            ConfigurationBuilder DatabaseUsersBuilder = new();
            DatabaseUsersBuilder.SetBasePath(Directory.GetCurrentDirectory());
            DatabaseUsersBuilder.AddJsonFile("appsettings.json");
            IConfiguration DatabaseUserConfiguration = DatabaseUsersBuilder.Build();
            _connectionString = DatabaseUserConfiguration.GetConnectionString("BAIS3150");
        }

        public bool AddItem(Item newItem)
        {
            var success = false;

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.StoredProcedure,
                CommandText = "AddItem"
            };

            // Add parameters
            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@ItemCode",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = newItem.ItemCode
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@Description",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = newItem.Description
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@UnitPrice",
                SqlDbType = SqlDbType.Money,
                Direction = ParameterDirection.Input,
                SqlValue = newItem.UnitPrice
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@QuantityOnHand",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Input,
                SqlValue = newItem.QuantityOnHand
            });

            // Execute command
            command.ExecuteNonQuery();
            success = true;

            return success;
        }

        public bool UpdateItem(Item updatedItem)
        {
            var success = false;

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.StoredProcedure,
                CommandText = "UpdateItem"
            };

            // Add parameters
            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@ItemCode",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = updatedItem.ItemCode
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@Description",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = updatedItem.Description
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@UnitPrice",
                SqlDbType = SqlDbType.Money,
                Direction = ParameterDirection.Input,
                SqlValue = updatedItem.UnitPrice
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@QuantityOnHand",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Input,
                SqlValue = updatedItem.QuantityOnHand
            });

            // Execute command
            command.ExecuteNonQuery();
            success = true;

            return success;
        }

        public bool DeleteItem(string itemCode)
        {
            var success = false;

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.StoredProcedure,
                CommandText = "DeleteItem"
            };

            // Add parameter
            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@ItemCode",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = itemCode
            });

            // Execute command
            command.ExecuteNonQuery();
            success = true;

            return success;
        }

        public Item GetItem(string itemCode)
        {
            var item = new Item();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.StoredProcedure,
                CommandText = "GetItem"
            };

            // Add parameter
            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@ItemCode",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = itemCode
            });

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                item.ItemCode = (string)reader["ItemCode"];
                item.Description = (string)reader["Description"];
                item.UnitPrice = Convert.ToDecimal(reader["UnitPrice"]);
                item.Deleted = Convert.ToBoolean(reader["Deleted"]);
                item.QuantityOnHand = (int)(reader["QuantityOnHand"]);
            }

            return item;
        }

        public List<Item> GetItems()
        {
            var items = new List<Item>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand("GetItems", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new Item
                            {
                                ItemCode = reader["ItemCode"].ToString(),
                                Description = reader["Description"].ToString(),
                                UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                                QuantityOnHand = Convert.ToInt32(reader["QuantityOnHand"])
                            };

                            items.Add(item);
                        }
                    }
                }
            }

            return items;
        }
    }
}
