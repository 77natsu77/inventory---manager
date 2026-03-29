using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace iNVENTORY
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();
            String InventoryData = "Inventory.txt";
            inventory.LoadData(InventoryData);
            DisplayMenu(inventory,InventoryData);
        }

        static void DisplayMenu(Inventory inventory, string SaveFile)
        {
            
            bool Exit = false;

            while (!Exit)
            {
                Console.WriteLine("\n\n----INVENTORY----");
                Console.WriteLine("Capacity: {0}/100", inventory.Capacity);
                Console.WriteLine("1. Display inventory");
                Console.WriteLine("2. Add item");
                Console.WriteLine("3. Search for item");
                Console.WriteLine("4. Delete item");
                Console.WriteLine("5. Set sort criteria");
                Console.WriteLine("6. Exit program");

                if (!int.TryParse(Console.ReadLine(), out int response))
                {
                    Console.WriteLine("Invalid input. Please enter a number (1-6).");
                    continue;
                }

                switch (response)
                {
                    case 1:
                        inventory.ShowAll();
                        break;
                    case 2:
                        AddItemToInventory(inventory);
                        break;
                    case 3:
                        SearchForItemInInventory(inventory);
                        break;
                    case 4:
                        DeleteItemFromInventory(inventory);
                        break;
                    case 5:
                        SelectInventorySortCriteria(inventory);
                        break;
                    case 6:
                        Exit = true;
                        inventory.SaveInventoryData(SaveFile);
                        break;
                    default:
                        //Handling out-of-range numbers
                        Console.WriteLine("Option not recognized. Please choose between 1 and 5.");
                        break;
                }
            }
        }

        static void AddItemToInventory(Inventory inventory)
        {
            string ItemName;
            double ItemCost;
            int ItemQuantity;

            Console.WriteLine("Enter the item's name");
            ItemName = TitleCase(Console.ReadLine());
            Console.WriteLine("Item the item's cost");
            ItemCost = ValidateInputDouble();
            Console.WriteLine("Enter the quantity of the item");
            ItemQuantity = ValidateInputInt();
            inventory.AddItem(ItemName, ItemCost, ItemQuantity);
        }

        static void SearchForItemInInventory(Inventory inventory)
        {
            Console.WriteLine("Enter the item's name");
            inventory.SearchForItem(Console.ReadLine());
        }

        static void DeleteItemFromInventory(Inventory inventory)
        {
            string name;
            string quantity;
            Console.WriteLine("Enter the item's name");
            name = Console.ReadLine();
            Console.WriteLine("Enter the quantity you wish to delete(or all to delete all instances of the item)");
            quantity = Console.ReadLine();
            inventory.DeleteItem(name,quantity);
        }

        static void SelectInventorySortCriteria(Inventory inventory)
        {
            string criteria;

            Console.WriteLine("Enter the sort criteria(c for cost, n for name)\n(NB: In event of invalid input, criteria will be set to name by default)");
            criteria = Console.ReadLine() == "n" ? "name" : "cost";

            inventory.SetSortCriteria(criteria);

           
        }

        static double ValidateInputDouble()
        {
            if (!double.TryParse(Console.ReadLine(), out double response))
            {
                Console.WriteLine("Invalid input. Value set to 1.");
                return 1;
            }
            else
            {
                return response;
            }
        }

        static int ValidateInputInt()
        {
            if (!int.TryParse(Console.ReadLine(), out int response))
            {
                Console.WriteLine("Invalid input. Value set to 1.");
                return 1;
            }
            else
            {
                return response;
            }
        }

        static string TitleCase(string inputName)
        {
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(inputName.ToLower());
        }
    }

    public class Inventory
    {
        private const int MaxCapacity = 100;
        // This calculates the sum of all quantities every time you ask for it
        public int Capacity => ItemList.Sum(i => i.Quantity);
        private List<Item> ItemList = new List<Item>();
        private string SortCriteria = "name";

        public Inventory()
        {

        }

        public int GetCapacity()
        {
            return Capacity;
        }
        public void AddItem(string Name, double Cost, int Quantity)
        {
            var itemToFind = ItemList.FirstOrDefault(i => i.Name.Equals(Name, StringComparison.OrdinalIgnoreCase));

            if (itemToFind != null)
            {
                if (Capacity + Quantity < MaxCapacity)
                {
                    itemToFind.Quantity += Quantity;
                    Console.WriteLine($"added {Quantity} {Name}(s)!");
                }
                else
                {
                    Console.WriteLine("No space!!!");
                }

            }
            else
            {
                if (Capacity + Quantity < MaxCapacity)
                {
                    Item newItem = new Item(Name, Cost, Quantity);
                    ItemList.Add(newItem);
                    Console.WriteLine($"added {Quantity} {Name}(s)!");
                    SortInventory(SortCriteria);
                }
                else
                {
                    Console.WriteLine("No space!!!");
                }
            }
            

            
            
        }

        public void SearchForItem(string Name)
        {
            var itemToFind = ItemList.FirstOrDefault(i => i.Name.Equals(Name, StringComparison.OrdinalIgnoreCase));

            if (itemToFind != null)
            {
                Console.WriteLine(itemToFind.ToString());
            }
            else
            {
                Console.WriteLine("Item not found!");
            }

        }


        public void DeleteItemOLD(string Name, string quantityEntered) //inefficient, kept to compare with newer version
        {
            int quantityTobeRemoved;
            var itemToRemove = ItemList.FirstOrDefault(i => i.Name.Equals(Name, StringComparison.OrdinalIgnoreCase));

            if (itemToRemove != null)
            {
                if (quantityEntered == "all")
                {
                    Console.WriteLine($"removed all {itemToRemove.Name}(s)!");
                    ItemList.Remove(itemToRemove);
                    SortInventory(SortCriteria);
                }
                else
                {
                    if (!int.TryParse(quantityEntered, out int response))
                    {
                        Console.WriteLine("Invalid input. Value set to 1.");
                        quantityTobeRemoved = 1;
                    }
                    else
                    {
                        quantityTobeRemoved = response;
                    }
                    if (quantityTobeRemoved > itemToRemove.Quantity) { quantityTobeRemoved = itemToRemove.Quantity; }//incase the user tries to delete a vlaue greater than the item's quantity
                    itemToRemove.Quantity = itemToRemove.Quantity - quantityTobeRemoved;

                    Console.WriteLine($"removed {quantityTobeRemoved} {itemToRemove.Name}(s)!");

                    if (itemToRemove.Quantity == 0)
                    {
                        ItemList.Remove(itemToRemove);
                        SortInventory(SortCriteria);
                    }
                }
            }
                
            
        }

        public void DeleteItem(string Name, string quantityEntered)
        {

            var item = ItemList.FirstOrDefault(i => i.Name.Equals(Name, StringComparison.OrdinalIgnoreCase));

            if (item == null)
            {
                Console.WriteLine("Item not found!");
                return;
            }

            int amountToRemove = 0;

            if (quantityEntered.ToLower() == "all")
            {
                amountToRemove = item.Quantity;
            }
            else if (int.TryParse(quantityEntered, out int result))
            {
                // Failsafe: Don't remove more than we actually have
                amountToRemove = Math.Min(result, item.Quantity);
            }
            else
            {
                Console.WriteLine("Invalid quantity. No items removed.");
                return;
            }

            item.Quantity -= amountToRemove;

            Console.WriteLine($"Removed {amountToRemove} {item.Name}(s).");

            if (item.Quantity <= 0)
            {
                ItemList.Remove(item);
                SortInventory(SortCriteria);
            }
        }

        public void ShowAll()
        {
            double Totalvalue = ItemList.Sum(i => i.Cost * i.Quantity);
            foreach (Item item in ItemList)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine($"Total value: {Totalvalue}");


        }

        public void SortInventory(string criteria)
        {
            if (criteria == "name")
            {
                ItemList = ItemList.OrderBy(i => i.Name).ToList();
            }
            else if (criteria == "cost")
            {
                ItemList = ItemList.OrderByDescending(i => i.Cost).ToList();
            }

        }

        public void SetSortCriteria(string criteria)
        {
            SortCriteria = criteria;
            SortInventory(SortCriteria); 
            Console.WriteLine("Inventory sorted by " + criteria);
        }

        public void LoadData(string Inventorydata)
        {
            try//Incase the file cant be found or hasn't been made yet
            {
                string[] ItemData = new string[3];
                using (StreamReader SR = new StreamReader(Inventorydata))
                {
                    while (SR.Peek() > -1)
                    {
                        string line = SR.ReadLine();
                        ItemData = line.Split(',');

                        if (ItemData.Length == 3)
                        {
                            
                            Item newitem = new Item(ItemData[0], Convert.ToDouble(ItemData[1]), Convert.ToInt32(ItemData[2]));
                            ItemList.Add(newitem);
                        }
                    }
                }
            }
            catch
            {
                Console.WriteLine("File not found!");
            }
        }

        public void SaveInventoryData(string SaveFile)
        {
            using (StreamWriter FileHandler = new StreamWriter(SaveFile))
            {
                string ItemData;

                foreach (Item item in ItemList)
                {

                    ItemData = $"{item.Name},{item.Cost},{item.Quantity}";
                    FileHandler.WriteLine(ItemData);
                }
            }

                

            
        }
    }
    public class Item
    {
        public string Name { get; set; }
        public double Cost { get; set; }
        public int Quantity { get; set; }

        public Item(string Name, double Cost, int Quantity)
        {
            this.Name = Name;
            this.Cost = Cost;
            this.Quantity = Quantity;
        }

        public override string ToString()
        {
            return string.Format("[Name: {0}, Cost: {1}, Quantity: {2}]",Name,Cost,Quantity);
        }
    }
}
