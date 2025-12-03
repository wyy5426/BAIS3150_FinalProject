using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BAIS3150_ABC_Hardware.Domain;
using BAIS3150_ABC_Hardware.TechnicalServices;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;

namespace BAIS3150_ABC_Hardware.Pages
{
    public class ProcessSaleModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Sale number is required!")]
        public int SaleNumber { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Sales person name is required!")]
        public string SalesPerson { get; set; } = string.Empty;

        [BindProperty]
        public string CustomerID { get; set; } = string.Empty;

        [BindProperty]
        public string? ConfirmationMessage { get; set; }

        [BindProperty]
        public string CartData { get; set; } = string.Empty;

        public List<Customer> Customers { get; set; } = new();
        public List<Item> Items { get; set; } = new();

        // Define a class to deserialize the cart items
        public class CartItem
        {
            public string ItemCode { get; set; } = string.Empty;
            public string ItemName { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal ItemTotal { get; set; }
        }

        public void OnGet()
        {
            ABCPOS aBCPOS = new ABCPOS();
            Customers = aBCPOS.AllCustomers();
            Items = aBCPOS.AllItems();
        }

        public void OnPost()
        {
            ABCPOS aBCPOS = new ABCPOS();
            if (Request.Form["Submit"] == "ProcessSale")
            {
                // Deserialize the cart data
                List<CartItem> cart;
                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    cart = JsonSerializer.Deserialize<List<CartItem>>(CartData, options) ?? new List<CartItem>();
                }
                catch (Exception ex)
                {
                    ConfirmationMessage = "Error processing cart data: " + ex.Message;
                    return;
                }

                // Check if the cart is empty
                if (cart == null || cart.Count == 0)
                {
                    ConfirmationMessage = "The cart is empty. Please add at least one item to process the sale.";
                    return;
                }

                // Create a new Sale object
                var newSale = new Sale
                {
                    SaleNumber = SaleNumber,
                    SaleDate = DateTime.Now,
                    SalesPerson = SalesPerson,
                    CustomerID = CustomerID,
                    SubTotal = 0,
                    GST = 0,
                    SaleTotal = 0,
                    SaleItems = new List<SaleItem>()
                };

                // Populate SaleItems and calculate totals
                foreach (var item in cart)
                {
                    newSale.SaleItems.Add(new SaleItem
                    {
                        SaleNumber = SaleNumber,
                        ItemCode = item.ItemCode,
                        Quantity = item.Quantity,
                        ItemTotal = item.ItemTotal
                    });
                    newSale.SubTotal += item.ItemTotal;
                }
                newSale.GST = newSale.SubTotal * 0.05M; // Assuming GST is 5%
                newSale.SaleTotal = newSale.SubTotal + newSale.GST;

                // Process Sale
                try
                {
                    var saleNumber = aBCPOS.ProcessSale(newSale);
                    ConfirmationMessage = $"Sale {saleNumber} and all items processed successfully!";
                }
                catch (Exception ex)
                {
                    ConfirmationMessage = ex.Message;
                }
            }
            SaleNumber = 0;
            SalesPerson = "";

            Customers = aBCPOS.AllCustomers();
            Items = aBCPOS.AllItems();
        }
    }
}
