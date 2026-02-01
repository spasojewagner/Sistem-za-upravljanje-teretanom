using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;


namespace DAL.Impl
{
    public class ClanarinaRepository : IClanarinaRepository
    {
        public bool Add(Clanarina item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO CLANARINA(ID_Clana, Duzina, Tip, Datum_Pocetka, Datum_Isteka) VALUES(@ID_Clana, @Duzina, @Tip, @Datum_Pocetka, @Datum_Isteka)";

                cmd.Parameters.AddWithValue("@ID_Clana", item.ID_Clana);
                cmd.Parameters.AddWithValue("@Duzina", item.Duzina);
                cmd.Parameters.AddWithValue("@Tip", item.Tip);
                cmd.Parameters.AddWithValue("@Datum_Pocetka", item.Datum_Pocetka);
                cmd.Parameters.AddWithValue("@Datum_Isteka", item.Datum_Isteka);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM CLANARINA WHERE ID_Clanarine=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Clanarina Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM CLANARINA WHERE ID_Clanarine=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Clanarina clanarina = new Clanarina
                    {
                        ID_Clanarine = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        Duzina = reader.GetInt32(2),
                        Tip = reader.GetString(3),
                        Datum_Pocetka = reader.GetDateTime(4),
                        Datum_Isteka = reader.GetDateTime(5)
                    };
                    return clanarina;
                }
                return new Clanarina();
            }
        }

        public List<Clanarina> GetAll()
        {
            List<Clanarina> list = new List<Clanarina>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM CLANARINA";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Clanarina clanarina = new Clanarina
                    {
                        ID_Clanarine = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        Duzina = reader.GetInt32(2),
                        Tip = reader.GetString(3),
                        Datum_Pocetka = reader.GetDateTime(4),
                        Datum_Isteka = reader.GetDateTime(5)
                    };
                    list.Add(clanarina);
                }
                return list;
            }
        }

        public bool Update(Clanarina item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "UPDATE CLANARINA SET ID_Clana=@ID_Clana, Duzina=@Duzina, Tip=@Tip, Datum_Pocetka=@Datum_Pocetka, Datum_Isteka=@Datum_Isteka WHERE ID_Clanarine=@ID_Clanarine";

                cmd.Parameters.AddWithValue("@ID_Clana", item.ID_Clana);
                cmd.Parameters.AddWithValue("@Duzina", item.Duzina);
                cmd.Parameters.AddWithValue("@Tip", item.Tip);
                cmd.Parameters.AddWithValue("@Datum_Pocetka", item.Datum_Pocetka);
                cmd.Parameters.AddWithValue("@Datum_Isteka", item.Datum_Isteka);
                cmd.Parameters.AddWithValue("@ID_Clanarine", item.ID_Clanarine);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Clanarina> GetByIdClana(int idClana)
        {
            List<Clanarina> list = new List<Clanarina>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM CLANARINA WHERE ID_Clana=@idClana ORDER BY Datum_Pocetka DESC";
                cmd.Parameters.AddWithValue("@idClana", idClana);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Clanarina clanarina = new Clanarina
                    {
                        ID_Clanarine = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        Duzina = reader.GetInt32(2),
                        Tip = reader.GetString(3),
                        Datum_Pocetka = reader.GetDateTime(4),
                        Datum_Isteka = reader.GetDateTime(5)
                    };
                    list.Add(clanarina);
                }
                return list;
            }
        }

        public Clanarina GetAktivnaClanarina(int idClana)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT TOP 1 * FROM CLANARINA WHERE ID_Clana=@idClana AND GETDATE() BETWEEN Datum_Pocetka AND Datum_Isteka";
                cmd.Parameters.AddWithValue("@idClana", idClana);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Clanarina clanarina = new Clanarina
                    {
                        ID_Clanarine = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        Duzina = reader.GetInt32(2),
                        Tip = reader.GetString(3),
                        Datum_Pocetka = reader.GetDateTime(4),
                        Datum_Isteka = reader.GetDateTime(5)
                    };
                    return clanarina;
                }
                return new Clanarina();
            }
        }

        public List<Clanarina> GetIstekleClanarine()
        {
            List<Clanarina> list = new List<Clanarina>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM CLANARINA WHERE Datum_Isteka < GETDATE()";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Clanarina clanarina = new Clanarina
                    {
                        ID_Clanarine = reader.GetInt32(0),
                        ID_Clana = reader.GetInt32(1),
                        Duzina = reader.GetInt32(2),
                        Tip = reader.GetString(3),
                        Datum_Pocetka = reader.GetDateTime(4),
                        Datum_Isteka = reader.GetDateTime(5)
                    };
                    list.Add(clanarina);
                }
                return list;
            }
        }
    }
}