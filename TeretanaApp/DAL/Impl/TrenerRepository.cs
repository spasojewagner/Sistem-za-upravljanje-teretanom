using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class TrenerRepository : ITrenerRepository
    {
        public bool Add(Trener item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO TRENER(Ime_Prezime, Specijalizacija, Telefon, Email) VALUES(@Ime_Prezime, @Specijalizacija, @Telefon, @Email)";

                cmd.Parameters.AddWithValue("@Ime_Prezime", item.Ime_Prezime);
                cmd.Parameters.AddWithValue("@Specijalizacija", (object)item.Specijalizacija ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefon", (object)item.Telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)item.Email ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM TRENER WHERE ID_Trainer=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Trener Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM TRENER WHERE ID_Trainer=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Trener trener = new Trener
                    {
                        ID_Trainer = reader.GetInt32(0),
                        Ime_Prezime = reader.GetString(1),
                        Specijalizacija = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Telefon = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Email = reader.IsDBNull(4) ? null : reader.GetString(4)
                    };
                    return trener;
                }
                return new Trener();
            }
        }

        public List<Trener> GetAll()
        {
            List<Trener> list = new List<Trener>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM TRENER";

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

        public bool Update(Trener item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "UPDATE TRENER SET Ime_Prezime=@Ime_Prezime, Specijalizacija=@Specijalizacija, Telefon=@Telefon, Email=@Email WHERE ID_Trainer=@ID_Trainer";

                cmd.Parameters.AddWithValue("@Ime_Prezime", item.Ime_Prezime);
                cmd.Parameters.AddWithValue("@Specijalizacija", (object)item.Specijalizacija ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefon", (object)item.Telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)item.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_Trainer", item.ID_Trainer);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Trener> GetTreneriBySpecijalizacija(string specijalizacija)
        {
            List<Trener> list = new List<Trener>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM TRENER WHERE Specijalizacija=@spec";
                cmd.Parameters.AddWithValue("@spec", specijalizacija);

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

        public Trener GetByEmail(string email)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM TRENER WHERE Email=@email";
                cmd.Parameters.AddWithValue("@email", email);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Trener trener = new Trener
                    {
                        ID_Trainer = reader.GetInt32(0),
                        Ime_Prezime = reader.GetString(1),
                        Specijalizacija = reader.IsDBNull(2) ? null : reader.GetString(2),
                        Telefon = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Email = reader.IsDBNull(4) ? null : reader.GetString(4)
                    };
                    return trener;
                }
                return new Trener();
            }
        }
    }
}