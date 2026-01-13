namespace TheatricalPlayersRefactoringKata.Domain.Entities
{
    public class Gender : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual ICollection<Plays>? Plays { get; set; }

    }
}
