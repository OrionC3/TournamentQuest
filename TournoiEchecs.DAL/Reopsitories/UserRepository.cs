using Microsoft.Data.SqlClient;
using System.Formats.Asn1;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.DAL.Reopsitories
{
    public class UserRepository : BaseRepository<User, int>
    {
        protected override string TableName => "User_";

        protected override string ColumnIdName => "Id";

        public override User Map(SqlDataReader reader)
        {
            return new User()
            {
                Id = (int)reader["ID"],
                Pseudo = (string)reader["PSEUDO"],
                Email = (string)reader["EMAIL"],
                Password = (string)reader["PASSWORD"],
                BirthDate = (DateTime)reader["BIRTH_DATE"],
                Gender = Enum.Parse<Gender>((string)reader["GENDER"]),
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
                                        (PSEUDO, EMAIL, PASSWORD, BIRTH_DATE, GENDER, ELO, ROLE)
                                        VALUES(@pseudo,@email,@password,@birth_date,@gender,@elo,@role)";

                command.Parameters.AddWithValue("@pseudo", u.Pseudo);
                command.Parameters.AddWithValue("@email", u.Email);
                command.Parameters.AddWithValue("@password", u.Password);
                command.Parameters.AddWithValue("@birth_date", u.BirthDate);
                command.Parameters.AddWithValue("@gender", u.Gender.ToString());
                command.Parameters.AddWithValue("@elo", u.Elo);
                command.Parameters.AddWithValue("@role", u.Role.ToString());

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
                                        GENDER = @gender
                                        ELO = @elo
                                        ROLE = @role";

                command.Parameters.AddWithValue("@id", u.Id);
                command.Parameters.AddWithValue("@pseudo", u.Pseudo);
                command.Parameters.AddWithValue("@email", u.Email);
                command.Parameters.AddWithValue("@password", u.Password);
                command.Parameters.AddWithValue("@birth_date", u.BirthDate);
                command.Parameters.AddWithValue("@gender", u.Gender.ToString());
                command.Parameters.AddWithValue("@elo", u.Elo);
                command.Parameters.AddWithValue("@role", u.Role.ToString());

                connection.Open();

                command.ExecuteNonQuery();

                connection.Close();
            }
        }
        public bool ExistByPseudo(string p)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = $@"SELECT
                                        cast(CASE WHEN EXISTS (
                                        SELECT 1 FROM {TableName} WHERE PSEUDO = @pseudo)
                                        THEN 1
                                        ELSE 0
                                        END as BIT) AS isExisting;";
                command.Parameters.AddWithValue("@pseudo", p);

                connection.Open();

                return (bool)command.ExecuteScalar();
            }
        }
        public bool ExistByEmail(string e)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = $@"SELECT
                                        cast(CASE WHEN EXISTS (
                                        SELECT 1 FROM {TableName} WHERE EMAIL = @email)
                                        THEN 1
                                        ELSE 0
                                        END as BIT) AS isExisting;";
                command.Parameters.AddWithValue("@email", e);

                connection.Open();

                return (bool)command.ExecuteScalar();
            }
        }

        public User? GetByLogin(string login)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"SELECT * 
                                        FROM {TableName}
                                        WHERE EMAIL = @Login OR PSEUDO = @Login";
                                        

                command.Parameters.AddWithValue("@Login", login);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    User user = null;

                    if (reader.Read())
                    {
                        user = Map(reader);
                    }
                    return user;
                }
            }
        }
    }
}
