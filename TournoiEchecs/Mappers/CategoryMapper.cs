using TournoiEchecs.DL.Entities;
using TournoiEchecs.Models.Tournaments;

namespace TournoiEchecs.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryDto ToCategoryDto(this Category c)
        {
            return new CategoryDto()
            {
                Id = c.Id,
                CategoryName = c.CategoryName,
            };
        }

        public static Category ToCategory(this CategoryDto c)
        {
            return new Category()
            {
                Id = c.Id,
                CategoryName = c.CategoryName,
            };
        }
    }
}
