using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class TrenerClanRepository : ITrenerClanRepository
    {
        public bool Add(int idTrener, int idClan)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO TRENER_CLAN(ID_Trainer, ID_Clana) VALUES(@ID_Trainer, @ID_Clana)";

                cmd.Parameters.AddWithValue("@ID_Trainer", idTrener);
                cmd.Parameters.AddWithValue("@ID_Clana", idClan);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int idTrener, int idClan)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM TRENER_CLAN WHERE ID_Trainer=@ID_Trainer AND ID_Clana=@ID_Clana";

                cmd.Parameters.AddWithValue("@ID_Trainer", idTrener);
                cmd.Parameters.AddWithValue("@ID_Clana", idClan);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Trener> GetTreneriByIdClana(int idClana)
        {
            List<Trener> list = new List<Trener>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"SELECT t.* FROM TRENER t 
                                   INNER JOIN TRENER_CLAN tc ON t.ID_Trainer = tc.ID_Trainer 
                                   WHERE tc.ID_Clana=@idClana";
                cmd.Parameters.AddWithValue("@idClana", idClana);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Trener trener = new Trener
                    {
                        ID_Trainer = reader.GetInt32(0),
                        Ime_Prezime = reader.GetString(1),
                        Specijalizacija = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Telefon = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Email = reader.IsDBNull(4) ? null : reader.GetString(4)
                    };
                    list.Add(trener);
                }
                return list;
            }
        }

        public List<Clan> GetClanoviByIdTrenera(int idTrenera)
        {
            List<Clan> list = new List<Clan>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"SELECT c.* FROM CLAN c 
                                   INNER JOIN TRENER_CLAN tc ON c.ID_Clana = tc.ID_Clana 
                                   WHERE tc.ID_Trainer=@idTrenera";
                cmd.Parameters.AddWithValue("@idTrenera", idTrenera);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Clan clan = new Clan
                    {
                        ID_Clana = reader.GetInt32(0),
                        Ime = reader.GetString(1),
                        Prezime = reader.GetString(2),
                        Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Telefon = reader.IsDBNull(4) ? null : reader.GetString(4),
                        Datum_rodjenja = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                        Adresa = reader.IsDBNull(6) ? null : reader.GetString(6)
                    };
                    list.Add(clan);
                }
                return list;
            }
        }

        public bool Exists(int idTrener, int idClan)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT COUNT(*) FROM TRENER_CLAN WHERE ID_Trainer=@ID_Trainer AND ID_Clana=@ID_Clana";

                cmd.Parameters.AddWithValue("@ID_Trainer", idTrener);
                cmd.Parameters.AddWithValue("@ID_Clana", idClan);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
}