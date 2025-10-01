namespace TournoiEchecs.Models.Tournaments
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public bool IsSelected { get; set; } = false;
    }
}
