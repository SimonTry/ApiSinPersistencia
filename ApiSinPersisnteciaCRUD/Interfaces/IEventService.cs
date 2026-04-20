using ApiSinPersisnteciaCRUD.Models;

namespace ApiSinPersisnteciaCRUD.Interfaces
{
    public interface IEventService
    {

        List<Events> GetAll();
        Events GetById(int id);

        Events Create(Events newEvent);
    }
}
