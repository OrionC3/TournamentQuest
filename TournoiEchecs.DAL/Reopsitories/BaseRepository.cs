using Microsoft.Data.SqlClient;

namespace TournoiEchecs.DAL.Reopsitories
{
    public abstract class BaseRepository<Tclass, Tid> where Tclass : class
    {
        protected readonly string _connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TournoiEchecs;Trusted_Connection=True;";

        protected abstract string TableName { get; }
        protected abstract string ColumnIdName { get; }

        public List<Tclass> GetAll()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"SELECT * 
                                        FROM {TableName}";

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    List<Tclass> items = [];

                    while (reader.Read())
                    {
                        items.Add(Map(reader));
                    }
                    return items;
                }
            }
        }

        public Tclass GetOneById(int id) //         public Tclass GetOneById(Tid id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"SELECT * 
                                        FROM {TableName}
                                        WHERE {ColumnIdName} = @Id";

                command.Parameters.AddWithValue("@Id", id);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    Tclass item = null;

                    if (reader.Read())
                    {
                        item = Map(reader);
                    }
                    return item;
                }
            }
        }

        public void DeleteById(Tid id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"DELETE 
                                        FROM {TableName}
                                        WHERE {ColumnIdName} = @Id";

                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                command.ExecuteNonQuery();

                connection.Close();
            }
        }

        public bool ExistsById(Tid id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = $@"SELECT
                                         cast(CASE WHEN EXISTS (
                                            SELECT 1 FROM {TableName} WHERE {ColumnIdName} = @id)
                                           THEN 1
                                           ELSE 0
                                         END as BIT) AS isExisting;";
                command.Parameters.AddWithValue("@id", id);

                connection.Open();

                return(bool)command.ExecuteScalar();
            }
        }
        public abstract Tclass Map(SqlDataReader reader);
    }
}
