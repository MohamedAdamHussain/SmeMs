using SmeMs.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace SmeMs.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string? Phone { get; private set; }
        public string? Address { get; private set; }
        public decimal DiscountPercentage { get; private set; }
        public decimal Balance { get; private set; }
        public bool IsActive { get; private set; } = true;

        private Customer () { }

        public static Customer Create(string name, string? phone, string? address, decimal discountPercentage)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("اسم الزبون مطلوب");

            if (discountPercentage < 0 || discountPercentage > 100)
                throw new DomainException("نسبة الخصم يجب أن تكون بين 0 و 100");

            return new Customer
            {
                Name = name,
                Phone = phone,
                Address = address,
                DiscountPercentage = discountPercentage
            };
        }


        public void AddDebt(decimal amount)
        {
            if (amount <= 0)
                throw new DomainException("المبلغ يجب أن يكون موجباً");

            Balance += amount;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ReduceDebt(decimal amount)
        {
            if (amount <= 0)
                throw new DomainException("المبلغ يجب أن يكون موجباً");

            Balance -= amount;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
