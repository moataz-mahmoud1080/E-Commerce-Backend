using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Commen;
using E_Commerce.Application.DTOs.Identitys;
using E_Commerce.Application.Result;
using E_Commerce.Application.Services.InterFace;
using E_Commerce.Infrastructure.Data.Identity.Entitys;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Data.Identity.Services
{
    internal class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _user;

        public IdentityService(UserManager<ApplicationUser> user)
        {
           _user = user;
        }
        public async Task<Result<IidentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _user.FindByEmailAsync(email);
            if (user == null)
              return Result<IidentityUserResult>
                    .Fail(Error.NotFound("User Not Found",$"User With Email : {email}  not Found"));
            
            else
            {
                var newUser = new IidentityUserResult
                {
                    Id= user.Id,
                    Email =user.Email,
                    UserName = user.UserName,
                    DisplayNamy = user.DisplayName
                };
                return Result<IidentityUserResult>.Ok(newUser);
            }
        }
        public async Task<Result<bool>> CheckUserPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await _user.FindByEmailAsync(email);
            if (user == null)
                return Result<bool>
                      .Fail(Error.NotFound("User Not Found", $"User With Email : {email} Wath not Found"));

            else
            {
                var isPasswordValid = await _user.CheckPasswordAsync(user, password);

                return Result<bool>.Ok(isPasswordValid);
            }

        }
        public async Task<Result<IidentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var user = new ApplicationUser
            {
                Email = registerDto.Email,
                UserName = registerDto.UserName,
                DisplayName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber
            };
            var result= await _user.CreateAsync(user,registerDto.Password);
            if (!result.Succeeded)
            {
                var fail = result.Errors.Select(e => new Error(e.Description, e.Code)).ToList();
                return Result<IidentityUserResult>.Fail(fail);
            }

            return Result<IidentityUserResult>.Ok(new IidentityUserResult(user.Id,user.Email,user.UserName,user.DisplayName));
        }
        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default)
        {
            var user = await _user.FindByEmailAsync(email);
            if (user == null)
                return Result<IReadOnlyList<string>>
                      .Fail(Error.NotFound("User Not Found", $"User With Email : {email}  not Found"));

            var roles = await _user.GetRolesAsync(user);
            return Result<IReadOnlyList<string>>.Ok(roles.ToList());
        }
        public async Task<Result<bool>> EmailExistAsync(string email, CancellationToken ct = default)
            => await _user.FindByEmailAsync(email) is not null 
                ? Result<bool>.Ok(true) 
                : Result<bool>.Ok(false);
        public async Task<Result<AddressDto>> GetUserAdressByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _user.Users.Include(u=> u.Address).FirstOrDefaultAsync(u=>u.Email==email,ct);
            if(user?.Address is  null)
                return Result<AddressDto>.Fail(Error.NotFound("User Address Not Found", $"User With Email : {email}  not Found"));
            return Result<AddressDto>.Ok(new AddressDto
            {
                City = user.Address.City,
                Counrty = user.Address.Counrty,
                Street = user.Address.Street,
                FirstName = user.Address.FirstName,
                LastName = user.Address.LastName
            });
        }

        public async Task<Result<AddressDto>> CreateOrUpdateUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            var user = await _user.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email, ct);
            
            if (user?.Address is null)
            {
                //Create Address
                user.Address= new Address
                {
                    FirstName = addressDto.FirstName,
                    LastName = addressDto.LastName,
                    City = addressDto.City,
                    Counrty = addressDto.Counrty,
                    Street = addressDto.Street

                };
            }
            else
            {
                //Update Address
                user.Address.FirstName = addressDto.FirstName;
                user.Address.LastName = addressDto.LastName;
                user.Address.Counrty = addressDto.Counrty;
                user.Address.City=addressDto.City;
                user.Address.Street = addressDto.Street;
            }


            //To Update DataBase
            var result = await _user.UpdateAsync(user);
            if (result.Succeeded)
                return Result<AddressDto>.Ok(addressDto);
            else
                return Result<AddressDto>.Fail(Error.Failure("Failure", string.Join(";", result.Errors.Select(e => e.Description))));
        }
    }
}
