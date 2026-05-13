using MediatR;
using SmeMs.Application.Interfaces;
using SmeMs.Domain.Entities;


namespace SmeMs.Application.Commands.Products
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IProductRepository _products;
        private readonly IUnitOfWork _unitOfWork;
        public CreateProductHandler(IProductRepository product, IUnitOfWork unitOfWork)
        {
            _products = product;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateProductCommand cmd, CancellationToken ct)
        {
            var product = Product.Create(
                cmd.Name,
                cmd.CostPrice,
                cmd.SellPrice,
                cmd.Unit,
                cmd.MinStock,
                cmd.Barcode,
                cmd.Description);
            await _products.AddAsync(product,ct);
            await _unitOfWork.SaveChangesAsync();
            return product.Id;
        }
    }
}
