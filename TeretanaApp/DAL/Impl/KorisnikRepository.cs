using System;
using System.Collections.Generic;
using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class KorisnikRepository : IKorisnikRepository
    {
        public bool Add(Korisnik item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"INSERT INTO KORISNIK(FirstName, LastName, Email, PasswordHash, Status, CreatedDate, ID_Role, Username, RefreshToken, RefreshTokenExpiry, RefID, RefType) 
                                   VALUES(@FirstName, @LastName, @Email, @PasswordHash, @Status, @CreatedDate, @ID_Role, @Username, @RefreshToken, @RefreshTokenExpiry, @RefID, @RefType)";

                cmd.Parameters.AddWithValue("@FirstName", item.FirstName);
                cmd.Parameters.AddWithValue("@LastName", item.LastName);
                cmd.Parameters.AddWithValue("@Email", item.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", item.PasswordHash);
                cmd.Parameters.AddWithValue("@Status", item.Status);
                cmd.Parameters.AddWithValue("@CreatedDate", item.CreatedDate);
                cmd.Parameters.AddWithValue("@ID_Role", item.ID_Role);
                cmd.Parameters.AddWithValue("@Username", item.Username);
                cmd.Parameters.AddWithValue("@RefreshToken", item.RefreshToken);
                cmd.Parameters.AddWithValue("@RefreshTokenExpiry", item.RefreshTokenExpiry);
                cmd.Parameters.AddWithValue("@RefID", (object)item.RefID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RefType", (object)item.RefType ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM KORISNIK WHERE ID_Korisnika=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Korisnik Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM KORISNIK WHERE ID_Korisnika=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapKorisnik(reader);
                }
                return new Korisnik();
            }
        }

        public List<Korisnik> GetAll()
        {
            List<Korisnik> list = new List<Korisnik>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM KORISNIK";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapKorisnik(reader));
                }
                return list;
            }
        }

        public bool Update(Korisnik item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"UPDATE KORISNIK SET 
                                   FirstName=@FirstName, 
                                   LastName=@LastName, 
                                   Email=@Email, 
                                   PasswordHash=@PasswordHash, 
                                   Status=@Status, 
                                   ID_Role=@ID_Role, 
                                   Username=@Username, 
                                   RefreshToken=@RefreshToken, 
                                   RefreshTokenExpiry=@RefreshTokenExpiry,
                                   RefID=@RefID,
                                   RefType=@RefType
                                   WHERE ID_Korisnika=@ID_Korisnika";

                cmd.Parameters.AddWithValue("@FirstName", item.FirstName);
                cmd.Parameters.AddWithValue("@LastName", item.LastName);
                cmd.Parameters.AddWithValue("@Email", item.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", item.PasswordHash);
                cmd.Parameters.AddWithValue("@Status", item.Status);
                cmd.Parameters.AddWithValue("@ID_Role", item.ID_Role);
                cmd.Parameters.AddWithValue("@Username", item.Username);
                cmd.Parameters.AddWithValue("@RefreshToken", item.RefreshToken);
                cmd.Parameters.AddWithValue("@RefreshTokenExpiry", item.RefreshTokenExpiry);
                cmd.Parameters.AddWithValue("@RefID", (object)item.RefID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RefType", (object)item.RefType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ID_Korisnika", item.ID_Korisnika);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Korisnik GetByUsername(string username)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM KORISNIK WHERE Username=@username";
                cmd.Parameters.AddWithValue("@username", username);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapKorisnik(reader);
                }
                return new Korisnik();
            }
        }

        public Korisnik GetByEmail(string email)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM KORISNIK WHERE Email=@email";
                cmd.Parameters.AddWithValue("@email", email);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapKorisnik(reader);
                }
                return new Korisnik();
            }
        }

        public Korisnik GetByRefreshToken(string refreshToken)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM KORISNIK WHERE RefreshToken=@refreshToken";
                cmd.Parameters.AddWithValue("@refreshToken", refreshToken);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapKorisnik(reader);
                }
                return new Korisnik();
            }
        }

        // Helper metoda za mapiranje iz SqlDataReader u Korisnik objekat
        private Korisnik MapKorisnik(SqlDataReader reader)
        {
            return new Korisnik
            {
                ID_Korisnika = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                PasswordHash = reader.GetString(4),
                Status = reader.GetBoolean(5),
                CreatedDate = reader.GetDateTime(6),
                ID_Role = reader.GetInt32(7),
                Username = reader.GetString(8),
                RefreshToken = reader.GetString(9),
                RefreshTokenExpiry = reader.GetDateTime(10),
                RefID = reader.IsDBNull(11) ? null : reader.GetInt32(11),
                RefType = reader.IsDBNull(12) ? null : reader.GetString(12)
            };
        }
    }
}