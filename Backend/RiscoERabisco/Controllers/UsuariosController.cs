using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiscoERabisco.Dto;
using RiscoERabisco.Models;
using RiscoERabisco.Services;

namespace RiscoERabisco.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly DatabaseRiscoErabiscoContext _context;
        private readonly EmailService _emailServices;
        private readonly Token _token;

        public UsuariosController(DatabaseRiscoErabiscoContext context, Token token, EmailService emailServices)
        {
            _context = context;
            _token = token;
            _emailServices = emailServices;
        }

        // GET: api/Usuarios
        [HttpGet]
        [Authorize(Policy = "Adm")]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
          if (_context.Usuarios == null)
          {
              return NotFound();
          }
            return await _context.Usuarios.ToListAsync();
        }

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
          if (_context.Usuarios == null)
          {
              return NotFound();
          }
          if(idUsuarioLogado != id && idUsuarioLogado != 1)
            {
                return Forbid();
            }
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return usuario;
        }

        // PUT: api/Usuarios/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> PutUsuario(int id, UsuarioDto.PutUsuarioDto usuario)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var usuarioExistente = await _context.Usuarios.FindAsync(id);

            if(usuarioExistente == null) { 
                return NotFound("Nenhum usuario encontrado");
            }
            if (usuarioExistente.IdUsuario != idUsuarioLogado && idUsuarioLogado != 1)
            {
                return Forbid();
            }

            usuarioExistente.Nome = usuario.Nome;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
        
        //Inciar o cadastro com os dados para enviar depois o token para email apra finalizar
        [HttpPost("iniciar-cadastro")]
        [AllowAnonymous]
        public async Task<IActionResult> IniciarCadastro([FromBody] UsuarioDto.CreateUsuarioDto usuarioDto)
        {
            var emailJaCadastrado = await _context.Usuarios.AnyAsync(u => u.Email == usuarioDto.Email);
            if (emailJaCadastrado)
            {
                return BadRequest(new { mensagem = "Este e-mail já está cadastrado no sistema." });
            }

            var pendentesAntigos = _context.UsuarioPendente.Where(p => p.Email == usuarioDto.Email);
            _context.UsuarioPendente.RemoveRange(pendentesAntigos);

            var tempUsuario = new Usuario();
            var hash = new PasswordHasher<Usuario>();
            string senhaHash = hash.HashPassword(tempUsuario, usuarioDto.Senha);

            var usuarioPendente = new UsuarioPendente
            {
                Nome = usuarioDto.Nome,
                Email = usuarioDto.Email,
                SenhaHash = senhaHash,
                Token = Guid.NewGuid().ToString(),
                DataExpiracao = DateTime.UtcNow.AddMinutes(15) 
            };

            _context.UsuarioPendente.Add(usuarioPendente);
            await _context.SaveChangesAsync();

            var corpoEmail = $"<p>Olá {usuarioPendente.Nome},</p><p>Use o codigo abaixo para poder criar a conta:</p><p>{usuarioPendente.Token}</p>";

            await _emailServices.EnviarEmailAsync(usuarioPendente.Email, "Confirme seu Cadastro - Risco & Rabisco", corpoEmail);

            return Ok(new { mensagem = "Cadastro iniciado! Verifique seu e-mail para confirmar a conta." });
        }

        // Finizar o cadastro usando os dados do token e da tabela auxiliar
        [HttpPost("finalizar-cadastro")]
        [AllowAnonymous]
        public async Task<IActionResult> FinalizarCadastro([FromQuery] string token)
        {
            var pendente = await _context.UsuarioPendente
                .FirstOrDefaultAsync(p => p.Token == token && p.DataExpiracao > DateTime.UtcNow);

            if (pendente == null)
            {
                return BadRequest(new { mensagem = "Token de confirmação inválido ou expirado." });
            }

            var novoUsuario = new Usuario
            {
                Nome = pendente.Nome,
                Email = pendente.Email,
                Senha = pendente.SenhaHash
            };

            _context.Usuarios.Add(novoUsuario);

            _context.UsuarioPendente.Remove(pendente);

            await _context.SaveChangesAsync();

            string jwtToken = _token.CreateToken(novoUsuario.Email, novoUsuario.IdUsuario.ToString(), novoUsuario.Nome);

            return Ok(new { token = jwtToken, mensagem = "E-mail confirmado e conta criada com sucesso!" });
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (_context.Usuarios == null)
            {
                return NotFound();
            }
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound("Nenhum usuario encontrado");
            }
            if(id != idUsuarioLogado && idUsuarioLogado != 1)
            {
                return Forbid();
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UsuarioExists(int id)
        {
            return (_context.Usuarios?.Any(e => e.IdUsuario == id)).GetValueOrDefault();
        }
    }
}
