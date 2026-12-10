using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Commen;
using E_Commerce.Application.DTOs.Identitys;
using E_Commerce.Application.Result;

namespace E_Commerce.Application.Services.InterFace
{
    public interface IIdentityService
    {
        Task<Result<IidentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct=default);
        Task<Result<bool>> CheckUserPasswordAsync(string email, string password, CancellationToken ct = default);
        Task<Result<IidentityUserResult>> CreateUserAsync(RegisterDto registerDto,CancellationToken ct=default);
        Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default);
        Task<Result<bool>> EmailExistAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> GetUserAdressByEmailAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> CreateOrUpdateUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default);


    }
}
