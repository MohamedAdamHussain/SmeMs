using SmeMs.Domain.Enums;
using SmeMs.Domain.Exceptions;


namespace SmeMs.Domain.Entities
{
    public class InventoryMovement
    {
        public Guid ProductId { get; private set; }
        public Guid WarehouseId { get; private set; }
        public InventoryMovementType Type { get; private set; }
        public decimal Quantity { get; private set; }
        public InventoryMovementReason Reason { get; private set; }
        public Guid ReferenceId { get; private set; }
        public string? Notes { get; private set; }
        // Navigation Properties
        public Product Product { get; private set; } = null!;
        public Warehouse Warehouse { get; private set; } = null!;

        public InventoryMovement() { }

        public static InventoryMovement Create(Guid productId, Guid warehouseId, InventoryMovementType type, decimal quantity, InventoryMovementReason reason, Guid referenceId, string? notes)
        {
            if (quantity <= 0)
                throw new DomainException("الكمية يجب أن تكون أكبر من صفر");

            return new InventoryMovement
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                Type = type,
                Quantity = quantity,
                Reason = reason,
                ReferenceId = referenceId,
                Notes = notes
            };
        }
    }
}
