using Mantel0API.Models;
using Microsoft.Data.SqlClient;

namespace Mantel0API.Repository;

public class AlergenoRepository : IAlergenoRepository
{
    private readonly string _connectionString;

    public AlergenoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<Alergeno>> GetAll()
    {
        var alergenos = new List<Alergeno>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "Select * from Alergeno";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var alergeno = new Alergeno
                        {
                            Id = Convert.ToInt32(reader["Id_Alergeno"]),
                            Nombre = Convert.ToString(reader["Nombre"]),
                            Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null"
                        };

                        alergenos.Add(alergeno);
                    }
                }
            }
        }
        return alergenos;
    }

    public async Task<Alergeno> GetById(int id)
    {
        Alergeno alergeno = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "Select * from Alergeno where Id_Alergeno = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        alergeno = new Alergeno
                        {
                            Id = Convert.ToInt32(reader["Id_Alergeno"]),
                            Nombre = Convert.ToString(reader["Nombre"]),
                            Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null"
                        };
                    }
                }
            }
        }
        return alergeno;
    }

    public async Task<int> Add(Alergeno alergeno)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Insert into Alergeno (Nombre, Descripcion)
                            output inserted.Id_Alergeno
                            values (@Nombre, @Descripcion)";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre", alergeno.Nombre);
                command.Parameters.AddWithValue("@Descripcion", alergeno.Descripcion);

                return (int)(await command.ExecuteScalarAsync() ?? 0);
            }
        }
    }

    public async Task Update(Alergeno alergeno)
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "Update Alergeno set Nombre = @Nombre, Descripcion = @Descripcion where Id_Alergeno = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", alergeno.Id);
                    command.Parameters.AddWithValue("@Nombre", alergeno.Nombre);
                    command.Parameters.AddWithValue("@Descripcion", alergeno.Descripcion);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error SQL: {ex.Message}");
            throw;
        }
    }

    public async Task Delete(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "Delete from Alergeno where Id_Alergeno=@Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}