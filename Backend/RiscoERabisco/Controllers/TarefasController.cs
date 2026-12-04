using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiscoERabisco.Dto;
using RiscoERabisco.Models;

namespace RiscoERabisco.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class TarefasController : ControllerBase
    {
        private readonly DatabaseRiscoErabiscoContext _context;

        public TarefasController(DatabaseRiscoErabiscoContext context)
        {
            _context = context;
        }

        // GET: api/Tarefas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarefa>>> GetTarefas()
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (_context.Tarefas == null)
            {
                return NotFound();
            }

            if (idUsuarioLogado == 1)
            {
                var todasTarefas = await _context.Tarefas.ToListAsync();
                return Ok(todasTarefas);
            }

            var tarefasDoUsuario = await _context.Tarefas
                .Where(a => a.IdUsuario == idUsuarioLogado)
                .ToListAsync();

            return Ok(tarefasDoUsuario);
        }

        // GET: api/Tarefas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tarefa>> GetTarefa(int id)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (_context.Tarefas == null)
            {
                return NotFound();
            }

            if (idUsuarioLogado == 1)
            {
                var tarefaAdmin = await _context.Tarefas.FindAsync(id);
                if (tarefaAdmin == null)
                {
                    return NotFound(new { mensagem = "Tarefa não encontrada." });
                }
                return Ok(tarefaAdmin);
            }

            var tarefaUsuario = await _context.Tarefas
                .FirstOrDefaultAsync(a => a.IdUsuario == idUsuarioLogado && a.IdTarefa == id);

            if (tarefaUsuario == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada ou sem permissão." });
            }

            return Ok(tarefaUsuario);
        }

        // PUT: api/Tarefas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTarefa(int id, TarefasDto.UpdateTarefaDto tarefaDto)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var tarefaExistente = await _context.Tarefas.FindAsync(id);

            if (tarefaExistente == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada." });
            }

            if (tarefaExistente.IdUsuario != idUsuarioLogado && idUsuarioLogado != 1)
            {
                return Forbid();
            }

            tarefaExistente.Categoria = string.IsNullOrEmpty(tarefaDto.Categoria) ? "Geral" : tarefaDto.Categoria.Trim().ToLower();
            tarefaExistente.TextoTarefa = tarefaDto.TextoTarefa;
            tarefaExistente.StatusConclusao = tarefaDto.StatusConclusao;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TarefaExists(id))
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

        // PATCH: api/Tarefas/texto/5
        [HttpPatch("texto/{id}")]
        public async Task<IActionResult> PatchTextoTarefa(int id, TarefasDto.UpdateTextoTarefaDto tarefaDto)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var tarefaExistente = await _context.Tarefas.FindAsync(id);

            if (tarefaExistente == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada." });
            }

            if (tarefaExistente.IdUsuario != idUsuarioLogado && idUsuarioLogado != 1)
            {
                return Forbid();
            }

            tarefaExistente.TextoTarefa = tarefaDto.TextoTarefa;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/Tarefas/status/5
        [HttpPatch("status/{id}")]
        public async Task<IActionResult> PatchStatusTarefa(int id, TarefasDto.UpdateStatusTarefaDto tarefaDto)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var tarefaExistente = await _context.Tarefas.FindAsync(id);

            if (tarefaExistente == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada." });
            }

            if (tarefaExistente.IdUsuario != idUsuarioLogado && idUsuarioLogado != 1)
            {
                return Forbid();
            }

            tarefaExistente.StatusConclusao = tarefaDto.StatusConclusao;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/Tarefas/categoria/5
        [HttpPatch("categoria/{id}")]
        public async Task<IActionResult> PatchCategoriaTarefa(int id, TarefasDto.UpdateCategoriaTarefaDto tarefaDto)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var tarefaExistente = await _context.Tarefas.FindAsync(id);

            if (tarefaExistente == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada." });
            }

            if (tarefaExistente.IdUsuario != idUsuarioLogado && idUsuarioLogado != 1)
            {
                return Forbid();
            }

            tarefaExistente.Categoria = string.IsNullOrEmpty(tarefaDto.Categoria) ? "Geral" : tarefaDto.Categoria.Trim().ToLower();
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Tarefas
        [HttpPost]
        public async Task<ActionResult<Tarefa>> PostTarefa(TarefasDto.CreateTarefaDto tarefaDto)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (_context.Tarefas == null)
            {
                return Problem("Entity set 'DatabaseRiscoErabiscoContext.Tarefas' is null.");
            }

            Tarefa novaTarefa = new Tarefa()
            {
                Categoria = string.IsNullOrEmpty(tarefaDto.Categoria) ? "Geral" : tarefaDto.Categoria.Trim().ToLower(),
                IdUsuario = idUsuarioLogado,
                TextoTarefa = tarefaDto.TextoTarefa,
                StatusConclusao = false,
                DataCriacao = DateTime.Now
            };

            _context.Tarefas.Add(novaTarefa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTarefa), new { id = novaTarefa.IdTarefa }, novaTarefa);
        }

        // DELETE: api/Tarefas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTarefa(int id)
        {
            int idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (_context.Tarefas == null)
            {
                return NotFound();
            }

            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null)
            {
                return NotFound(new { mensagem = "Tarefa não encontrada." });
            }

            if (tarefa.IdUsuario != idUsuarioLogado && idUsuarioLogado != 1)
            {
                return Forbid();
            }

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TarefaExists(int id)
        {
            return (_context.Tarefas?.Any(e => e.IdTarefa == id)).GetValueOrDefault();
        }
    }
}