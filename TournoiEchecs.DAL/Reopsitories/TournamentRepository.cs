using Microsoft.Data.SqlClient;

namespace TournoiEchecs.DAL.Reopsitories
{
    public class TournamentRepository : BaseRepository<Object, int>
    {
        protected override string TableName => "Tournament";

        protected override string ColumnIdName => "Id";

        public override object Map(SqlDataReader reader)
        {
            throw new NotImplementedException();
        }
    }
}
