namespace Travel.Domain.Entities
{
    public class Package
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public decimal Rate { get; set; }
        public string? Duration { get; set; }
        public string? Highlights { get; set; }
        public string? DepartureDates { get; set; }
        public string? Inclusion { get; set; }
        public string? Exclusion { get; set; }
        public string? Itinerary { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
