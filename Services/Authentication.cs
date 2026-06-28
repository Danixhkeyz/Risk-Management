using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RiskManagement.Data;
using RiskManagement.DTOs;
using RiskManagement.Models;
using RiskManagement.Services;

namespace RiskManagement.Services;

public class Authentication : IAuthentication
{
    private readonly NewRiskDbContext dbContext;
    private readonly IConfiguration configuration;

    public Authentication(NewRiskDbContext dbContext, IConfiguration configuration)
    {
        this.dbContext = dbContext;
        this.configuration = configuration;
    }

    public async Task<TokenResponseDto?> LoginAsync(UserDto userDto)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == userDto.Email);

        if (user is null)
        {
            return null;
        }

        if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHasher, userDto.Password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        /* Passing the method to Returns two tokens, JWT Token and Refresh Token */
        TokenResponseDto request = await CreateTokenResponse(user);

        return request;
    }

    /* This is a method to Returns two tokens, JWT Token and Refresh Token */
    private async Task<TokenResponseDto> CreateTokenResponse(User user)
    {
        return new TokenResponseDto
        {
            AccessToken = CreateToken(user),
            RefreshToken = await GenerateAndSaveRefreshToken(user)
        };
    }

    public async Task<User?> RegisterAsync(UserDto userDto)
    {
        if(await dbContext.Users.AnyAsync(u => u.Email == userDto.Email))
        {
            return null;
        }

        var user = new User();
        
       var hashedPassword = new PasswordHasher<User>().HashPassword(user, userDto.Password);

            user.FullName = userDto.FullName;
            user.Email = userDto.Email;
            user.PhoneNumber = userDto.PhoneNumber;
            user.Role = userDto.Role;
            user.PasswordHasher = hashedPassword;

            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();

            return user;
    }

    /* This will store the refresh token service to the controller */
    public async Task<TokenResponseDto?> RefreshToken(RefreshTokenRequestDto tokenRequestDto)
    {
        var user = await ValidateRefreshTokenAsync(tokenRequestDto.UserId, tokenRequestDto.RefreshToken);
        if(user is null)
            return null;
        
        var request = await CreateTokenResponse(user);

        return request;
    }

    /* Validating the refresh token */
    private async Task<User?> ValidateRefreshTokenAsync(Guid userId, string refreshToken)
    {
        var user = await dbContext.Users.FindAsync(userId);
        if(user is null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return null;
        }

        return user;
    }

    /* Generate Refresh Token using random number generator */
    private string GenerateRefreshToken()
    {
        var randomNumber = new Byte[32];
        var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    /* Saving the refresh token to the database */
    private async Task<string> GenerateAndSaveRefreshToken(User user){
        var refreshToken = GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        await dbContext.SaveChangesAsync();
        return refreshToken;
    }

        /* Register the claims and create a web Token */
        private string CreateToken(User user)
        {
            /* Register the claims */
            var clamis = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.MobilePhone, user.PhoneNumber),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            /* Getting the key from appsettings.json and registering the key */
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetSection("AppSettings:Token").Value!));


            /* Creating the digital signature*/
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            /* Sotring user information in the token */
            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: clamis,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            /* Generate the JWT Token */
            var jwtHandler = new JwtSecurityTokenHandler();
            var token = jwtHandler.WriteToken(tokenDescriptor);

            return token;
        }


}
