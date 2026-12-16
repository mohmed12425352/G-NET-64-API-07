using UrbanCart.Domain.Entities.Products;

namespace UrbanCart.Application.Specifications
{
    internal class ProductsWithIdsSpecifications : BaseSpecification<Product, int>
    {
        public ProductsWithIdsSpecifications(HashSet<int> productIds) : base(p => productIds.Contains(p.Id))
        {

        }
    }
}
