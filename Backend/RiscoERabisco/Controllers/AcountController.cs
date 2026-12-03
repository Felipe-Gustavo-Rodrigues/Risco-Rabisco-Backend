using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiscoERabisco.Dto;
using RiscoERabisco.Models;
using RiscoERabisco.Services;
using System.Security.Claims;

namespace RiscoERabisco.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AcountController : ControllerBase
    {
        public readonly DatabaseRiscoErabiscoContext _context;
        public readonly EmailService _emailService;
        public readonly Token _token;

        public AcountController(DatabaseRiscoErabiscoContext context, Token token, EmailService emailService)
        {
            _context = context;
            _token = token;
            _emailService = emailService;
        }

        //Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioDto.LoginUsuarioDto user)
        {
            var usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == user.Email);

            if (usuarioExistente == null)
            {
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos" });
            }

            var hash = new PasswordHasher<Usuario>();
            var resultado = hash.VerifyHashedPassword(usuarioExistente, usuarioExistente.Senha, user.Senha);

            if (resultado == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos" });
            }

            string token = _token.CreateToken(usuarioExistente.Email, usuarioExistente.IdUsuario.ToString(), usuarioExistente.Nome);

            return Ok(new { token });
        }

        //Para quando ja esta logado ou quando o usuario logado for o administrador (id = 1) e quiser trocar a senha de outro usuario
        [HttpPost("trocar-senha/{id}")]
        [Authorize]
        public async Task<IActionResult> TrocarSenha([FromBody] UsuarioDto.LoginUsuarioDto user, [FromRoute] int id)
        {
            var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(claimValue) || !int.TryParse(claimValue, out int idUsuarioLogado))
            {
                return Unauthorized(new { mensagem = "Usuário não autenticado." });
            }

            if (idUsuarioLogado != id && idUsuarioLogado != 1)
            {
                return Forbid();
            }

            var usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == user.Email);
            if (usuarioExistente == null)
            {
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos" });
            }

            var hash = new PasswordHasher<Usuario>();
            usuarioExistente.Senha = hash.HashPassword(usuarioExistente, user.Senha);

            _context.Usuarios.Update(usuarioExistente);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Senha alterada com sucesso" });
        }

        // Solicitar o envio do e-mail de recuperação
        [HttpPost("esqueci-senha")]
        public async Task<IActionResult> EsqueciSenha([FromBody] RecuperarSenhaDto.SolicitarRecuperacaoDto dto)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (usuario == null)
            {
                return Ok(new { mensagem = "Se o e-mail estiver cadastrado, as instruções foram enviadas." });
            }

            var tokenGerado = Guid.NewGuid().ToString();

            var registroToken = new ResetSenhaToken
            {
                Email = usuario.Email,
                Token = tokenGerado,
                DataExpiracao = DateTime.UtcNow.AddMinutes(15),
                Usado = false
            };

            _context.ResetSenhaToken.Add(registroToken);
            await _context.SaveChangesAsync();

            var linkFrontend = $"http://localhost:3000/redefinir-senha?token={tokenGerado}&email={usuario.Email}";

            var corpoHtml = $"<p>Você solicitou a recuperação de senha, se não solicitou nada apenas ignore essa mensagem.</p><p>Clique no link para redefinir: <a href='{linkFrontend}'>Redefinir Senha</a></p>";

            await _emailService.EnviarEmailAsync(usuario.Email, "Recuperação de Senha - Risco & Rabisco", corpoHtml);

            return Ok(new { mensagem = "E-mail de recuperação enviado com sucesso." });
        }

        //Redefinir a senha usando o token enviado por e-mail
        [HttpPost("redefinir-senha")]
        public async Task<IActionResult> RedefinirSenha([FromBody] RecuperarSenhaDto.RedefinirSenhaDto dto)
        {
            var registroToken = await _context.ResetSenhaToken
                .FirstOrDefaultAsync(t => t.Email == dto.Email &&
                                          t.Token == dto.Token &&
                                          !t.Usado &&
                                          t.DataExpiracao > DateTime.UtcNow);

            if (registroToken == null)
            {
                return BadRequest(new { mensagem = "Token inválido, expirado ou já utilizado." });
            }

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (usuario == null)
            {
                return NotFound(new { mensagem = "Usuário não encontrado." });
            }

            var hash = new PasswordHasher<Usuario>();
            usuario.Senha = hash.HashPassword(usuario, dto.NovaSenha);

            registroToken.Usado = true;

            _context.Usuarios.Update(usuario);
            _context.ResetSenhaToken.Update(registroToken);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Senha alterada com sucesso!" });
        }
    }
}

