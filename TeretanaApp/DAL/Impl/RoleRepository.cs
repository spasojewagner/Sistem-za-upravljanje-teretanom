using System;
using System.Collections.Generic;
using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class RoleRepository : IRoleRepository
    {
        public bool Add(Role item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO ROLE(Naziv) VALUES(@Naziv)";

                cmd.Parameters.AddWithValue("@Naziv", item.Naziv);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM ROLE WHERE ID_Role=@id";
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Role Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM ROLE WHERE ID_Role=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Role role = new Role
                    {
                        ID_Role = reader.GetInt32(0),
                        Naziv = reader.GetString(1)
                    };
                    return role;
                }
                return new Role();
            }
        }

        public List<Role> GetAll()
        {
            List<Role> list = new List<Role>();
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM ROLE";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Role role = new Role
                    {
                        ID_Role = reader.GetInt32(0),
                        Naziv = reader.GetString(1)
                    };
                    list.Add(role);
                }
                return list;
            }
        }

        public bool Update(Role item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "UPDATE ROLE SET Naziv=@Naziv WHERE ID_Role=@ID_Role";

                cmd.Parameters.AddWithValue("@Naziv", item.Naziv);
                cmd.Parameters.AddWithValue("@ID_Role", item.ID_Role);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Role GetByNaziv(string naziv)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM ROLE WHERE Naziv=@naziv";
                cmd.Parameters.AddWithValue("@naziv", naziv);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Role role = new Role
                    {
                        ID_Role = reader.GetInt32(0),
                        Naziv = reader.GetString(1)
                    };
                    return role;
                }
                return new Role();
            }
        }
    }
}