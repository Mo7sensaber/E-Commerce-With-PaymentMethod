using AutoMapper;
using Domain.Exceptionss;
using Domain.Model.IdentityModule;
using Domain.RepoInterface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shared.UserDtos;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AuthentacationService : IAuthentecationService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;
        private readonly IMapper mapper;

        public AuthentacationService(UserManager<ApplicationUser> userManager,IConfiguration configuration,IMapper mapper)
        {
            this.userManager = userManager;
            this.configuration = configuration;
            this.mapper = mapper;
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var FindEmail=await userManager.FindByEmailAsync(email);
            if (FindEmail == null)
            {
                return false;
            }
            return true;
        }

        public async Task<AddressDto> GetCurrentUserAddressAsync(string email)
        {
            var FindAddress= await userManager.Users.Include(u=>u.Adress).FirstOrDefaultAsync(e=>e.Email==email);
            if (FindAddress == null)
            {
                throw new NotFoundEmail(email);
            }
            
            return mapper.Map<AddressDto>(FindAddress.Adress);
        }
        public async Task<AddressDto> UpdateUserAddressAsync(string email, AddressDto addressDto)
        {
            var FindUser= userManager.Users.Include(u => u.Adress).FirstOrDefault(e => e.Email == email);
            if (FindUser == null)
            {
                throw new NotFoundEmail(email);
            }
            if (FindUser.Adress != null)
            {
                FindUser.Adress.FirstName = addressDto.FirstName;
                FindUser.Adress.LastName = addressDto.LastName;
                FindUser.Adress.City = addressDto.City;
                FindUser.Adress.Country = addressDto.Country;
                FindUser.Adress.Street = addressDto.Street;
            }
            else
            {
                FindUser.Adress= mapper.Map<AddressDto, Address>(addressDto);
            }
            var result=await userManager.UpdateAsync(FindUser);
            if (result.Succeeded)
            {
                return mapper.Map<AddressDto>(FindUser.Adress);
            }
            else
            {
                var Errors = result.Errors.Select(e => e.Description).ToList();
                throw new BadRequestException(Errors);
            }
        }

        public async Task<ReturnUserDto> GetCurrentUserAsync(string email)
        {
            var FindUser=await userManager.FindByEmailAsync(email);
            if(FindUser == null)
            {
                throw new NotFoundEmail(email);
            }
            else
            {
                var user = new ReturnUserDto
                {
                    DisplayName = FindUser.DisplayName,
                    Email = FindUser.Email,
                    Token = await GenerateToken(FindUser)
                };
                return user;
            }
        }

        public async Task<ReturnUserDto> Login(LoginDto loginDto)
        {
            var FindUser = await userManager.FindByEmailAsync(loginDto.Email);
            if (FindUser == null)
            {
                throw new NotFoundEmail(loginDto.Email);
            }
            else
            {
                var CheckPassword = await userManager.CheckPasswordAsync(FindUser, loginDto.Password);
                if (!CheckPassword)
                {
                    throw new UnAuthorizedException();
                }
                else
                {
                    return new ReturnUserDto
                    {
                        DisplayName = FindUser.DisplayName,
                        Email = FindUser.Email,
                        Token = await GenerateToken(FindUser)
                    };
                }
            }
        }


        public async Task<ReturnUserDto> Register(RegisterDto registerUserDto)
        {
            var Regist = new ApplicationUser()
            {
                DisplayName = registerUserDto.DisplayName,
                Email = registerUserDto.Email,
                UserName = registerUserDto.Email,
                PhoneNumber = registerUserDto.PhoneNumber
            };
            var result =await userManager.CreateAsync(Regist, registerUserDto.Password);
            if (result.Succeeded)
            {
                return new ReturnUserDto()
                {
                    DisplayName = Regist.DisplayName,
                    Email = Regist.Email,
                    Token =await GenerateToken(Regist)
                };
            }
            else
            {
                var Errors= result.Errors.Select(e => e.Description).ToList();
                throw new BadRequestException(Errors);
            }
        }


        private async Task<string> GenerateToken(ApplicationUser user)
        {
            var Claims= new List <Claim>
            {
                new Claim(ClaimTypes.Email,user.Email) ,
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Name,user.DisplayName)
            };
            var role = await userManager.GetRolesAsync(user);
            foreach(var Roles in role)
            {
                Claims.Add(new Claim(ClaimTypes.Role, Roles));
            }
            var secretKey = configuration.GetSection("JWToptions")["SecretKey"] ;
            var key= new  SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds= new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: configuration.GetSection("JWToptions")["Issuer"]
                , audience: configuration.GetSection("JWToptions")["Audience"]
                , claims: Claims
                , expires: DateTime.Now.AddHours(1)
                , signingCredentials: creds

                );
            return new JwtSecurityTokenHandler().WriteToken(token); 
        }
    }
}
