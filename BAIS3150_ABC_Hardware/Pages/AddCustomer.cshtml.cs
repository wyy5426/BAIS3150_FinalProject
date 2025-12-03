using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BAIS3150_ABC_Hardware.Domain;
using BAIS3150_ABC_Hardware.TechnicalServices;

namespace BAIS3150_ABC_Hardware.Pages
{
    public class AddCustomerModel : PageModel
    {
        // Property to hold the confirmation message
        [BindProperty]
        public string? ConfirmationMessage { get; set; }

        // Properties to bind form inputs
        [BindProperty]
        [Required(ErrorMessage = "Customer ID is required!")]
        public string CustomerID { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Customer Name is required!")]
        public string CustomerName { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Address is required!")]
        public string Address { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "City is required!")]
        public string City { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Province is required!")]
        public string Province { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Postal Code is required!")]
        [RegularExpression("^[A-Za-z][0-9][A-Za-z] [0-9][A-Za-z][0-9]$", ErrorMessage = "Postal Code must follow the pattern A1A 1A1!")]
        public string PostalCode { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (ModelState.IsValid)
            {
                ABCPOS aBCPOS = new ABCPOS();

                // Check if CustomerID already exists
                var existingCustomer = aBCPOS.SearchCustomer(CustomerID);
                if (existingCustomer != null && !string.IsNullOrEmpty(existingCustomer.CustomerID))
                {
                    ConfirmationMessage = "Customer ID already exists. Please use a different Customer ID.";
                }
                else
                {
                    Customer newCustomer = new Customer()
                    {
                        CustomerID = CustomerID,
                        City = City,
                        Address = Address,
                        CustomerName = CustomerName,
                        Province = Province,
                        PostalCode = PostalCode
                    };
                    // Add new customer
                    bool confirmation = aBCPOS.CreateNewCustomer(newCustomer);

                    if (confirmation)
                    {
                        ConfirmationMessage = "Customer added successfully.";
                    }
                    else
                    {
                        ConfirmationMessage = "Failed to add the customer. Please try again.";
                    }
                }
            }
        }
    }
}
