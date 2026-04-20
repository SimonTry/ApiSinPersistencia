using ApiSinPersisnteciaCRUD.Interfaces;
using ApiSinPersisnteciaCRUD.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiSinPersisnteciaCRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : Controller
    {
        private static List<Events> _events = new List<Events>();
        private readonly IEventService _eventoService;

        public EventsController(IEventService eventoService)
        {
            _eventoService = eventoService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_eventoService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id) => Ok(_eventoService.GetById(id));

        [HttpPost]
        public IActionResult Create([FromBody] Events newEvent)
        {
            var objEventCreated = _eventoService.Create(newEvent);
            return CreatedAtAction(nameof(GetById), new { id = objEventCreated.idEvento }, objEventCreated);
        }

        [HttpPut("{id}")]
        public IActionResult Edit(int id, [FromBody] Events editEvent)
        {
            var eventoExiste = _events.FirstOrDefault(e => e.idEvento == id);
            if (eventoExiste == null) return NotFound();

            eventoExiste.nombreEvento = editEvent.nombreEvento;
            eventoExiste.fechaEvento = editEvent.fechaEvento;

            return NoContent();
        }

        [HttpPatch("{id}/suavemente")]
        public IActionResult SoftDelete(int id)
        {
            var eventoExiste = _events.FirstOrDefault(e => e.idEvento == id);
            if (eventoExiste == null) return NotFound();

            eventoExiste.estado = eventoExiste.estado == 1 ? 0 : 1;

            return Ok($"Se cambio el estado del evento con id {id} a {eventoExiste.estado}");
        }
    }
}
