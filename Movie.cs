namespace TechnoCinema.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int DurationSeconds { get; set; }
        public List<string> Genres { get; set; }
        public string AgeRating { get; set; }
        public string Language { get; set; }            
        public List<string> Subtitles { get; set; }       
        public double Rating { get; set; }                
    }
}
