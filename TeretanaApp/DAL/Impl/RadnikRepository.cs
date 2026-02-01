using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class RadnikRepository : IRadnikRepository
    {
        public bool Add(Radnik item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO RADNIK(Ime, Prezime, Email, Telefon) VALUES(@Ime, @Prezime, @Email, @Telefon)";

                cmd.Parameters.AddWithValue("@Ime", item.Ime);
                cmd.Parameters.AddWithValue("@Prezime", item.Prezime);
                cmd.Parameters.AddWithValue("@Email", (object)item.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefon", (object)item.Telefon ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM RADNIK WHERE ID_Radnika=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Radnik Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM RADNIK WHERE ID_Radnika=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Radnik radnik = new Radnik
                    {
                        ID_Radnika = reader.GetInt32(0),
                        Ime = reader.GetString(1),
                        Prezime = reader.GetString(2),
                        Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Telefon = reader.IsDBNull(4) ? null : reader.GetString(4)
                    };
                    return radnik;
                }
                return new Radnik();
            }
        }

        public List<Radnik> GetAll()
        {
            List<Radnik> list = new List<Radnik>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM RADNIK";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Radnik radnik = new Radnik
                    {
                        ID_Radnika = reader.GetInt32(0),
                        Ime = reader.GetString(1),
                        Prezime = reader.GetString(2),
                        Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Telefon = reader.IsDBNull(4) ? null : reader.GetString(4)
                    };
                    list.Add(radnik);
                }
                return list;
            }
        }

        public bool Update(Radnik item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "UPDATE RADNIK SET Ime=@Ime, Prezime=@Prezime, Email=@Email, Telefon=@Telefon WHERE ID_Radnika=@ID_Radnika";

                cmd.Parameters.AddWithValue("@Ime", item.Ime);
                cmd.Parameters.AddWithValue("@Prezime", item.Prezime);
                cmd.Parameters.AddWithValue("@Email", (object)item.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefon", (object)item.Telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_Radnika", item.ID_Radnika);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Radnik GetByEmail(string email)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM RADNIK WHERE Email=@email";
                cmd.Parameters.AddWithValue("@email", email);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Radnik radnik = new Radnik
                    {
                        ID_Radnika = reader.GetInt32(0),
                        Ime = reader.GetString(1),
                        Prezime = reader.GetString(2),
                        Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Telefon = reader.IsDBNull(4) ? null : reader.GetString(4)
                    };
                    return radnik;
                }
                return new Radnik();
            }
        }
    }
}