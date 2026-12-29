namespace DharmaPatro.Models
{
    /// <summary>
    /// Join entity mapping a Pandit to a ReligiousService they offer, with a price.
    /// </summary>
    public class PanditReligiousService
    {
        public int Id { get; set; }
        public int PanditId { get; set; }
        public Pandit? Pandit { get; set; }

        public int ReligiousServiceId { get; set; }
        public ReligiousService? ReligiousService { get; set; }

        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
