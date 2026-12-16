using AutoMapper;
using UrbanCart.Application.DTOs.Products;
using UrbanCart.Domain.Entities.Products;
using Microsoft.Extensions.Options;

namespace UrbanCart.Application.Profiles
{
    internal class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
    {

        private readonly UrlSettings _urlSettings;
        public PictureUrlResolver(IOptions<UrlSettings> options)
        {
            _urlSettings = options.Value;
        }
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            // Source => images/products/FormalBlazer.jpg
            // Return => https://localhost:7108/Files/images/products/FormalBlazer.jpg
            var baseUrl = _urlSettings.BaseUrl.TrimEnd('/');
            var path = source.PictureUrl.TrimStart('/');
            return $"{baseUrl}/Files/{path}";
        }
    }

    public class UrlSettings
    {
        public string BaseUrl { get; set; }
    }
}
