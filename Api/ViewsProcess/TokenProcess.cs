namespace Api.ViewsProcess
{
    using Core.DTOs.Integration.Authentication;
    using Core.DTOs.Portal_Funcionarios.Login;
    using Core.Entities;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.IdentityModel.Tokens;
    using NPOI.SS.Formula.Functions;
    using System;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Security.Claims;
    using System.Text;
    using static NPOI.HSSF.Util.HSSFColor;

    public class TokenProcess
    {
        private readonly IConfiguration _configuration;        

        public TokenProcess(IConfiguration configuration)
        {
            _configuration = configuration;            
        }

        //claves_eguimiento_token: seguimientotokenasdf644654sdaf6
        public string GenerateToken(LoginToken usuario, HttpContext httpContext)
        {
            //Header
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:SecretKey"]));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            var header = new JwtHeader(signingCredentials);

            //Claims
            var claims = new[]
            {
                new Claim("ID", usuario.Id.ToString()),
                new Claim("Usuario", usuario.Usuario),
                new Claim("Id_empresa", usuario.Id_empresa.ToString()),
                new Claim("Role", usuario.Rol),
                new Claim("Estado", usuario.Estado),
                new Claim("Estado_Proceso", usuario.Estado_Proceso),
                new Claim("Identificacion", usuario.Identificacion.ToString()),
                new Claim("Ciudad", usuario.Ciudad.ToString())
            };

            //Payload
            var payload = new JwtPayload
            (
                _configuration["Authentication:Issuer"],
                _configuration["Authentication:Audience"],
                claims,
                DateTime.Now,
                DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Authentication:ExpireToken"]))
            );

            var token = new JwtSecurityToken(header, payload);            

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateTokenOsf(AuthenticationResponseDto authenticationResponseDto)
        {
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:SecretKey"]));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
            var header = new JwtHeader(signingCredentials);
            DateTime fecha_vence = DateTime.Parse(authenticationResponseDto.fecha_vence);
            var claims = new[]
            {
                new Claim("Role", authenticationResponseDto.role),
            };
            var payload = new JwtPayload
            (
                _configuration["Authentication:Issuer"],
                _configuration["Authentication:Audience"],
                claims,
                DateTime.UtcNow,
                fecha_vence
            );
            var token = new JwtSecurityToken(header, payload);
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            //var count = tokenString.Length;
            return tokenString;
        }

    }
}