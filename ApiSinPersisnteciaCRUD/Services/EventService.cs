using ApiSinPersisnteciaCRUD.Interfaces;
using ApiSinPersisnteciaCRUD.Models;

namespace ApiSinPersisnteciaCRUD.Services
{
    public class EventService: IEventService
    {
        private static List<Events> _events = new List<Events>();

        public List<Events> GetAll() => _events.Where(e => e.estado == 1).ToList();

        public Events GetById(int id) => _events.FirstOrDefault(e => e.idEvento == id);

        public Events Create(Events newEvent)
        {
            newEvent.idEvento = _events.Any() ? _events.Max(e => e.idEvento) + 1 : 1;
            _events.Add(newEvent);
            return newEvent;
        }
    }
}
