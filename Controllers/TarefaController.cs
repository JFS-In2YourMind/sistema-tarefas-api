using Microsoft.AspNetCore.Mvc;
using sistema_tarefas_api.Context;
using sistema_tarefas_api.Models;

namespace sistema_tarefas_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TarefaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/tarefa
        [HttpGet]
        public ActionResult<IEnumerable<Tarefa>> Get()
        {
            return Ok(_context.Tarefas.ToList());
        }

        // GET: api/tarefa/{id}
        [HttpGet("{id}")]
        public ActionResult<Tarefa> Get(int id)
        {
            var tarefa = _context.Tarefas.Find(id);
            if (tarefa == null)
                return NotFound();

            return Ok(tarefa);
        }

        // POST: api/tarefa
        [HttpPost]
        public ActionResult<Tarefa> Post(Tarefa tarefa)
        {
            _context.Tarefas.Add(tarefa);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = tarefa.Id }, tarefa);
        }

        // PUT: api/tarefa/{id}
        [HttpPut("{id}")]
        public ActionResult Put(int id, Tarefa tarefa)
        {
            var tarefaBanco = _context.Tarefas.Find(id);
            if (tarefaBanco == null)
                return NotFound();

            tarefaBanco.Titulo = tarefa.Titulo;
            tarefaBanco.Descricao = tarefa.Descricao;
            tarefaBanco.Data = tarefa.Data;
            tarefaBanco.Status = tarefa.Status;

            _context.Tarefas.Update(tarefaBanco);
            _context.SaveChanges();
            return NoContent();
        }

        // DELETE: api/tarefa/{id}
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var tarefaBanco = _context.Tarefas.Find(id);
            if (tarefaBanco == null)
                return NotFound();

            _context.Tarefas.Remove(tarefaBanco);
            _context.SaveChanges();
            return NoContent();
        }
    }
}

