namespace ApiSinPersisnteciaCRUD.Models
{
    public class Events
    {
        
        public int idEvento { get; set; }
        public string nombreEvento { get; set; }
        public string fechaEvento { get; set; }
        public int estado { get; set; } = 1;
    }
}
