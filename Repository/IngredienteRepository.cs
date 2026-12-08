using Mantel0API.Models;
using Microsoft.Data.SqlClient;

namespace Mantel0API.Repository;

public class IngredienteRepository : IIngredienteRepository
{

    private readonly string _connectionString;

    public IngredienteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public async Task<IEnumerable<Ingrediente>> GetAll()
    {
        List<Ingrediente> ingredientes = new List<Ingrediente>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Select i.Id_Ingrediente, i.Nombre, i.Descripcion, i.Imagen, 
                            a.Id_Alergeno as AlergenoId, a.Nombre as AlergenoNombre, a.Descripcion as AlergenoDescripcion
                            from Ingrediente i
                            left join Tener_Alergenos ta on i.Id_Ingrediente = ta.Ingrediente_Id
                            left join Alergeno a on ta.Alergeno_Id = a.Id_Alergeno";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idIngrediente = Convert.ToInt32(reader["Id_Ingrediente"]);

                        Ingrediente ingrediente = ingredientes.FirstOrDefault(i => i.Id == idIngrediente);

                        if (ingrediente == null)
                        {
                            ingrediente = new Ingrediente
                            {
                                Id = idIngrediente,
                                Nombre = Convert.ToString(reader["Nombre"]),
                                Descripcion = Convert.ToString(reader["Descripcion"]),
                                Imagen = Convert.ToString(reader["Imagen"])
                            };

                            ingredientes.Add(ingrediente);
                        }

                        if (reader["AlergenoId"] != DBNull.Value)
                        {
                            var alergeno = new Alergeno
                            {
                                Id = Convert.ToInt32(reader["AlergenoId"]),
                                Nombre = Convert.ToString(reader["AlergenoNombre"]),
                                Descripcion = Convert.ToString(reader["AlergenoDescripcion"]),
                            };

                            ingrediente.Alergenos.Add(alergeno);
                        }
                    }
                }
            }
        }

        return ingredientes;
    }

    public async Task<Ingrediente> GetById(int id)
    {
        Ingrediente ingrediente = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Select i.Id_Ingrediente, i.Nombre, i.Descripcion, i.Imagen, 
                            a.Id_Alergeno as AlergenoId, a.Nombre as AlergenoNombre, a.Descripcion as AlergenoDescripcion
                            from Ingrediente i
                            left join Tener_Alergenos ta on i.Id_Ingrediente = ta.Ingrediente_Id
                            left join Alergeno a on ta.Alergeno_Id = a.Id_Alergeno
                            where i.Id_Ingrediente = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        if (ingrediente == null)
                        {
                            ingrediente = new Ingrediente
                            {
                                Id = Convert.ToInt32(reader["Id_Ingrediente"]),
                                Nombre = Convert.ToString(reader["Nombre"]),
                                Descripcion = Convert.ToString(reader["Descripcion"]),
                                Imagen = Convert.ToString(reader["Imagen"])
                            };
                        }

                        if (reader["AlergenoId"] != DBNull.Value)
                        {
                            var alergeno = new Alergeno
                            {
                                Id = Convert.ToInt32(reader["AlergenoId"]),
                                Nombre = Convert.ToString(reader["AlergenoNombre"]),
                                Descripcion = Convert.ToString(reader["AlergenoDescripcion"]),
                            };

                            ingrediente.Alergenos.Add(alergeno);
                        }
                    }
                }
            }
        }

        return ingrediente;
    }

    public async Task<int> Add(Ingrediente ingrediente)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string queryIngrediente = @"Insert into Ingrediente (Nombre, Descripcion, Imagen)
                                        output inserted.Id_Ingrediente
                                        values (@Nombre, @Descripcion, @Imagen)";

            using (var command = new SqlCommand(queryIngrediente, connection))
            {
                command.Parameters.AddWithValue("@Nombre", ingrediente.Nombre);
                command.Parameters.AddWithValue("@Descripcion", ingrediente.Descripcion);
                command.Parameters.AddWithValue("@Imagen", ingrediente.Imagen);

                var newIngredienteId = Convert.ToInt32(await command.ExecuteScalarAsync());

                foreach (Alergeno alergeno in ingrediente.Alergenos)
                {
                    string queryAlergeno = @"Insert into Tener_Alergenos 
                                            (Ingrediente_Id, Alergeno_Id)
                                            Values
                                            (@Ingrediente_Id, @Alergeno_Id)";

                    using (var commandAlergeno = new SqlCommand(queryAlergeno, connection))
                    {
                        commandAlergeno.Parameters.AddWithValue("@Ingrediente_Id", newIngredienteId);
                        commandAlergeno.Parameters.AddWithValue("@Alergeno_Id", alergeno.Id);
                        await commandAlergeno.ExecuteNonQueryAsync();
                    }
                }

                return newIngredienteId;
            }
        }
    }

    public async Task Update(Ingrediente ingrediente)
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string queryIngrediente = @"Update Ingrediente set
                                Nombre = @Nombre,
                                Descripcion = @Descripcion,
                                Imagen = @Imagen
                                where Id_Ingrediente = @Id";

                using (var command = new SqlCommand(queryIngrediente, connection))
                {
                    command.Parameters.AddWithValue("@Id", ingrediente.Id);
                    command.Parameters.AddWithValue("@Nombre", ingrediente.Nombre);
                    command.Parameters.AddWithValue("@Descripcion", ingrediente.Descripcion);
                    command.Parameters.AddWithValue("@Imagen", ingrediente.Imagen);

                    await command.ExecuteNonQueryAsync();
                }

                string queryDeleteAlergenos = @"Delete from Tener_Alergenos 
                                                where Ingrediente_Id = @Id_Ingrediente";

                using (var commandDelete = new SqlCommand(queryDeleteAlergenos, connection))
                {
                    commandDelete.Parameters.AddWithValue("@Id_Ingrediente", ingrediente.Id);
                    await commandDelete.ExecuteNonQueryAsync();
                }

                foreach (Alergeno alergeno in ingrediente.Alergenos)
                {
                    string queryAlergeno = @"Insert into Tener_Alergenos
                                            (Ingrediente_Id, Alergeno_Id)
                                            values
                                            (@Ingrediente_Id, @Alergeno_Id)";

                    using (var commandAlergeno = new SqlCommand(queryAlergeno, connection))
                    {
                        commandAlergeno.Parameters.AddWithValue("@Ingrediente_Id", ingrediente.Id);
                        commandAlergeno.Parameters.AddWithValue("@Alergeno_Id", alergeno.Id);
                        await commandAlergeno.ExecuteNonQueryAsync();
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error Sql: {ex.Message}");
            throw;
        }
    }

    public async Task Delete(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Delete from Ingrediente where Id_Ingrediente = @Id_Ingrediente";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id_Ingrediente", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<IEnumerable<Ingrediente>> GetByAlergeno(int idAlergeno)
    {
        List<Ingrediente> ingredientes = new List<Ingrediente>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Select i.Id_Ingrediente, i.Nombre, i.Descripcion, i.Imagen,
                        a.Id_Alergeno as AlergenoId, a.Nombre as AlergenoNombre, 
                        a.Descripcion as AlergenoDescripcion
                        from Ingrediente i
                        inner join Tener_Alergenos ta on i.Id_Ingrediente = ta.Ingrediente_Id
                        inner join Alergeno a on ta.Alergeno_Id = a.Id_Alergeno
                        where a.Id_Alergeno = @IdAlergeno";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IdAlergeno", idAlergeno);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idIngrediente = Convert.ToInt32(reader["Id_Ingrediente"]);

                        Ingrediente ingrediente = new Ingrediente
                        {
                            Id = idIngrediente,
                            Nombre = Convert.ToString(reader["Nombre"]),
                            Descripcion = Convert.ToString(reader["Descripcion"]),
                            Imagen = Convert.ToString(reader["Imagen"])
                        };

                        Alergeno alergeno = new Alergeno
                        {
                            Id = Convert.ToInt32(reader["AlergenoId"]),
                            Nombre = Convert.ToString(reader["AlergenoNombre"]),
                            Descripcion = Convert.ToString(reader["AlergenoDescripcion"])
                        };

                        ingrediente.Alergenos.Add(alergeno);
                        ingredientes.Add(ingrediente);
                    }
                }
            }
        }

        return ingredientes;
    }
}