using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identitys;
using E_Commerce.Application.Result;
using E_Commerce.Application.Services.InterFace;

namespace E_Commerce.Application.Services.Classes
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;
        public AuthenticationService(IIdentityService identityService ,ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }
        public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
            =>await _identityService.EmailExistAsync(email, ct);
        public async Task<Result<UserOutDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var result = await _identityService.FindUserByEmailAsync (email, ct);
            var user = result.data;
            var rolesResult = await _identityService.GetUserRolesAsync(email, ct);
            var roles = rolesResult.data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles);
            return Result<UserOutDto>.Ok(new UserOutDto
            {
                Email = user.Email,
                DisplayName = user.DisplayNamy,
                Token = token
            });
        }
        public async Task<Result<UserOutDto>> LoginAsync(UserLogeDto logeDto, CancellationToken ct = default)
        {
            //Check Email
            var checkEmail= await _identityService.FindUserByEmailAsync(logeDto.Email,ct);
            if (!checkEmail.IsSuccess)
                return Result<UserOutDto>.Fail(checkEmail.Errors);

            //Check Password
            var checkPassword = await _identityService.CheckUserPasswordAsync(logeDto.Email, logeDto.Password, ct);
            if (!checkPassword.IsSuccess)
                return Result<UserOutDto>.Fail(checkPassword.Errors);
            if (!checkPassword.data)
                return Result<UserOutDto>.Fail(Error.Unauthorized("Invalid Email Or Password"));


            var roles = await _identityService.GetUserRolesAsync(logeDto.Email, ct);
            if (!roles.IsSuccess)
                return Result<UserOutDto>.Fail(roles.Errors);

            var user = checkEmail.data;
            var token = _tokenService.CreateToken(user.Id ,user.Email ,user.UserName ,roles.data);
            //Return Result
            return Result<UserOutDto>.Ok(new UserOutDto
            {
                Email = checkEmail.data.Email,
                DisplayName = checkEmail.data.DisplayNamy,
                Token = token
            });
        }
        public async Task<Result<UserOutDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var result= await _identityService.CreateUserAsync(registerDto,ct);
            if(!result.IsSuccess)
                return Result<UserOutDto>.Fail(result.Errors);
            var user = result.data;
            var rolesResult = await _identityService.GetUserRolesAsync(user.Email, ct);
            if (!rolesResult.IsSuccess)
                return Result<UserOutDto>.Fail(rolesResult.Errors);
            var roles = rolesResult.data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles);

            return Result<UserOutDto>.Ok(new UserOutDto
            {
                Email=registerDto.Email,
                DisplayName = registerDto.DisplayName,
                Token=token

            });
        }
        public async Task<Result<AddressDto>> GetUserAdressAsync(string email, CancellationToken ct = default)
            => await _identityService.GetUserAdressByEmailAsync(email, ct);
        public async Task<Result<AddressDto>> UpsertUserAddressAsync(string email, AddressDto address, CancellationToken ct = default)
            => await _identityService.CreateOrUpdateUserAddressAsync(email, address, ct);
    }
}