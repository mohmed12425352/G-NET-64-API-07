using UrbanCart.Application.Common;
using UrbanCart.Domain.Entities.Products;

namespace UrbanCart.Application.Specifications
{
    internal class ProductCountSpecifications : BaseSpecification<Product, int>
    {
        public ProductCountSpecifications(ProductQueryParams queryParams)
            : base(p =>
                (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId)
                && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId)
                && (string.IsNullOrWhiteSpace(queryParams.SearchValue)
                    || p.Name.ToLower().Contains(queryParams.SearchValue!.ToLower())))
        {
        }
    }
}