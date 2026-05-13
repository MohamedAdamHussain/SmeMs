using System;
using System.Collections.Generic;
using System.Text;

namespace SmeMs.Domain.Enums
{
    public enum InvoiceStatus
    {
        Draft, Confirmed, Paid, Partial, Cancelled
    }

    public enum PaymentMethod
    {
        Cash, Credit, BankTransfer, Partial
    }

    public enum Currency
    {
        SYP, USD
    }
    public enum InventoryMovementType
    {
        In, Out
    }

    public enum InventoryMovementReason
    {
        Sale, Purchase, Adjustment, Damage, Transfer
    }

    public enum EmployeeRole
    {
        Owner , Cashier , Accountant, SalesRep
    }

    public enum ExpenseType
    {
        Salary , Rent , ELectricity , Water , Other
    }

    public enum PurchaseOrderStatus
    {
        Pending , PartiallyReceived , FullyReceived , Cancelled
    }
}
