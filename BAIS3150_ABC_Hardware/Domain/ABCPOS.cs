using BAIS3150_ABC_Hardware.TechnicalServices;

namespace BAIS3150_ABC_Hardware.Domain
{
    public class ABCPOS
    {
        public List<Sale> GetSaleByCustomerID(string customerID)
        {
            Sales salesManager = new Sales();

            List<Sale> saleList = salesManager.GetSaleByCustomerId(customerID);

            return saleList;
        }
        public int ProcessSale(Sale abcSale)
        {
            Sales salesManager = new Sales();

            int SaleNumber = salesManager.AddSale(abcSale);

            return SaleNumber;
        }
        public bool RegisterNewItem(Item newItem)
        {
            Items itemManager = new Items();

            bool SaleNumber = itemManager.AddItem(newItem);

            return SaleNumber;
        }

        public bool ModifyItem(Item updatedItem)
        {
            Items itemManager = new Items();

            bool result = itemManager.UpdateItem(updatedItem);

            return result;
        }

        public bool RemoveItem(string itemCode)
        {
            Items itemManager = new Items();

            bool result = itemManager.DeleteItem(itemCode);

            return result;
        }
        public Item SearchItem(string itemCode)
        {
            Items itemManager = new Items();

            Item resultItem = itemManager.GetItem(itemCode);

            return resultItem;
        }

        public List<Item> AllItems()
        {
            Items itemManager = new Items();

            List<Item> itemList = itemManager.GetItems();

            return itemList;
        }

        public List<Customer> AllCustomers()
        {
            Customers customerManager = new Customers();

            List<Customer> customerList = customerManager.GetCustomers();

            return customerList;
        }
        public bool ModifyCustomer(Customer updatedCustomer)
        {
            Customers customerManager = new Customers();

            bool result = customerManager.UpdateCustomer(updatedCustomer);

            return result;
        }

        public bool RemoveCustomer(string customerID)
        {
            Customers customerManager = new Customers();

            bool result = customerManager.DeleteCustomer(customerID);

            return result;
        }
        public Customer SearchCustomer(string customerID)
        {
            Customers customerManager = new Customers();

            Customer customer = customerManager.GetCustomer(customerID);

            return customer;
        }

        public bool CreateNewCustomer(Customer newCustomer)
        {
            Customers customerManager = new Customers();

            bool result = customerManager.AddCustomer(newCustomer);

            return result;
        }
    }
}
