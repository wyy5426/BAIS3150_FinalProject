using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BAIS3150_ABC_Hardware.Domain;
using BAIS3150_ABC_Hardware.TechnicalServices;

namespace BAIS3150_ABC_Hardware.Pages
{
    public class UpdateCustomerModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Customer ID is required!")]
        public string CustomerID { get; set; } = string.Empty;

        [BindProperty]
        public string CustomerIDDisplay { get; set; } = string.Empty;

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

        [BindProperty]
        public string Submit { get; set; } = string.Empty;

        [BindProperty]
        public string? ConfirmationMessage { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            ABCPOS aBCPOS = new ABCPOS();

            switch (Submit)
            {
                case "Find":
                    if (string.IsNullOrEmpty(CustomerID))
                    {
                        ConfirmationMessage = "Customer ID is required to find a customer!";
                        return;
                    }

                    var customer = aBCPOS.SearchCustomer(CustomerID);

                    if (customer != null && !string.IsNullOrEmpty(customer.CustomerID))
                    {
                        CustomerIDDisplay = customer.CustomerID;
                        CustomerName = customer.CustomerName;
                        Address = customer.Address;
                        City = customer.City;
                        Province = customer.Province;
                        PostalCode = customer.PostalCode;
                        ConfirmationMessage = "Customer found successfully.";
                    }
                    else
                    {
                        ConfirmationMessage = "Customer not found. Please try again.";
                        CustomerIDDisplay = string.Empty;
                        CustomerName = string.Empty;
                        Address = string.Empty;
                        City = string.Empty;
                        Province = string.Empty;
                        PostalCode = string.Empty;
                    }
                    break;

                case "Modify":
                    if (string.IsNullOrEmpty(CustomerIDDisplay))
                    {
                        ConfirmationMessage = "Please first find a customer you want to update!";
                        return;
                    }

                    if (!ModelState.IsValid)
                    {
                        ConfirmationMessage = "Please fill in all required fields correctly.";
                        return;
                    }

                    var updatedCustomer = new Customer
                    {
                        CustomerID = CustomerIDDisplay,
                        CustomerName = CustomerName,
                        Address = Address,
                        City = City,
                        Province = Province,
                        PostalCode = PostalCode
                    };

                    bool confirmation = aBCPOS.ModifyCustomer(updatedCustomer);

                    ConfirmationMessage = confirmation
                        ? "Customer updated successfully!"
                        : "Failed to update the customer. Please try again.";
                    break;
            }
        }
    }
}
