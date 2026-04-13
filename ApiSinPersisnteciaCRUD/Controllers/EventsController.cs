using ApiSinPersisnteciaCRUD.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiSinPersisnteciaCRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : Controller
    {
        private static List<Events> _events = new List<Events>
        {
            new Events{idEvento = 1,
                nombreEvento ="Primera Entrega Backend",
                fechaEvento="2026-03-12",
                estado = 1},
            new Events{idEvento = 2,
                nombreEvento ="Hacer Debugging en .NEt",
                fechaEvento="2026-03-12",
                estado = 1}
        };
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var ListadoEventos = _events.
                Where(e => e.estado == 1).ToList();
            return Ok(ListadoEventos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var evento = _events.FirstOrDefault(e => e.idEvento == id);
            if (evento == null) return NotFound("Paila");
            return Ok(evento);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Events newEvent)
        {

            _events.Add(newEvent);
            return Ok(newEvent);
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
