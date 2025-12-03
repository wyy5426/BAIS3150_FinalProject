using System;
using System.Collections.Generic;
using System.Data;
using BAIS3150_ABC_Hardware.Domain;
using Microsoft.Data.SqlClient;

namespace BAIS3150_ABC_Hardware.TechnicalServices
{
    public class Sales
    {
        private string? _connectionString;

        public Sales()
        {
            // constructor logic
            ConfigurationBuilder DatabaseUsersBuilder = new();
            DatabaseUsersBuilder.SetBasePath(Directory.GetCurrentDirectory());
            DatabaseUsersBuilder.AddJsonFile("appsettings.json");
            IConfiguration DatabaseUserConfiguration = DatabaseUsersBuilder.Build();
            _connectionString = DatabaseUserConfiguration.GetConnectionString("BAIS3150");
        }
        public List<Sale> GetSaleByCustomerId(string customerId)
        {
            var sales = new List<Sale>();
            if (string.IsNullOrEmpty(customerId))
            {
                throw new ArgumentException("CustomerID cannot be null or empty.", nameof(customerId));
            }

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand("GetSaleByCustomerID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@CustomerID", SqlDbType.Char, 10) { Value = customerId });

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var sale = new Sale
                            {
                                SaleNumber = reader.IsDBNull(reader.GetOrdinal("SaleNumber")) ? 0 : reader.GetInt32(reader.GetOrdinal("SaleNumber")),
                                SaleDate = reader.IsDBNull(reader.GetOrdinal("SaleDate")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("SaleDate")),
                                SalesPerson = reader.IsDBNull(reader.GetOrdinal("SalesPerson")) ? string.Empty : reader.GetString(reader.GetOrdinal("SalesPerson")),
                                SubTotal = reader.IsDBNull(reader.GetOrdinal("SubTotal")) ? 0 : reader.GetDecimal(reader.GetOrdinal("SubTotal")),
                                GST = reader.IsDBNull(reader.GetOrdinal("GST")) ? 0 : reader.GetDecimal(reader.GetOrdinal("GST")),
                                SaleTotal = reader.IsDBNull(reader.GetOrdinal("SaleTotal")) ? 0 : reader.GetDecimal(reader.GetOrdinal("SaleTotal"))
                            };
                            sales.Add(sale);
                        }
                    }
                }
            }
            return sales;
        }

        public int AddSale(Sale newSale)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // Check if Sale already exists
                    using (var checkSaleCommand = new SqlCommand("IfSaleExist", connection, transaction))
                    {
                        checkSaleCommand.CommandType = CommandType.StoredProcedure;
                        checkSaleCommand.Parameters.Add(new SqlParameter("@SaleNumber", SqlDbType.Int) { Value = newSale.SaleNumber });
                        var result = checkSaleCommand.ExecuteScalar();

                        // Ensure proper casting to int
                        int exists = result != null && int.TryParse(result.ToString(), out int value) ? value : 0;

                        if (exists > 0)
                        {
                            throw new Exception($"Sale with SaleNumber {newSale.SaleNumber} already exists.");
                        }
                    }

                    // Check if each SaleItem.Quantity <= QuantityOnHand
                    var itemManager = new Items();
                    foreach (var saleItem in newSale.SaleItems)
                    {
                        var itemDetails = itemManager.GetItem(saleItem.ItemCode);
                        if (itemDetails == null || saleItem.Quantity > itemDetails.QuantityOnHand)
                        {
                            throw new Exception($"Not enough inventory for Item {saleItem.ItemCode}.");
                        }
                    }

                    // Process Sale
                    using (var saleCommand = new SqlCommand("ProcessSale", connection, transaction))
                    {
                        saleCommand.CommandType = CommandType.StoredProcedure;
                        saleCommand.Parameters.Add(new SqlParameter("@SaleNumber", SqlDbType.Int) { Value = newSale.SaleNumber });
                        saleCommand.Parameters.Add(new SqlParameter("@SaleDate", SqlDbType.Date) { Value = DateTime.Now });
                        saleCommand.Parameters.Add(new SqlParameter("@SalesPerson", SqlDbType.Char, 25) { Value = newSale.SalesPerson });
                        saleCommand.Parameters.Add(new SqlParameter("@CustomerID", SqlDbType.Char, 10) { Value = newSale.CustomerID });
                        saleCommand.Parameters.Add(new SqlParameter("@SubTotal", SqlDbType.Money) { Value = newSale.SubTotal });
                        saleCommand.Parameters.Add(new SqlParameter("@GST", SqlDbType.Money) { Value = newSale.GST });
                        saleCommand.Parameters.Add(new SqlParameter("@SaleTotal", SqlDbType.Money) { Value = newSale.SaleTotal });

                        saleCommand.ExecuteNonQuery();
                    }

                    // Process SaleItems
                    foreach (var saleItem in newSale.SaleItems)
                    {
                        using (var saleItemCommand = new SqlCommand("ProcessSaleItem", connection, transaction))
                        {
                            saleItemCommand.CommandType = CommandType.StoredProcedure;
                            saleItemCommand.Parameters.Add(new SqlParameter("@SaleNumber", SqlDbType.Int) { Value = newSale.SaleNumber });
                            saleItemCommand.Parameters.Add(new SqlParameter("@ItemCode", SqlDbType.Char, 10) { Value = saleItem.ItemCode });
                            saleItemCommand.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Int) { Value = saleItem.Quantity });

                            saleItemCommand.ExecuteNonQuery();
                        }
                    }

                    // Commit transaction if all succeeds
                    transaction.Commit();
                    return newSale.SaleNumber;
                }
                catch (Exception ex)
                {
                    // Rollback transaction if any issue occurs
                    transaction.Rollback();
                    throw new Exception("Error processing sale: " + ex.Message);
                }
            }
        }


    }
}
