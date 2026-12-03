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
        private readonly Token _token;

        public UsuariosController(DatabaseRiscoErabiscoContext context, Token token)
        {
            _context = context;
            _token = token;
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
        [Authorize(Policy = "Adm")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
          if (_context.Usuarios == null)
          {
              return NotFound();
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
            if (UsuarioEmailVerificar(usuario.Email))
            {
                return BadRequest("Email ja cadastrado");
            }

            usuarioExistente.Nome = usuario.Nome;
            usuarioExistente.Email = usuario.Email;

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

        // POST: api/Usuarios
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //Precisa ser o ususairo que está logado para mudar os dados do usuario(troca anonimo para autorizado)
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<Usuario>> PostUsuario(UsuarioDto.CreateUsuarioDto usuario)
        {
            Usuario usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == usuario.Email);
            if (usuarioExistente != null)
            {
                return BadRequest("Email já cadastrado.");
            }
            var hash = new PasswordHasher<Usuario>();
            var novoUsuario = new Usuario
            {
                Nome = usuario.Nome,
                Email = usuario.Email,
                Senha = hash.HashPassword(usuarioExistente, usuario.Senha)
            };

            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync();

            string token = _token.CreateToken(novoUsuario.Email, novoUsuario.IdUsuario.ToString(), novoUsuario.Nome);
            return Ok(token);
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

        private bool UsuarioEmailVerificar(string email)
        {
            return (_context.Usuarios?.Any(e => e.Email == email)).GetValueOrDefault();
        }
    }
}
