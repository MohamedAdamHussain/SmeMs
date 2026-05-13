using System;
using System.Collections.Generic;
using System.Text;
using SmeMs.Domain.Enums;
using SmeMs.Domain.Exceptions;
namespace SmeMs.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string? Barcode { get; private set; }
        public string? Description { get; private set; }
        public decimal CostPrice { get; private set; }
        public decimal SellPrice { get; private set; }
        public string Unit { get; private set; } = string.Empty;
        public decimal MinStock { get; private set; }
        public bool IsActive { get; private set; } = true;

        private Product() { }
        public static Product Create(string name, decimal costPrice, decimal sellPrice, string unit, decimal minStock = 0, string? barcode = null, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("اسم المنتج مطلوب");
            if (costPrice < 0 || sellPrice < 0)
                throw new DomainException("السعر لا يمكن أن يكون سالباً");
            if (sellPrice < costPrice)
                throw new DomainException("سعر البيع لا يمكن أن يكون أقل من سعر التكلفة");
            return new Product
            {
                Name = name,
                CostPrice = costPrice,
                SellPrice = sellPrice,
                Unit = unit,
                MinStock = minStock,
                Barcode = barcode,
                Description = description
            };
        }
        public void UpdatePrice(decimal newSellPrice)
        {
            if (newSellPrice < CostPrice)
                throw new DomainException("سعر البيع لا يمكن أن يكون أقل من سعر التكلفة");

            SellPrice = newSellPrice;
            UpdatedAt = DateTime.UtcNow;
        }
        public void Deactivate() => IsActive = false;

    }
}
