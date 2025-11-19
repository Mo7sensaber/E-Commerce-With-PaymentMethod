using Shared.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.RepoInterface
{
    public interface IAuthentecationService
    {
        Task<ReturnUserDto> Register(RegisterDto registerUserDto);
        Task<ReturnUserDto> Login(LoginDto loginDto);
        Task<bool> CheckEmailAsync(string email);
        Task<AddressDto> GetCurrentUserAddressAsync(string email);
        Task<AddressDto> UpdateUserAddressAsync(string email,AddressDto addressDto);
        Task<ReturnUserDto> GetCurrentUserAsync(string email);
    }
}
