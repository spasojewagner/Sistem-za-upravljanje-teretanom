using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class ZahtevZaUclanjenjeRepository : IZahtevZaUclanjenjeRepository
    {
        public bool Add(ZahtevZaUclanjenje item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO ZAHTEV_ZA_UCLANJENJE(ID_Radnika, Ime, Prezime, Datum_Rodjenja, Email, Telefon, Datum_Upisa) VALUES(@ID_Radnika, @Ime, @Prezime, @Datum_Rodjenja, @Email, @Telefon, @Datum_Upisa)";

                cmd.Parameters.AddWithValue("@ID_Radnika", item.ID_Radnika);
                cmd.Parameters.AddWithValue("@Ime", item.Ime);
                cmd.Parameters.AddWithValue("@Prezime", item.Prezime);
                cmd.Parameters.AddWithValue("@Datum_Rodjenja", (object)item.Datum_Rodjenja ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)item.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefon", (object)item.Telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Datum_Upisa", item.Datum_Upisa);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM ZAHTEV_ZA_UCLANJENJE WHERE ID_Zahteva=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public ZahtevZaUclanjenje Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM ZAHTEV_ZA_UCLANJENJE WHERE ID_Zahteva=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ZahtevZaUclanjenje zahtev = new ZahtevZaUclanjenje
                    {
                        ID_Zahteva = reader.GetInt32(0),
                        ID_Radnika = reader.GetInt32(1),
                        Ime = reader.GetString(2),
                        Prezime = reader.GetString(3),
                        Datum_Rodjenja = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                        Email = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Telefon = reader.IsDBNull(6) ? null : reader.GetString(6),
                        Datum_Upisa = reader.GetDateTime(7)
                    };
                    return zahtev;
                }
                return new ZahtevZaUclanjenje();
            }
        }

        public List<ZahtevZaUclanjenje> GetAll()
        {
            List<ZahtevZaUclanjenje> list = new List<ZahtevZaUclanjenje>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM ZAHTEV_ZA_UCLANJENJE";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ZahtevZaUclanjenje zahtev = new ZahtevZaUclanjenje
                    {
                        ID_Zahteva = reader.GetInt32(0),
                        ID_Radnika = reader.GetInt32(1),
                        Ime = reader.GetString(2),
                        Prezime = reader.GetString(3),
                        Datum_Rodjenja = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                        Email = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Telefon = reader.IsDBNull(6) ? null : reader.GetString(6),
                        Datum_Upisa = reader.GetDateTime(7)
                    };
                    list.Add(zahtev);
                }
                return list;
            }
        }

        public bool Update(ZahtevZaUclanjenje item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "UPDATE ZAHTEV_ZA_UCLANJENJE SET ID_Radnika=@ID_Radnika, Ime=@Ime, Prezime=@Prezime, Datum_Rodjenja=@Datum_Rodjenja, Email=@Email, Telefon=@Telefon, Datum_Upisa=@Datum_Upisa WHERE ID_Zahteva=@ID_Zahteva";

                cmd.Parameters.AddWithValue("@ID_Radnika", item.ID_Radnika);
                cmd.Parameters.AddWithValue("@Ime", item.Ime);
                cmd.Parameters.AddWithValue("@Prezime", item.Prezime);
                cmd.Parameters.AddWithValue("@Datum_Rodjenja", (object)item.Datum_Rodjenja ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)item.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefon", (object)item.Telefon ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Datum_Upisa", item.Datum_Upisa);
                cmd.Parameters.AddWithValue("@ID_Zahteva", item.ID_Zahteva);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<ZahtevZaUclanjenje> GetByIdRadnika(int idRadnika)
        {
            List<ZahtevZaUclanjenje> list = new List<ZahtevZaUclanjenje>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM ZAHTEV_ZA_UCLANJENJE WHERE ID_Radnika=@idRadnika ORDER BY Datum_Upisa DESC";
                cmd.Parameters.AddWithValue("@idRadnika", idRadnika);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ZahtevZaUclanjenje zahtev = new ZahtevZaUclanjenje
                    {
                        ID_Zahteva = reader.GetInt32(0),
                        ID_Radnika = reader.GetInt32(1),
                        Ime = reader.GetString(2),
                        Prezime = reader.GetString(3),
                        Datum_Rodjenja = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                        Email = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Telefon = reader.IsDBNull(6) ? null : reader.GetString(6),
                        Datum_Upisa = reader.GetDateTime(7)
                    };
                    list.Add(zahtev);
                }
                return list;
            }
        }

        public List<ZahtevZaUclanjenje> GetByDatumUpisa(DateTime datum)
        {
            List<ZahtevZaUclanjenje> list = new List<ZahtevZaUclanjenje>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM ZAHTEV_ZA_UCLANJENJE WHERE CAST(Datum_Upisa AS DATE)=@datum";
                cmd.Parameters.AddWithValue("@datum", datum.Date);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ZahtevZaUclanjenje zahtev = new ZahtevZaUclanjenje
                    {
                        ID_Zahteva = reader.GetInt32(0),
                        ID_Radnika = reader.GetInt32(1),
                        Ime = reader.GetString(2),
                        Prezime = reader.GetString(3),
                        Datum_Rodjenja = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                        Email = reader.IsDBNull(5) ? null : reader.GetString(5),
                        Telefon = reader.IsDBNull(6) ? null : reader.GetString(6),
                        Datum_Upisa = reader.GetDateTime(7)
                    };
                    list.Add(zahtev);
                }
                return list;
            }
        }
    }
}