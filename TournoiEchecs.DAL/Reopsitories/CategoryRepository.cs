using Microsoft.Data.SqlClient;
using TournoiEchecs.DL.Entities;

namespace TournoiEchecs.DAL.Reopsitories
{
    public class CategoryRepository : BaseRepository<Category, int>
    {
        protected override string TableName => "Category";

        protected override string ColumnIdName => "Id";

        public override Category Map(SqlDataReader reader)
        {
            return new Category()
            {
                Id = (int)reader["ID"],
                CategoryName = (string)reader["Category"],
            };
        }
    }
}
