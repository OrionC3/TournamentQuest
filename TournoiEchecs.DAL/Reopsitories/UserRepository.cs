using Microsoft.Data.SqlClient;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.DAL.Reopsitories
{
    public class UserRepository : BaseRepository<Object, int>
    {
        protected override string TableName => "User_";

        protected override string ColumnIdName => "Id";

        public override object Map(SqlDataReader reader)
        {
            return new User()
            {
                Id = (int)reader["ID"],
                Pseudo = (string)reader["PSEUDO"],
                Email = (string)reader["EMAIL"],
                Password = (string)reader["PASSWORD"],
                BirthDate = (DateTime)reader["BIRTH_DATE"],
                Genre = (string)reader["GENRE"],
                Elo = (int)reader["ELO"],
                Role = Enum.Parse<UserRole>((string)reader["Role"]),
            };
        }
        public void Add(User u)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = $@"INSERT INTO {TableName}
                                        (PSEUDO, EMAIL, PASSWORD, BIRTH_DATE, GENRE, ELO, ROLE)
                                        VALUES(@pseudo,@email,@password,@birth_date,@genre,@elo,@role)";

                command.Parameters.AddWithValue("@pseudo", u.Pseudo);
                command.Parameters.AddWithValue("@email", u.Email);
                command.Parameters.AddWithValue("@password", u.Password);
                command.Parameters.AddWithValue("@birth_date", u.BirthDate);
                command.Parameters.AddWithValue("@genre", u.Genre);
                command.Parameters.AddWithValue("@elo", u.Elo);
                command.Parameters.AddWithValue("@role", u.Role);

                connection.Open();

                command.ExecuteNonQuery();

                connection.Close();
            }
        }

        public void Update(User u)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = $@"UPDATE {TableName}
                                        SET
                                        PSEUDO = @pseudo
                                        EMAIL = @email
                                        PASSWORD = @password
                                        BIRTH_DATE = @birth_date
                                        GENRE = @genre
                                        ELO = @elo
                                        ROLE = @role";

                command.Parameters.AddWithValue("@id", u.Id);
                command.Parameters.AddWithValue("@pseudo", u.Pseudo);
                command.Parameters.AddWithValue("@email", u.Email);
                command.Parameters.AddWithValue("@password", u.Password);
                command.Parameters.AddWithValue("@birth_date", u.BirthDate);
                command.Parameters.AddWithValue("@genre", u.Genre);
                command.Parameters.AddWithValue("@elo", u.Elo);
                command.Parameters.AddWithValue("@role", u.Role);

                connection.Open();

                command.ExecuteNonQuery();

                connection.Close();
            }
        }
    }
}
