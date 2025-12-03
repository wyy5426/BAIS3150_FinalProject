using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using BAIS3150_ABC_Hardware.Domain;

namespace BAIS3150_ABC_Hardware.TechnicalServices
{
    public class Customers
    {
        private readonly string? _connectionString;

        public Customers()
        {
            // Constructor logic
            var databaseConfigBuilder = new ConfigurationBuilder();
            databaseConfigBuilder.SetBasePath(Directory.GetCurrentDirectory());
            databaseConfigBuilder.AddJsonFile("appsettings.json");
            var databaseConfig = databaseConfigBuilder.Build();
            _connectionString = databaseConfig.GetConnectionString("BAIS3150");
        }

        public bool AddCustomer(Customer newCustomer)
        {
            var success = false;

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.StoredProcedure,
                CommandText = "AddCustomer"
            };

            // Add parameters
            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@CustomerID",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newCustomer.CustomerID
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@CustomerName",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newCustomer.CustomerName
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@Address",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newCustomer.Address
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@City",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newCustomer.City
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@Province",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newCustomer.Province
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@PostalCode",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newCustomer.PostalCode
            });

            // Execute command
            command.ExecuteNonQuery();
            success = true;

            return success;
        }

        public bool UpdateCustomer(Customer updatedCustomer)
        {
            var success = false;

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.StoredProcedure,
                CommandText = "UpdateCustomer"
            };

            // Add parameters
            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@CustomerID",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = updatedCustomer.CustomerID
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@CustomerName",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = updatedCustomer.CustomerName
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@Address",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = updatedCustomer.Address
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@City",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = updatedCustomer.City
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@Province",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = updatedCustomer.Province
            });

            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@PostalCode",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = updatedCustomer.PostalCode
            });

            // Execute command
            command.ExecuteNonQuery();
            success = true;

            return success;
        }

        public bool DeleteCustomer(string customerId)
        {
            var success = false;

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.StoredProcedure,
                CommandText = "DeleteCustomer"
            };

            // Add parameter
            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@CustomerID",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = customerId
            });

            // Execute command
            command.ExecuteNonQuery();
            success = true;

            return success;
        }

        public Customer GetCustomer(string customerId)
        {
            var customer = new Customer();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand
            {
                Connection = connection,
                CommandType = CommandType.StoredProcedure,
                CommandText = "GetCustomer"
            };

            // Add parameter
            command.Parameters.Add(new SqlParameter
            {
                ParameterName = "@CustomerID",
                SqlDbType = SqlDbType.Char,
                Direction = ParameterDirection.Input,
                SqlValue = customerId
            });

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                customer.CustomerID = reader["CustomerID"].ToString();
                customer.CustomerName = reader["CustomerName"].ToString();
                customer.Address = reader["Address"].ToString();
                customer.City = reader["City"].ToString();
                customer.Province = reader["Province"].ToString();
                customer.PostalCode = reader["PostalCode"].ToString();
            }

            return customer;
        }
        public List<Customer> GetCustomers()
        {
            var customers = new List<Customer>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (var command = new SqlCommand("GetCustomers", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var customer = new Customer
                            {
                                CustomerID = reader["CustomerID"].ToString(),
                                CustomerName = reader["CustomerName"].ToString(),
                                Address = reader["Address"].ToString(),
                                City = reader["City"].ToString(),
                                Province = reader["Province"].ToString(),
                                PostalCode = reader["PostalCode"].ToString()
                            };

                            customers.Add(customer);
                        }
                    }
                }
            }

            return customers;
        }
    }
}
