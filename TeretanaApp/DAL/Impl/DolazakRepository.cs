using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class DolazakRepository : IDolazakRepository
    {
        public bool Add(Dolazak item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO DOLAZAK(ID_Clana, ID_Clanarine, Datum, Vreme, QR_kod) VALUES(@ID_Clana, @ID_Clanarine, @Datum, @Vreme, @QR_kod)";

                cmd.Parameters.AddWithValue("@ID_Clana", item.ID_Clana);
                cmd.Parameters.AddWithValue("@ID_Clanarine", item.ID_Clanarine);
                cmd.Parameters.AddWithValue("@Datum", item.Datum);
                cmd.Parameters.AddWithValue("@Vreme", item.Vreme);
                cmd.Parameters.AddWithValue("@QR_kod", (object)item.QR_kod ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM DOLAZAK WHERE ID_Dolaska=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Dolazak Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM DOLAZAK WHERE ID_Dolaska=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Dolazak dolazak = new Dolazak
                    {
                        ID_Dolaska = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        ID_Clanarine = reader.GetInt32(2),
                        Datum = reader.GetDateTime(3),
                        Vreme = reader.GetTimeSpan(4),
                        QR_kod = reader.IsDBNull(5) ? null : reader.GetString(5)
                    };
                    return dolazak;
                }
                return new Dolazak();
            }
        }

        public List<Dolazak> GetAll()
        {
            List<Dolazak> list = new List<Dolazak>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM DOLAZAK";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Dolazak dolazak = new Dolazak
                    {
                        ID_Dolaska = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        ID_Clanarine = reader.GetInt32(2),
                        Datum = reader.GetDateTime(3),
                        Vreme = reader.GetTimeSpan(4),
                        QR_kod = reader.IsDBNull(5) ? null : reader.GetString(5)
                    };
                    list.Add(dolazak);
                }
                return list;
            }
        }

        public bool Update(Dolazak item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "UPDATE DOLAZAK SET ID_Clana=@ID_Clana, ID_Clanarine=@ID_Clanarine, Datum=@Datum, Vreme=@Vreme, QR_kod=@QR_kod WHERE ID_Dolaska=@ID_Dolaska";

                cmd.Parameters.AddWithValue("@ID_Clana", item.ID_Clana);
                cmd.Parameters.AddWithValue("@ID_Clanarine", item.ID_Clanarine);
                cmd.Parameters.AddWithValue("@Datum", item.Datum);
                cmd.Parameters.AddWithValue("@Vreme", item.Vreme);
                cmd.Parameters.AddWithValue("@QR_kod", (object)item.QR_kod ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_Dolaska", item.ID_Dolaska);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Dolazak> GetByIdClana(int idClana)
        {
            List<Dolazak> list = new List<Dolazak>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM DOLAZAK WHERE ID_Clana=@idClana ORDER BY Datum DESC, Vreme DESC";
                cmd.Parameters.AddWithValue("@idClana", idClana);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Dolazak dolazak = new Dolazak
                    {
                        ID_Dolaska = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        ID_Clanarine = reader.GetInt32(2),
                        Datum = reader.GetDateTime(3),
                        Vreme = reader.GetTimeSpan(4),
                        QR_kod = reader.IsDBNull(5) ? null : reader.GetString(5)
                    };
                    list.Add(dolazak);
                }
                return list;
            }
        }

        public List<Dolazak> GetByDatum(DateTime datum)
        {
            List<Dolazak> list = new List<Dolazak>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM DOLAZAK WHERE CAST(Datum AS DATE)=@datum ORDER BY Vreme";
                cmd.Parameters.AddWithValue("@datum", datum.Date);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Dolazak dolazak = new Dolazak
                    {
                        ID_Dolaska = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        ID_Clanarine = reader.GetInt32(2),
                        Datum = reader.GetDateTime(3),
                        Vreme = reader.GetTimeSpan(4),
                        QR_kod = reader.IsDBNull(5) ? null : reader.GetString(5)
                    };
                    list.Add(dolazak);
                }
                return list;
            }
        }

        public Dolazak GetByQRKod(string qrKod)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM DOLAZAK WHERE QR_kod=@qrKod";
                cmd.Parameters.AddWithValue("@qrKod", qrKod);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Dolazak dolazak = new Dolazak
                    {
                        ID_Dolaska = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        ID_Clanarine = reader.GetInt32(2),
                        Datum = reader.GetDateTime(3),
                        Vreme = reader.GetTimeSpan(4),
                        QR_kod = reader.IsDBNull(5) ? null : reader.GetString(5)
                    };
                    return dolazak;
                }
                return new Dolazak();
            }
        }

        public int GetBrojDolazakaZaDanas()
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT COUNT(*) FROM DOLAZAK WHERE CAST(Datum AS DATE)=CAST(GETDATE() AS DATE)";

                return (int)cmd.ExecuteScalar();
            }
        }
    }
}