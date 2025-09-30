using Microsoft.Data.SqlClient;

namespace TournoiEchecs.DAL.Reopsitories
{
    public class UserRepository : BaseRepository<Object, int>
    {
        protected override string TableName => "User_";

        protected override string ColumnIdName => "Id";

        public override object Map(SqlDataReader reader)
        {
            return null;
        }
    }
}
