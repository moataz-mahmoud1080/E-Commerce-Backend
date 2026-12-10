using System.Security.Claims;
using E_Commerce.Application.DTOs.Identitys;
using E_Commerce.Application.Services.InterFace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{

    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authentication;

        public AuthenticationController(IAuthenticationService authentication)
        {
            ArgumentNullException.ThrowIfNull(authentication);
            _authentication = authentication;
        }
        //Post => api/Authentication/login .

        [HttpPost("login")]
        public async Task<ActionResult<UserOutDto>> Login(UserLogeDto user, CancellationToken ct =default)
            =>ToActionResult( await _authentication.LoginAsync(user, ct));

        //Post =>api/Authentication/register
        [HttpPost("register")]
        public async Task<ActionResult<UserOutDto>> Regiter (RegisterDto register, CancellationToken ct =default)
            =>ToActionResult(await _authentication.RegisterAsync(register, ct));

        //Get => api/Authentication/emailexists
        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmailExists([FromQuery]string email, CancellationToken ct =default)
            =>ToActionResult(await _authentication.CheckEmailExistsAsync(email, ct));

        //Get => api/Authentication/cuurentuser
        [Authorize]
        [HttpGet("cuurentuser")]
        public async Task<ActionResult<UserOutDto>> GetCurrentUser(CancellationToken ct =default)
            =>ToActionResult(await _authentication.GetCurrentUserAsync(GetEmailFromToken(), ct));

        //Get => api/Authentication/address
        [Authorize]
        [HttpGet("address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAdress(CancellationToken ct =default)
            =>ToActionResult(await _authentication.GetUserAdressAsync(GetEmailFromToken(), ct));

        //Put=> هضيف او اعدل علي الادريس يوزد
        [Authorize]
        [HttpPut]
        public async Task<ActionResult<AddressDto>> InsertOrUpdateUserAdderess(AddressDto addressDto, CancellationToken ct = default)
            => ToActionResult(await _authentication.UpsertUserAddressAsync(GetEmailFromToken(), addressDto));
    }
}
