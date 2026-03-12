namespace MoviesApp.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string ActorName { get; set; }
        
        // A connection to movie
        public virtual ICollection<Movies> MoviesList { get; set; } = new List<Movies>();
    }
}
