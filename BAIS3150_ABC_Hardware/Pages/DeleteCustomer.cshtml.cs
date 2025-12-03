using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BAIS3150_ABC_Hardware.Domain;
using BAIS3150_ABC_Hardware.TechnicalServices;

namespace BAIS3150_ABC_Hardware.Pages
{
    public class DeleteCustomerModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Customer ID is required!")]
        public string CustomerID { get; set; } = string.Empty;
        [BindProperty]
        public string CustomerIDDisplay { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;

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

            if (string.IsNullOrEmpty(CustomerID))
            {
                ConfirmationMessage = "Please provide a Customer ID.";
            }
            else
            {
                switch (Submit)
                {
                    case "Find":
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
                        }
                        break;

                    case "Remove":
                        if (string.IsNullOrEmpty(CustomerIDDisplay))
                        {
                            ConfirmationMessage = "Please first find a customer you want to delete!";
                            return;
                        }
                        var sales = aBCPOS.GetSaleByCustomerID(CustomerIDDisplay);
                        bool confirmation = false;
                        if (sales != null && sales.Count > 0)
                        {
                            ConfirmationMessage = $"The customer has sale(s), can't delete customer";
                        }
                        else
                        {
                            confirmation = aBCPOS.RemoveCustomer(CustomerIDDisplay);
                            ConfirmationMessage = "Customer removed successfully.";

                        }
                        break;

                }
            }
        }
    }
}
