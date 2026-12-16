using UrbanCart.Application.Common;
using UrbanCart.Application.DTOs.Authentications;

namespace UrbanCart.Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityUserResult>> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken cancellationToken = default);
        Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<string>>> GetRolesAsync(string email, CancellationToken cancellationToken = default);
        Task<Result<AddressDto>> GetAddressByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<Result<AddressDto>> UpSertAddressAsync(string email, AddressDto addressDto, CancellationToken cancellationToken = default);
        Task<Result<bool>> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    }
}
