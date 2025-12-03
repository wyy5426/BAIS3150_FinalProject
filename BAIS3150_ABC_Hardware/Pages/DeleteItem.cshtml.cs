using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BAIS3150_ABC_Hardware.Domain;
using BAIS3150_ABC_Hardware.TechnicalServices;

namespace BAIS3150_ABC_Hardware.Pages
{
    public class DeleteItemModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Item Code is required!")]
        [RegularExpression("^[A-Za-z][0-9]{5}$", ErrorMessage = "Item Code must start with a letter followed by 5 digits.")]
        public string ItemCode { get; set; } = string.Empty;
        [BindProperty]
        public string ItemCodeDisplay { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public int QuantityOnHand { get; set; }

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

            if (string.IsNullOrEmpty(ItemCode))
            {
                ConfirmationMessage = "Please provide an Item Code.";
            }
            else
            {
                switch (Submit)
                {
                    case "Find":
                        var item = aBCPOS.SearchItem(ItemCode);

                        if (item != null && !string.IsNullOrEmpty(item.ItemCode))
                        {
                            ItemCodeDisplay = item.ItemCode;
                            Description = item.Description;
                            UnitPrice = item.UnitPrice;
                            QuantityOnHand = item.QuantityOnHand;
                            ConfirmationMessage = "Item found successfully.";
                        }
                        else
                        {
                            ConfirmationMessage = "Item not found. Please try again.";
                        }
                        break;

                    case "Remove":
                        if (string.IsNullOrEmpty(ItemCodeDisplay))
                        {
                            ConfirmationMessage = "Please first find a item you want to delete!";
                            return;
                        }
                        bool confirmation = aBCPOS.RemoveItem(ItemCodeDisplay);

                        ConfirmationMessage = confirmation
                            ? "Item removed successfully."
                            : "Failed to remove the item. Please try again.";
                        break;

                }
            }
        }
    }
}
