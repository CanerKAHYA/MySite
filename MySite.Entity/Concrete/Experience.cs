using MySite.Entity.Abstract;

namespace MySite.Entity.Concrete
{
    // İş / eğitim geçmişi. EndDate boşsa "Devam ediyor" demektir.
    public class Experience : BaseEntity
    {
        public string Company { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
