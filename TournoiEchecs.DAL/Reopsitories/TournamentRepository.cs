using Microsoft.Data.SqlClient;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.DAL.Reopsitories
{
    public class TournamentRepository : BaseRepository<Tournament, int>
    {
        protected override string TableName => "Tournament";

        protected override string ColumnIdName => "Id";
        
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
                Console.WriteLine(cmd.CommandText);
                cmd.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void Update(Tournament t)
        {
            using (SqlConnection connection = new(_connectionString))
            using (SqlCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @$"INSERT INTO {TableName}
                                    SET
                                        NAME = @name,
                                        LOCATION, @location,
                                        REGISTERED_NUMBER = @registeredNumber,
                                        MIN_PLAYERS = @minPlayers,
                                        MAX_PLAYERS = @maxPlayers,
                                        MIN_ELO = @minElo,
                                        MAX_ELO = @maxElo,
                                        STATUS = @status,
                                        CURRENT_ROUND = @currentRound,
                                        WOMEN_ONLY = @womenOnly,
                                        REGISTRATION_END_DATE = @registrationEndDate.
                                        CREATED_DATE = @createdDate,
                                        UPDATE_DATE = @updateDate
                                    WHERE ID = @id;";

                cmd.Parameters.AddWithValue("@id", t.Id);
                cmd.Parameters.AddWithValue("@name", t.Name);
                cmd.Parameters.AddWithValue("@location", t.Location);
                cmd.Parameters.AddWithValue("@registeredNumber", t.RegisteredNumber);
                cmd.Parameters.AddWithValue("@minPlayers", t.MinPlayers);
                cmd.Parameters.AddWithValue("@maxPlayers", t.MaxPlayers);
                cmd.Parameters.AddWithValue("@minElo", t.MinElo);
                cmd.Parameters.AddWithValue("@maxElo", t.MaxElo);
                cmd.Parameters.AddWithValue("@status", t.Status);
                cmd.Parameters.AddWithValue("@currentRound", t.CurrentRound);
                cmd.Parameters.AddWithValue("@womenOnly", t.WomenOnly);
                cmd.Parameters.AddWithValue("@registrationEndDate", t.RegistrationEndDate);
                cmd.Parameters.AddWithValue("@createdDate", t.CreatedDate);
                cmd.Parameters.AddWithValue("@updateDate", t.UpdateDate);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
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
                MinElo = (int)reader["Min_Elo"],
                MaxElo = (int)reader["Max_Elo"],
                Status = Enum.Parse<StatusEnum>(reader["Status"].ToString()!),
                CurrentRound = (int)reader["Current_Round"],
                WomenOnly = (bool)reader["Women_Only"],
                RegistrationEndDate = (DateTime)reader["Registration_End_date"],
                CreatedDate = (DateTime)reader["Created_Date"],
                UpdateDate = (DateTime)reader["Update_Date"],
            };
        }
    }
}
