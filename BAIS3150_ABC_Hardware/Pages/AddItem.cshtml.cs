using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BAIS3150_ABC_Hardware.Domain;
using BAIS3150_ABC_Hardware.TechnicalServices;

namespace BAIS3150_ABC_Hardware.Pages
{
    public class AddItemModel : PageModel
    {
        // Property to hold the confirmation message
        [BindProperty]
        public string? ConfirmationMessage { get; set; }

        // Properties to bind form inputs
        [BindProperty]
        [Required(ErrorMessage = "Item Code is required!")]
        [RegularExpression("^[A-Za-z][0-9]{5}$", ErrorMessage = "Item Code must start with a letter followed by 5 digits.")]
        public string ItemCode { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Description is required!")]
        public string Description { get; set; } = string.Empty;

        [BindProperty]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit Price must be greater than 0!")]
        public decimal UnitPrice { get; set; }

        [BindProperty]
        [Range(0, int.MaxValue, ErrorMessage = "Quantity On Hand must be a non-negative number!")]
        public int QuantityOnHand { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (ModelState.IsValid)
            {
                ABCPOS aBCPOS = new ABCPOS();

                // Check if ItemCode already exists
                var existingItem = aBCPOS.SearchItem(ItemCode);
                if (existingItem != null && !string.IsNullOrEmpty(existingItem.ItemCode))
                {
                    ConfirmationMessage = "Item Code already exists. Please use a different Item Code.";
                }
                else
                {
                    Item item = new Item()
                    {
                        ItemCode = ItemCode,
                        QuantityOnHand = QuantityOnHand,
                        Description = Description,
                        UnitPrice = UnitPrice
                    };

                    // Add new item
                    bool confirmation = aBCPOS.RegisterNewItem(item);

                    if (confirmation)
                    {
                        ConfirmationMessage = "Item added successfully.";
                    }
                    else
                    {
                        ConfirmationMessage = "Failed to add the item. Please try again.";
                    }
                }
            }
        }
    }
}
