using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BethanyPieShop.InventoryManagment.Domain.General;

namespace BethanyPieShop.InventoryManagment.Domain.ProductManagement
{
    public partial class Product
    {
        private int id;
        private string name = string.Empty;
        private string? Description;

        private int maxItemsInStock = 0;


        public int Id
        {
            get
            {
                return id;
            }
            set
            {
                id = value;
            }

        }

        public string Name
        {
            get
            {
                return Description;
            }
            set
            {
                if (value == null)
                {
                    Description = string.Empty;
                }
                else
                {
                    Description = value.Length > 250 ? value[..250] : value;
                }
            }
        }
        public UnitType UnitType { get; set; }

        public int AmountInStock { get; private set;}
        public bool IsBelowStockThreshold { get; private set;}
        public Price Price { get; set;}

        public Product(int id) : this(id, string.Empty) { }

        public Product(int Id, string name)
        {
            this.Id = id;
            Name = name;
        }

        public Product(int id, string name, string? description,Price price, UnitType unitType, int maxAmountInStock)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;  
            UnitType = unitType;

            maxItemsInStock = maxAmountInStock;

            UpdateLowStock();

        }


        public void UseProduct(int items)
        {
            if (items <= AmountInStock)
            {
                AmountInStock -= items;

                UpdateLowStock();

                Log($"amount in stock updated now {AmountInStock} items in stock.");
            }

            else
            {
                Log($"not enough items on stock for{CreateSimpleProductRepresentation()}. {AmountInStock} available but {items} requested");

            }
        }
        public void IncreaseStock()
        {
            AmountInStock++;
        }
        public void IncreaseStock(int amount)
        {
            int newStock = AmountInStock + amount;
            if (newStock <= maxItemsInStock)
            {
                AmountInStock += amount;
            }
            else
            {
                AmountInStock = maxItemsInStock;
                Log($"{CreateSimpleProductRepresentation} stock overflow. {newStock - AmountInStock} istems ordered that couldnt be stored.");
            }
            if (AmountInStock > 10)
            {
                IsBelowStockThreshold = false;
            }
        }
        public void DecreaseStock(int items, string reason)
        {
            if (maxItemsInStock <= AmountInStock)
            {
                AmountInStock -= items;
            }
            else
            {
                AmountInStock = 0;
            }
            UpdateLowStock();
            Log(reason);
        }


        public string DisplayDetailsShort()
        {
            return $"{id} {name} \n{AmountInStock} items in stock";
        }

        public string DisplayDetalsFull()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"{Id} {Name}\n{Description}\n{Price}\n{AmountInStock} items in stock "); 

            if (IsBelowStockThreshold)
            {
                sb.Append("\n!!stock low!!");
            }
            return sb.ToString();
        }

        public string DisplayDetailsFull(string extraDetails)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"{Id} {Name}\n{Description}\n{Price}\n{AmountInStock} items in stock ");

            sb.Append(extraDetails);

            if (IsBelowStockThreshold)
            {
                sb.Append("\n!!stock low!!");
            }

            return sb.ToString();

        }


        
    }
}
