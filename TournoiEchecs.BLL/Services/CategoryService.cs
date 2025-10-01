using TournoiEchecs.DAL.Reopsitories;
using TournoiEchecs.DL.Entities;

namespace TournoiEchecs.BLL.Services
{
    public class CategoryService
    {
        private CategoryRepository _categoryRepository;

        public CategoryService(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public List<Category> GetAll()
        {
            return _categoryRepository.GetAll();
        }
    }
}
