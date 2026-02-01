using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class ClanRepository : IClanRepository
    {
        public bool Add(Clan item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO CLAN(Ime, Prezime, Email, Telefon, Datum_rodjenja, Adresa) VALUES(@Ime, @Prezime, @Email, @Telefon, @Datum_rodjenja, @Adresa)";

                cmd.Parameters.AddWithValue("@Ime", item.Ime);
                cmd.Parameters.AddWithValue("@Prezime", item.Prezime);
                cmd.Parameters.AddWithValue("@Email", (object)item.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefon", (object)item.Telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Datum_rodjenja", (object)item.Datum_rodjenja ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Adresa", (object)item.Adresa ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM CLAN WHERE ID_Clana=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Clan Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM CLAN WHERE ID_Clana=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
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
                    return clan;
                }
                return new Clan();
            }
        }

        public List<Clan> GetAll()
        {
            List<Clan> list = new List<Clan>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM CLAN";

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

        public bool Update(Clan item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "UPDATE CLAN SET Ime=@Ime, Prezime=@Prezime, Email=@Email, Telefon=@Telefon, Datum_rodjenja=@Datum_rodjenja, Adresa=@Adresa WHERE ID_Clana=@ID_Clana";

                cmd.Parameters.AddWithValue("@Ime", item.Ime);
                cmd.Parameters.AddWithValue("@Prezime", item.Prezime);
                cmd.Parameters.AddWithValue("@Email", (object)item.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefon", (object)item.Telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Datum_rodjenja", (object)item.Datum_rodjenja ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Adresa", (object)item.Adresa ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_Clana", item.ID_Clana);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Clan GetByEmail(string email)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM CLAN WHERE Email=@email";
                cmd.Parameters.AddWithValue("@email", email);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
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
                    return clan;
                }
                return new Clan();
            }
        }

        public List<Clan> GetClanoviByDatumRodjenja(DateTime datum)
        {
            List<Clan> list = new List<Clan>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM CLAN WHERE Datum_rodjenja=@datum";
                cmd.Parameters.AddWithValue("@datum", datum);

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
    }
}