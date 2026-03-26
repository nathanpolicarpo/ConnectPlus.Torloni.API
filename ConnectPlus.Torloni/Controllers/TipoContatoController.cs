using Microsoft.AspNetCore.Mvc;
using ConnectPlus.DTO;
using ConnectPlus.Interfaces;
using ConnectPlus.Models;

namespace ConnectPlus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TipoContatoController : ControllerBase
    {
        private readonly ITipoContatoRepository _tipoContatoRepository;

        public TipoContatoController(ITipoContatoRepository tipoContatoRepository)
        {
            _tipoContatoRepository = tipoContatoRepository;
        }

        /// <summary>
        /// Lista todos os tipos de contato
        /// </summary>
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(_tipoContatoRepository.Listar());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Busca por ID
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var tipo = _tipoContatoRepository.BuscarPorId(id);

                if (tipo == null)
                    return NotFound();

                return Ok(tipo);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Cadastra um novo tipo de contato
        /// </summary>
        [HttpPost]
        public IActionResult Post([FromBody] TipoContatoDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Titulo))
                return BadRequest("Título é obrigatório");

            try
            {
                var novoTipo = new TipoContato
                {
                    Titulo = dto.Titulo
                };

                _tipoContatoRepository.Cadastrar(novoTipo);

                return StatusCode(201, novoTipo);
            }
            catch (Exception e)
            {
                return StatusCode(500, e.ToString());
            }
        }

        /// <summary>
        /// Atualiza um tipo de contato
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Put(int id, TipoContatoDTO dto)
        {
            try
            {
                var existente = _tipoContatoRepository.BuscarPorId(id);

                if (existente == null)
                    return NotFound();

                var atualizado = new TipoContato
                {
                    Titulo = dto.Titulo
                };

                _tipoContatoRepository.Atualizar(id, atualizado);

                return NoContent(); // mais correto que 200 aqui
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Deleta um tipo de contato
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existente = _tipoContatoRepository.BuscarPorId(id);

                if (existente == null)
                    return NotFound();

                _tipoContatoRepository.Deletar(id);

                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}