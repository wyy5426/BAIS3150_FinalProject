using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BAIS3150_ABC_Hardware.Domain;
using BAIS3150_ABC_Hardware.TechnicalServices;

namespace BAIS3150_ABC_Hardware.Pages
{
    public class UpdateItemModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Item Code is required!")]
        [RegularExpression("^[A-Za-z][0-9]{5}$", ErrorMessage = "Item Code must start with a letter followed by 5 digits.")]
        public string ItemCode { get; set; } = string.Empty;

        [BindProperty]
        public string ItemCodeDisplay { get; set; } = string.Empty;

        [BindProperty]
        public string Description { get; set; } = string.Empty;

        [BindProperty]
        public decimal UnitPrice { get; set; }

        [BindProperty]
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

            switch (Submit)
            {
                case "Find":
                    if (string.IsNullOrEmpty(ItemCode))
                    {
                        ConfirmationMessage = "Item Code is required to find an item!";
                        return;
                    }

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
                        ItemCodeDisplay = string.Empty;
                        Description = string.Empty;
                        UnitPrice = 0;
                        QuantityOnHand = 0;
                    }
                    break;

                case "Modify":
                    if (string.IsNullOrEmpty(ItemCodeDisplay))
                    {
                        ConfirmationMessage = "Please first find an item you want to update!";
                        return;
                    }

                    if (string.IsNullOrEmpty(Description))
                    {
                        ConfirmationMessage = "Description is required!";
                        return;
                    }

                    if (UnitPrice <= 0)
                    {
                        ConfirmationMessage = "Unit Price must be greater than 0!";
                        return;
                    }

                    if (QuantityOnHand < 0)
                    {
                        ConfirmationMessage = "Quantity On Hand must be a non-negative number!";
                        return;
                    }

                    var updatedItem = new Item
                    {
                        ItemCode = ItemCodeDisplay,
                        Description = Description,
                        UnitPrice = UnitPrice,
                        QuantityOnHand = QuantityOnHand
                    };

                    bool confirmation = aBCPOS.ModifyItem(updatedItem);

                    if (confirmation)
                    {
                        ConfirmationMessage = "Item updated successfully!";
                    }
                    else
                    {
                        ConfirmationMessage = "Item updated failed!";
                    }
                    break;
            }
        }
    }
}
