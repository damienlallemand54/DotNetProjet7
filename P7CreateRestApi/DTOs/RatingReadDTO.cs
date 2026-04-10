namespace P7CreateRestApi.DTOs
{
    public class RatingReadDTO
    {
        public int Id { get; set; }
        public string? MoodysRating { get; set; }
        public string? SandPRating { get; set; }
        public string? FitchRating { get; set; }
        public byte? OrderNumber { get; set; }
    }
}