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

    public async Task<int> Add(AlergenoDtoIn alergeno)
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

    public async Task InicializarDatos()
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            var query = @"
                INSERT INTO alergeno (Nombre, Descripcion)
                VALUES
                    (@Nombre1, @Descripcion1),
                    (@Nombre2, @Descripcion2),
                    (@Nombre3, @Descripcion3),
                    (@Nombre4, @Descripcion4),
                    (@Nombre5, @Descripcion5),
                    (@Nombre6, @Descripcion6),
                    (@Nombre7, @Descripcion7)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre1", "Gluten");
                command.Parameters.AddWithValue("@Descripcion1", "Cereales que contengan gluten (trigo, centeno, cebada, avena, espelta, kamut o sus variedades híbridas) y productos derivados.");

                command.Parameters.AddWithValue("@Nombre2", "Crustáceos");
                command.Parameters.AddWithValue("@Descripcion2", "Crustáceos y productos a base de crustáceos como gambas, langostinos, cangrejos, bogavantes o cigalas.");

                command.Parameters.AddWithValue("@Nombre3", "Huevos");
                command.Parameters.AddWithValue("@Descripcion3", "Huevos y productos a base de huevo, presentes en salsas, bollería, pastas y rebozados.");

                command.Parameters.AddWithValue("@Nombre4", "Pescado");
                command.Parameters.AddWithValue("@Descripcion4", "Pescado y productos a base de pescado, incluyendo caldos, gelatinas y salsas derivadas.");

                command.Parameters.AddWithValue("@Nombre5", "Cacahuetes");
                command.Parameters.AddWithValue("@Descripcion5", "Cacahuetes y productos a base de cacahuetes, como aceites, mantequillas o harinas.");

                command.Parameters.AddWithValue("@Nombre6", "Soja");
                command.Parameters.AddWithValue("@Descripcion6", "Soja y productos a base de soja, como tofu, salsa de soja, lecitina de soja o bebidas vegetales.");

                command.Parameters.AddWithValue("@Nombre7", "Lácteos");
                command.Parameters.AddWithValue("@Descripcion7", "Leche y sus derivados (incluida la lactosa), como queso, mantequilla, nata o yogur.");

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}