namespace TheatricalPlayersRefactoringKata.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual ICollection<Plays>? Plays { get; set; }

    }
}
