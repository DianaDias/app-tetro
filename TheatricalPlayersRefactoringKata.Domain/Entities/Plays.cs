namespace TheatricalPlayersRefactoringKata.Domain.Entities
{
    public class Plays : BaseEntity
    {
        public string PlayName { get; set; }
        public int Lines { get; set; }
        public int GenderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual Gender? Gender { get; set; }
        public virtual Customer? Customer { get; set; }
    }
}
