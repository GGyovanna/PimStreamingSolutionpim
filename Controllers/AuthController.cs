using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using PimStreaming.Dtos;
// (Num projeto real, usaria o UsuarioRepository e Password Hashing)

namespace PimStreaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // POST: api/Auth/Login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            // --- SIMULAÇÃO DE LOGIN ---
            // Em um projeto real:
            // 1. Buscar o usuário no banco pelo email (usando UsuarioRepository)
            // 2. Verificar se o usuário existe
            // 3. Verificar se a senha (hash) bate
            
            // Para este PIM, vamos simular que o login "admin@email.com" / "senha123" é válido
            // e pertence ao usuário de ID = 1.
            
            if (loginDto.Email != "admin@email.com" || loginDto.Senha != "senha123")
            {
                return Unauthorized("Email ou senha inválidos.");
            }
            
            var usuarioSimuladoId = 1;
            var nomeUsuarioSimulado = "Administrador";
            // --- FIM DA SIMULAÇÃO ---
            

            // Se o login for válido, gerar o Token JWT
            var token = GerarTokenJwt(usuarioSimuladoId, nomeUsuarioSimulado);
            
            return Ok(new LoginResponseDto 
            {
                Token = token,
                NomeUsuario = nomeUsuarioSimulado
            });
        }
        
        private string GerarTokenJwt(int usuarioId, string nomeUsuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            // A MESMA chave secreta definida no Program.cs
            var chaveSecreta = Encoding.ASCII.GetBytes("SUA_CHAVE_SECRETA_MUITO_LONGA_E_SEGURA_AQUI_PIM2024"); 
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                // Claims são informações que carregamos dentro do token
                Subject = new ClaimsIdentity(new[]
                {
                    // ClaimTypes.NameIdentifier é o padrão para o ID do usuário
                    new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()),
                    new Claim(ClaimTypes.Name, nomeUsuario)
                }),
                Expires = DateTime.UtcNow.AddHours(8), // Duração do token
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(chaveSecreta), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}