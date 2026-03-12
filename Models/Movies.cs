namespace MoviesApp.Models
{
    public class Movies
    {
        public int Id { get; set; }

        public string MovieTitle { get; set; }

        // 'ActorId' and 'DirectorId' acts as primary key when we are joining two tables
        public int ActorId { get; set; }
        public int DirectorId { get; set; }

        // '?' tells that when we are submitting the form after creating it should include both actor and director
        public virtual Actor? Actor { get; set; }
        public virtual Director? Director { get; set; }
    }
}