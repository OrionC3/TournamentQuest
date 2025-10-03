using Microsoft.Data.SqlClient;
using System.Formats.Asn1;
using System.Security.Cryptography;
using System.Text;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.DAL.Reopsitories
{
    public class TournamentRepository : BaseRepository<Tournament, int>
    {
        protected override string TableName => "Tournament";

        protected override string ColumnIdName => "Id";

        public Tournament? GetOneByIdWithCategories(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"SELECT t.Id, t.[Name], t.[Location],t.Registered_Number,t.Min_Players,t.Max_Players,t.Min_Elo,
                                        t.Max_Elo,t.[Status],t.current_Round,t.Women_Only,
                                        t.Registration_End_Date,t.Created_Date,t.Update_Date, c.Id as CId, c.Category as CategoryName
                                        FROM Tournament t
                                        JOIN Tournament_Category tc ON t.Id = tc.Tournament_Id
                                        JOIN Category c ON tc.Category_Id = c.Id
                                        WHERE t.Id = @id
                                        ";

                command.Parameters.AddWithValue("@Id", id);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    Tournament t = null;
                    List<Category> categories = [];


                    while (reader.Read())
                    {
                        t = Map(reader);
                        categories.Add(MapCategory(reader));
                    }
                    if (t is not null)
                    {
                        t.Categories = categories;
                    }
                    return t;
                }
            }
        }

        public override void DeleteById(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"DELETE 
                                        FROM Tournament_User
                                        WHERE Tournament_Id = @Id;";
                command.CommandText += @$"DELETE 
                                        FROM Tournament_Category
                                        WHERE Tournament_Id = @Id;";
                command.CommandText += @$"DELETE 
                                        FROM Round_Encounter
                                        WHERE Tournament_Id = @Id;";
                command.CommandText += @$"DELETE 
                                        FROM {TableName}
                                        WHERE {ColumnIdName} = @Id;";

                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                command.ExecuteNonQuery();

                connection.Close();
            }
        }

        public void AddWithCategories(Tournament t)
        {
            using (SqlConnection connection = new(_connectionString))
            using (SqlCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @$"INSERT INTO {TableName} 
                (NAME, LOCATION, REGISTERED_NUMBER, MIN_PLAYERS, MAX_PLAYERS, MIN_ELO, MAX_ELO, STATUS, CURRENT_ROUND, WOMEN_ONLY, REGISTRATION_END_DATE, CREATED_DATE, UPDATE_DATE)
                VALUES(@name,@location,@registeredNumber, @minPlayers, @maxPlayers, @minElo, @maxElo, @status, @currentRound, @womenOnly, @registrationEndDate, @createdDate, @updateDate);";

                cmd.Parameters.AddWithValue("@name", t.Name);
                cmd.Parameters.AddWithValue("@location", t.Location);
                cmd.Parameters.AddWithValue("@registeredNumber", t.RegisteredNumber);
                cmd.Parameters.AddWithValue("@minPlayers", t.MinPlayers);
                cmd.Parameters.AddWithValue("@maxPlayers", t.MaxPlayers);
                cmd.Parameters.AddWithValue("@minElo", t.MinElo is null ? DBNull.Value : t.MinElo);
                cmd.Parameters.AddWithValue("@maxElo", t.MaxElo is null ? DBNull.Value : t.MaxElo);
                cmd.Parameters.AddWithValue("@status", t.Status.ToString());
                cmd.Parameters.AddWithValue("@currentRound", t.CurrentRound);
                cmd.Parameters.AddWithValue("@womenOnly", t.WomenOnly);
                cmd.Parameters.AddWithValue("@registrationEndDate", t.RegistrationEndDate);
                cmd.Parameters.AddWithValue("@createdDate", t.CreatedDate);
                cmd.Parameters.AddWithValue("@updateDate", t.UpdateDate);

                cmd.CommandText += "SELECT SCOPE_IDENTITY();";

                connection.Open();
                t.Id = Convert.ToInt32(cmd.ExecuteScalar());






                cmd.Parameters.Clear();
                cmd.CommandText = @"INSERT INTO Tournament_Category (Tournament_Id, Category_Id) VALUES";
                int i = 0;
                foreach (Category c in t.Categories)
                {
                    cmd.CommandText += $"(@tid{i}, @cid{i}),";
                    cmd.Parameters.AddWithValue($"@tid{i}", t.Id);
                    cmd.Parameters.AddWithValue($"@cid{i}", c.Id);

                    i++;
                }
                cmd.CommandText = cmd.CommandText.Remove(cmd.CommandText.Length - 1);
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }
        public void Update(Tournament t)
        {
            using (SqlConnection connection = new(_connectionString))
            using (SqlCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @$"UPDATE {TableName}
                                    SET
                                        NAME = @name,
                                        LOCATION = @location,
                                        REGISTERED_NUMBER = @registeredNumber,
                                        MIN_PLAYERS = @minPlayers,
                                        MAX_PLAYERS = @maxPlayers,
                                        MIN_ELO = @minElo,
                                        MAX_ELO = @maxElo,
                                        STATUS = @status,
                                        CURRENT_ROUND = @currentRound,
                                        WOMEN_ONLY = @womenOnly,
                                        REGISTRATION_END_DATE = @registrationEndDate,
                                        CREATED_DATE = @createdDate,
                                        UPDATE_DATE = @updateDate
                                        WHERE ID = @id;";

                cmd.Parameters.AddWithValue("@id", t.Id);
                cmd.Parameters.AddWithValue("@name", t.Name);
                cmd.Parameters.AddWithValue("@location", t.Location);
                cmd.Parameters.AddWithValue("@registeredNumber", t.RegisteredNumber);
                cmd.Parameters.AddWithValue("@minPlayers", t.MinPlayers);
                cmd.Parameters.AddWithValue("@maxPlayers", t.MaxPlayers);
                cmd.Parameters.AddWithValue("@minElo", t.MinElo == null ? DBNull.Value : t.MinElo);
                cmd.Parameters.AddWithValue("@maxElo", t.MaxElo == null ? DBNull.Value : t.MaxElo);
                cmd.Parameters.AddWithValue("@status", t.Status.ToString());
                cmd.Parameters.AddWithValue("@currentRound", t.CurrentRound);
                cmd.Parameters.AddWithValue("@womenOnly", t.WomenOnly);
                cmd.Parameters.AddWithValue("@RegistrationEndDate", t.RegistrationEndDate);
                cmd.Parameters.AddWithValue("@createdDate", t.CreatedDate);
                cmd.Parameters.AddWithValue("@updateDate", t.UpdateDate);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public bool IsUserRegistered(int tournamentId, int userId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = $@"SELECT
                                        cast(CASE WHEN EXISTS (
                                        SELECT 1 FROM Tournament_User WHERE User_Id = @uid AND Tournament_Id = @tid)
                                        THEN 1
                                        ELSE 0
                                        END as BIT) AS isExisting;";
                command.Parameters.AddWithValue("@uid", userId);
                command.Parameters.AddWithValue("@tid", tournamentId);

                connection.Open();

                return (bool)command.ExecuteScalar();
            }
        }

        public override Tournament Map(SqlDataReader reader)
        {
            return new Tournament()
            {
                Id = (int)reader["Id"],
                Name = (string)reader["Name"],
                Location = (string)reader["Location"],
                RegisteredNumber = (int)reader["Registered_Number"],
                MinPlayers = (int)reader["Min_Players"],
                MaxPlayers = (int)reader["Max_Players"],
                MinElo = reader["Min_Elo"] == DBNull.Value ? null : (int)reader["Min_Elo"],
                MaxElo = reader["Max_Elo"] == DBNull.Value ? null : (int)reader["Max_Elo"],
                Status = Enum.Parse<StatusEnum>(reader["Status"].ToString()!),
                CurrentRound = (int)reader["Current_Round"],
                WomenOnly = (bool)reader["Women_Only"],
                RegistrationEndDate = (DateTime)reader["Registration_End_date"],
                CreatedDate = (DateTime)reader["Created_Date"],
                UpdateDate = (DateTime)reader["Update_Date"],
            };
        }

        public Category MapCategory(SqlDataReader reader)
        {
            return new Category()
            {
                Id = (int)reader["CId"],
                CategoryName = (string)reader["CategoryName"],
            };
        }

        public void RegisterUser(int tournamentId, int userId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"INSERT INTO Tournament_User 
                                        (Tournament_Id, User_Id)
                                        VALUES(@tid,@uid);";

                command.Parameters.AddWithValue("@tid", tournamentId);
                command.Parameters.AddWithValue("@uid", userId);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void UnregisterUser(int userId, int tournamentId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"DELETE FROM Tournament_User 
                                        WHERE Tournament_Id = @tid AND User_Id = @uid;";

                command.Parameters.AddWithValue("@tid", tournamentId);
                command.Parameters.AddWithValue("@uid", userId);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        public List<User> GetTournamentUsers(int tournamentId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"SELECT * FROM Tournament_User 
                                        JOIN User_ on User_.Id = Tournament_User.User_Id 
                                        WHERE Tournament_Id = @id
                                        ";

                command.Parameters.AddWithValue("@Id", tournamentId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    List<User> users = [];
                    while (reader.Read())
                    {
                        users.Add(new User()
                        {
                            Id = (int)reader["ID"],
                            Pseudo = (string)reader["PSEUDO"],
                            Email = (string)reader["EMAIL"],
                            Password = (string)reader["PASSWORD"],
                            BirthDate = (DateTime)reader["BIRTH_DATE"],
                            Gender = Enum.Parse<Gender>((string)reader["GENDER"]),
                            Elo = (int)reader["ELO"],
                            Role = Enum.Parse<UserRole>((string)reader["Role"]),

                        });
                    }
                    return users;
                }
            }
        }

        public void AddTournamentRounds(List<TournamentEncounter> tournamentRounds)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = $@"INSERT INTO Round_Encounter
                                        (Tournament_Id, Round, User1_Id, User2_Id, Winner)
                                        VALUES";
                int i = 0;
                foreach (var tr in tournamentRounds)
                {
                    command.CommandText += $"(@tid{i},@round{i},@u1{i},@u2{i},@winner{i}),";
                    command.Parameters.AddWithValue($"@tid{i}", tr.Tournament_Id);
                    command.Parameters.AddWithValue($"@round{i}", tr.Round);
                    command.Parameters.AddWithValue($"@u1{i}", tr.User1Id);
                    command.Parameters.AddWithValue($"@u2{i}", tr.User2Id);
                    command.Parameters.AddWithValue($"@winner{i}", tr.Winner is null ? DBNull.Value : tr.Winner);

                    i++;
                }
                command.CommandText = command.CommandText.Remove(command.CommandText.Length - 1);

                connection.Open();

                command.ExecuteNonQuery();

                connection.Close();
            }
        }

        public List<TournamentEncounter> GetOneRoundEncounters(int tournamentId, int round )
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"SELECT * FROM Round_Encounter 
                                        WHERE Tournament_Id = @id            
                                        AND Round = @round";
                    
                command.Parameters.AddWithValue("@round", round); 
                command.Parameters.AddWithValue("@Id", tournamentId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    List<TournamentEncounter> rounds = [];
                    while (reader.Read())
                    {
                        rounds.Add(new TournamentEncounter()
                        {
                            Id = (int)reader["ID"],
                            Tournament_Id = (int)reader["Tournament_Id"],
                            User1Id = (int)reader["User1_Id"],
                            User2Id = (int)reader["User2_Id"],
                            Round = (int)reader["Round"],
                            Winner = reader["Winner"] == DBNull.Value ? null : (byte)reader["Winner"],

                        });
                    }
                    return rounds;
                }
            }
        }


        public void EditEncounterResult(int id, byte? winner)
        {
            using (SqlConnection connection = new(_connectionString))
            using (SqlCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @$"UPDATE Round_Encounter
                                    SET
                                        Winner = @winner                                        
                                        WHERE Id = @id ";

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@winner", winner is null ? DBNull.Value : winner);
                

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public List<TournamentEncounter> GetTournamentEncounters(int tournamentId, int? currentRound = null)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = @$"SELECT * FROM Round_Encounter 
                                        WHERE Tournament_Id = @id";
                if(currentRound is not null)
                {
                    command.CommandText += " AND Round <= @currentRound";
                    command.Parameters.AddWithValue("@currentRound", currentRound);
                }

                command.Parameters.AddWithValue("@Id", tournamentId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    List<TournamentEncounter> rounds = [];
                    while (reader.Read())
                    {
                        rounds.Add(new TournamentEncounter()
                        {
                            Id = (int)reader["ID"],
                            Tournament_Id = (int)reader["Tournament_Id"],
                            User1Id = (int)reader["User1_Id"],
                            User2Id = (int)reader["User2_Id"],
                            Round = (int)reader["Round"],
                            Winner = reader["Winner"] == DBNull.Value ? null : (byte)reader["Winner"],

                        });
                    }
                    return rounds;
                }
            }
        }
    }
}

