namespace MoviesApp.Models
{
    public class Director
    {
        public int Id { get; set; }
        public string DirectorName { get; set; }

        // A connection to movies
        public virtual ICollection<Movies> MoviesList { get; set; } = new List<Movies>();
    }
}
