namespace TheatricalPlayersRefactoringKata.Domain.Entities
{
    public class Performance : BaseEntity
    {
        public int PlayId { get; set; }
        public int Audience { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
