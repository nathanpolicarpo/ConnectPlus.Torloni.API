using Microsoft.AspNetCore.Mvc;
using ConnectPlus.DTO;
using ConnectPlus.Interfaces;
using ConnectPlus.Models;

namespace ConnectPlus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly IContatoRepository _repo;

        public ContatoController(IContatoRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Listar() => Ok(_repo.Listar());

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var contato = _repo.BuscarPorId(id);
            if (contato == null) return NotFound();

            return Ok(contato);
        }

        [HttpPost]
        public IActionResult Cadastrar(ContatoDTO dto)
        {
            Contato contato = new Contato
            {
                Nome = dto.Nome,
                FormaContato = dto.FormaContato,
                TipoContatoId = dto.TipoContatoId
            };

            _repo.Cadastrar(contato);
            return Created("", contato);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, ContatoDTO dto)
        {
            var contatoBuscado = _repo.BuscarPorId(id);
            if (contatoBuscado == null) return NotFound();

            Contato contato = new Contato
            {
                Nome = dto.Nome,
                FormaContato = dto.FormaContato,
                TipoContatoId = dto.TipoContatoId
            };

            _repo.Atualizar(id, contato);
            return Ok(contato);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var contato = _repo.BuscarPorId(id);
            if (contato == null) return NotFound();

            _repo.Deletar(id);
            return NoContent();
        }
    }
}