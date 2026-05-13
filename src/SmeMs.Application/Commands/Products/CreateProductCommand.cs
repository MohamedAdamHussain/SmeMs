using MediatR;
using System;
namespace SmeMs.Application.Commands.Products
{
    public record CreateProductCommand(
        string Name,
        decimal CostPrice,
        decimal SellPrice,
        string Unit,
        decimal MinStock,
        string? Barcode,
        string? Description
        ) : IRequest<Guid>;
}
