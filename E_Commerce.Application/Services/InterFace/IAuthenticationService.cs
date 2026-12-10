using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.DTOs.Identitys;
using E_Commerce.Application.Result;

namespace E_Commerce.Application.Services.InterFace
{
    public interface IAuthenticationService
    {
        //Email & Password => Email . DisplayName, Token
        Task<Result<UserOutDto>> LoginAsync(UserLogeDto logeDto, CancellationToken ct = default);
        Task<Result<UserOutDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default);
        Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default);
        Task<Result<UserOutDto>> GetCurrentUserAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> GetUserAdressAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> UpsertUserAddressAsync(string email , AddressDto address , CancellationToken ct = default);

    }
}
