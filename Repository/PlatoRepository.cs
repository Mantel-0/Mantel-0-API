using System.Data;
using Mantel0API.Models;
using Mantel0API.Enums;
using Microsoft.Data.SqlClient;

namespace Mantel0API.Repository;

public class PlatoRepository : IPlatoRepository
{
    private readonly string _connectionString;

    public PlatoRepository(string connectionString)
    {
        this._connectionString = connectionString;
    }

    public async Task<IEnumerable<Plato>> GetAllAsync()
    {
        var listaPlatos = new List<Plato>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Plato, p.UsuarioHosteleria_Id, p.Nombre, p.Descripcion, 
                            p.Imagen, p.Cantidad_Inicial, p.Cantidad_Stock, p.Fecha_Limite, p.Estado,
                            i.Id_Ingrediente as IngredienteId, i.Nombre as IngredienteNombre, i.Descripcion as IngredienteDescripcion,
                            i.Imagen as IngredienteImagen,
                            a.Id_Alergeno as AlergenoId, a.Nombre as AlergenoNombre, a.Descripcion as AlergenoDescripcion
                        FROM Plato p
                        LEFT JOIN Tener_Ingredientes ti ON p.Id_Plato = ti.Plato_Id
                        LEFT JOIN Ingrediente i ON ti.Ingrediente_Id = i.Id_Ingrediente
                        LEFT JOIN Tener_Alergenos ta ON i.Id_Ingrediente = ta.Ingrediente_Id
                        LEFT JOIN Alergeno a on ta.Alergeno_Id = a.Id_Alergeno";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idPlato = Convert.ToInt32(reader["Id_Plato"]);

                        Plato plato = listaPlatos.FirstOrDefault(p => p.Id_Plato == idPlato);

                        if (plato == null)
                        {
                            plato = new Plato
                            {
                                Id_Plato = Convert.ToInt32(reader["Id_Plato"]),
                                UsuarioHosteleria_Id = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                                Imagen = Convert.ToString(reader["Imagen"]) ?? "Null",
                                Cantidad_Inicial = Convert.ToInt32(reader["Cantidad_Inicial"]),
                                Cantidad_Stock = Convert.ToInt32(reader["Cantidad_Stock"]),
                                Fecha_Limite = DateOnly.FromDateTime(Convert.ToDateTime(reader["Fecha_Limite"])),
                                Estado = Enum.Parse<EstadoEnum>(Convert.ToString(reader["Estado"]))
                            };

                            listaPlatos.Add(plato);
                        }

                        if (reader["IngredienteId"] != DBNull.Value)
                        {
                            int idIngrediente = Convert.ToInt32(reader["IngredienteId"]);
                            Ingrediente ingrediente = plato.Ingredientes.FirstOrDefault(i => i.Id == idIngrediente);

                            if (ingrediente == null)
                            {
                                ingrediente = new Ingrediente
                                {
                                    Id = Convert.ToInt32(reader["IngredienteId"]),
                                    Nombre = Convert.ToString(reader["IngredienteNombre"]),
                                    Descripcion = Convert.ToString(reader["IngredienteDescripcion"]),
                                    Imagen = Convert.ToString(reader["IngredienteImagen"])
                                };

                                plato.Ingredientes.Add(ingrediente);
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
        }

        return listaPlatos;
    }

    public async Task<Plato> GetByIdAsync(int id)
    {
        Plato plato = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Plato, p.UsuarioHosteleria_Id, p.Nombre, p.Descripcion, 
                            p.Imagen, p.Cantidad_Inicial, p.Cantidad_Stock, p.Fecha_Limite, p.Estado,
                            i.Id_Ingrediente as IngredienteId, i.Nombre as IngredienteNombre, i.Descripcion as IngredienteDescripcion,
                            i.Imagen as IngredienteImagen,
                            a.Id_Alergeno as AlergenoId, a.Nombre as AlergenoNombre, a.Descripcion as AlergenoDescripcion
                        FROM Plato p
                        LEFT JOIN Tener_Ingredientes ti ON p.Id_Plato = ti.Plato_Id
                        LEFT JOIN Ingrediente i ON ti.Ingrediente_Id = i.Id_Ingrediente
                        LEFT JOIN Tener_Alergenos ta ON i.Id_Ingrediente = ta.Ingrediente_Id
                        LEFT JOIN Alergeno a on ta.Alergeno_Id = a.Id_Alergeno
                        WHERE p.Id_Plato = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        if (plato == null)
                        {
                            plato = new Plato
                            {
                                Id_Plato = Convert.ToInt32(reader["Id_Plato"]),
                                UsuarioHosteleria_Id = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                                Imagen = Convert.ToString(reader["Imagen"]) ?? "Null",
                                Cantidad_Inicial = Convert.ToInt32(reader["Cantidad_Inicial"]),
                                Cantidad_Stock = Convert.ToInt32(reader["Cantidad_Stock"]),
                                Fecha_Limite = DateOnly.FromDateTime(Convert.ToDateTime(reader["Fecha_Limite"])),
                                Estado = Enum.Parse<EstadoEnum>(Convert.ToString(reader["Estado"]))
                            };
                        }

                        if (reader["IngredienteId"] != DBNull.Value)
                        {
                            int idIngrediente = Convert.ToInt32(reader["IngredienteId"]);
                            Ingrediente ingrediente = plato.Ingredientes.FirstOrDefault(i => i.Id == idIngrediente);

                            if (ingrediente == null)
                            {
                                ingrediente = new Ingrediente
                                {
                                    Id = Convert.ToInt32(reader["IngredienteId"]),
                                    Nombre = Convert.ToString(reader["IngredienteNombre"]),
                                    Descripcion = Convert.ToString(reader["IngredienteDescripcion"]),
                                    Imagen = Convert.ToString(reader["IngredienteImagen"])
                                };

                                plato.Ingredientes.Add(ingrediente);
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
        }

        return plato;
    }

    public async Task<int> AddAsync(Plato plato)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"INSERT INTO Plato
                                (UsuarioHosteleria_Id, Nombre, Descripcion, Imagen, Cantidad_Inicial, Cantidad_Stock, Fecha_Limite, Estado)
                            OUTPUT INSERTED.Id_Plato
                            VALUES
                                (@UsuarioHosteleria_Id, @Nombre, @Descripcion, @Imagen, @Cantidad_Inicial, @Cantidad_Stock, @Fecha_Limite, @Estado)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UsuarioHosteleria_Id", plato.UsuarioHosteleria_Id);
                command.Parameters.AddWithValue("@Nombre", plato.Nombre);
                command.Parameters.AddWithValue("@Descripcion", plato.Descripcion);
                command.Parameters.AddWithValue("@Imagen", plato.Imagen);
                command.Parameters.AddWithValue("@Cantidad_Inicial", plato.Cantidad_Inicial);
                command.Parameters.AddWithValue("@Cantidad_Stock", plato.Cantidad_Stock);
                command.Parameters.AddWithValue("@Fecha_Limite", plato.Fecha_Limite);
                command.Parameters.AddWithValue("@Estado", plato.Estado.ToString());

                var newPlatoId = Convert.ToInt32(await command.ExecuteScalarAsync());

                foreach (Ingrediente ingrediente in plato.Ingredientes)
                {
                    string queryIngredientes = @"Insert into Tener_Ingredientes
                                                (Plato_Id, Ingrediente_Id)
                                                values
                                                (@Plato_Id, @Ingrediente_Id)";

                    using (var commandIngrediente = new SqlCommand(queryIngredientes, connection))
                    {
                        commandIngrediente.Parameters.AddWithValue("@Plato_Id", newPlatoId);
                        commandIngrediente.Parameters.AddWithValue("@Ingrediente_Id", ingrediente.Id);
                        await commandIngrediente.ExecuteNonQueryAsync();
                    }
                }

                return newPlatoId;
            }
        }
    }

    public async Task UpdateAsync(Plato plato)
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"UPDATE Plato SET  
                            UsuarioHosteleria_Id = @UsuarioHosteleria_Id, 
                            Nombre = @Nombre, 
                            Descripcion = @Descripcion, 
                            Imagen = @Imagen, 
                            Cantidad_Inicial = @Cantidad_Inicial, 
                            Cantidad_Stock = @Cantidad_Stock, 
                            Fecha_Limite = @Fecha_Limite, 
                            Estado = @Estado
                        WHERE Id_Plato = @Id_Plato";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id_Plato", plato.Id_Plato);
                    command.Parameters.AddWithValue("@UsuarioHosteleria_Id", plato.UsuarioHosteleria_Id);
                    command.Parameters.AddWithValue("@Nombre", plato.Nombre);
                    command.Parameters.AddWithValue("@Descripcion", plato.Descripcion);
                    command.Parameters.AddWithValue("@Imagen", plato.Imagen);
                    command.Parameters.AddWithValue("@Cantidad_Inicial", plato.Cantidad_Inicial);
                    command.Parameters.AddWithValue("@Cantidad_Stock", plato.Cantidad_Stock);
                    command.Parameters.AddWithValue("@Fecha_Limite", plato.Fecha_Limite);
                    command.Parameters.AddWithValue("@Estado", plato.Estado.ToString());

                    await command.ExecuteNonQueryAsync();
                }

                string queryDeleteIngredientes = @"Delete from Tener_Ingredientes
                                                    where Plato_Id = @Plato_Id";

                using (var commandDelete = new SqlCommand(queryDeleteIngredientes, connection))
                {
                    commandDelete.Parameters.AddWithValue("@Plato_Id", plato.Id_Plato);
                    await commandDelete.ExecuteNonQueryAsync();
                }

                foreach (Ingrediente ingrediente in plato.Ingredientes)
                {
                    string queryIngrediente = @"Insert into Tener_Ingredientes
                                                (Plato_Id, Ingrediente_Id)
                                                Values (@Plato_Id, @Ingrediente_Id)";

                    using (var commandIngrediente = new SqlCommand(queryIngrediente, connection))
                    {
                        commandIngrediente.Parameters.AddWithValue("@Plato_Id", plato.Id_Plato);
                        commandIngrediente.Parameters.AddWithValue("@Ingrediente_Id", ingrediente.Id);
                        await commandIngrediente.ExecuteNonQueryAsync();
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

    public async Task DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"DELETE FROM Plato WHERE Id_Plato = @Id_Plato";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id_Plato", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<IEnumerable<Plato>> GetByHosteleriaAsync(int idHosteleria)
    {
        var listaPlatos = new List<Plato>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Plato, p.UsuarioHosteleria_Id, p.Nombre, p.Descripcion, 
                        p.Imagen, p.Cantidad_Inicial, p.Cantidad_Stock, p.Fecha_Limite, p.Estado,
                        i.Id_Ingrediente as IngredienteId, i.Nombre as IngredienteNombre, i.Descripcion as IngredienteDescripcion,
                        i.Imagen as IngredienteImagen,
                        a.Id_Alergeno as AlergenoId, a.Nombre as AlergenoNombre, a.Descripcion as AlergenoDescripcion
                    FROM Plato p
                    LEFT JOIN Tener_Ingredientes ti ON p.Id_Plato = ti.Plato_Id
                    LEFT JOIN Ingrediente i ON ti.Ingrediente_Id = i.Id_Ingrediente
                    LEFT JOIN Tener_Alergenos ta ON i.Id_Ingrediente = ta.Ingrediente_Id
                    LEFT JOIN Alergeno a ON ta.Alergeno_Id = a.Id_Alergeno
                    WHERE p.UsuarioHosteleria_Id = @IdHosteleria";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IdHosteleria", idHosteleria);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idPlato = Convert.ToInt32(reader["Id_Plato"]);

                        Plato plato = listaPlatos.FirstOrDefault(p => p.Id_Plato == idPlato);

                        if (plato == null)
                        {
                            plato = new Plato
                            {
                                Id_Plato = Convert.ToInt32(reader["Id_Plato"]),
                                UsuarioHosteleria_Id = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                                Imagen = Convert.ToString(reader["Imagen"]) ?? "Null",
                                Cantidad_Inicial = Convert.ToInt32(reader["Cantidad_Inicial"]),
                                Cantidad_Stock = Convert.ToInt32(reader["Cantidad_Stock"]),
                                Fecha_Limite = DateOnly.FromDateTime(Convert.ToDateTime(reader["Fecha_Limite"])),
                                Estado = Enum.Parse<EstadoEnum>(Convert.ToString(reader["Estado"]))
                            };

                            listaPlatos.Add(plato);
                        }

                        if (reader["IngredienteId"] != DBNull.Value)
                        {
                            int idIngrediente = Convert.ToInt32(reader["IngredienteId"]);
                            Ingrediente ingrediente = plato.Ingredientes.FirstOrDefault(i => i.Id == idIngrediente);

                            if (ingrediente == null)
                            {
                                ingrediente = new Ingrediente
                                {
                                    Id = Convert.ToInt32(reader["IngredienteId"]),
                                    Nombre = Convert.ToString(reader["IngredienteNombre"]),
                                    Descripcion = Convert.ToString(reader["IngredienteDescripcion"]),
                                    Imagen = Convert.ToString(reader["IngredienteImagen"])
                                };

                                plato.Ingredientes.Add(ingrediente);
                            }

                            if (reader["AlergenoId"] != DBNull.Value)
                            {
                                int idAlergeno = Convert.ToInt32(reader["AlergenoId"]);

                                if (!ingrediente.Alergenos.Any(a => a.Id == idAlergeno))
                                {
                                    var alergeno = new Alergeno
                                    {
                                        Id = idAlergeno,
                                        Nombre = Convert.ToString(reader["AlergenoNombre"]),
                                        Descripcion = Convert.ToString(reader["AlergenoDescripcion"])
                                    };

                                    ingrediente.Alergenos.Add(alergeno);
                                }
                            }
                        }
                    }
                }
            }
        }

        return listaPlatos;
    }

    public async Task<IEnumerable<Plato>> GetByAlergenoAsync(int idAlergeno)
    {
        var listaPlatos = new List<Plato>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Plato, p.UsuarioHosteleria_Id, p.Nombre, p.Descripcion, 
                        p.Imagen, p.Cantidad_Inicial, p.Cantidad_Stock, p.Fecha_Limite, p.Estado,
                        i.Id_Ingrediente as IngredienteId, i.Nombre as IngredienteNombre, i.Descripcion as IngredienteDescripcion,
                        i.Imagen as IngredienteImagen,
                        a.Id_Alergeno as AlergenoId, a.Nombre as AlergenoNombre, a.Descripcion as AlergenoDescripcion
                    FROM Plato p
                    LEFT JOIN Tener_Ingredientes ti ON p.Id_Plato = ti.Plato_Id
                    LEFT JOIN Ingrediente i ON ti.Ingrediente_Id = i.Id_Ingrediente
                    LEFT JOIN Tener_Alergenos ta ON i.Id_Ingrediente = ta.Ingrediente_Id
                    LEFT JOIN Alergeno a ON ta.Alergeno_Id = a.Id_Alergeno
                    WHERE EXISTS (
                        SELECT 1
                        FROM Tener_Ingredientes ti2
                        INNER JOIN Tener_Alergenos ta2 ON ti2.Ingrediente_Id = ta2.Ingrediente_Id
                        WHERE ti2.Plato_Id = p.Id_Plato
                        AND ta2.Alergeno_Id = @IdAlergeno
                    )";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IdAlergeno", idAlergeno);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idPlato = Convert.ToInt32(reader["Id_Plato"]);

                        Plato plato = listaPlatos.FirstOrDefault(p => p.Id_Plato == idPlato);

                        if (plato == null)
                        {
                            plato = new Plato
                            {
                                Id_Plato = Convert.ToInt32(reader["Id_Plato"]),
                                UsuarioHosteleria_Id = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                                Imagen = Convert.ToString(reader["Imagen"]) ?? "Null",
                                Cantidad_Inicial = Convert.ToInt32(reader["Cantidad_Inicial"]),
                                Cantidad_Stock = Convert.ToInt32(reader["Cantidad_Stock"]),
                                Fecha_Limite = DateOnly.FromDateTime(Convert.ToDateTime(reader["Fecha_Limite"])),
                                Estado = Enum.Parse<EstadoEnum>(Convert.ToString(reader["Estado"]))
                            };

                            listaPlatos.Add(plato);
                        }

                        if (reader["IngredienteId"] != DBNull.Value)
                        {
                            int idIngrediente = Convert.ToInt32(reader["IngredienteId"]);

                            Ingrediente ingrediente = plato.Ingredientes.FirstOrDefault(i => i.Id == idIngrediente);

                            if (ingrediente == null)
                            {
                                ingrediente = new Ingrediente
                                {
                                    Id = idIngrediente,
                                    Nombre = Convert.ToString(reader["IngredienteNombre"]),
                                    Descripcion = Convert.ToString(reader["IngredienteDescripcion"]),
                                    Imagen = Convert.ToString(reader["IngredienteImagen"])
                                };

                                plato.Ingredientes.Add(ingrediente);
                            }

                            if (reader["AlergenoId"] != DBNull.Value)
                            {
                                int idAlergenoFila = Convert.ToInt32(reader["AlergenoId"]);

                                if (!ingrediente.Alergenos.Any(a => a.Id == idAlergenoFila))
                                {
                                    var alergeno = new Alergeno
                                    {
                                        Id = idAlergenoFila,
                                        Nombre = Convert.ToString(reader["AlergenoNombre"]),
                                        Descripcion = Convert.ToString(reader["AlergenoDescripcion"])
                                    };

                                    ingrediente.Alergenos.Add(alergeno);
                                }
                            }
                        }
                    }
                }
            }
        }

        return listaPlatos;
    }

    public async Task<IEnumerable<Plato>> GetByEstadoAsync(EstadoEnum estado)
    {
        var listaPlatos = new List<Plato>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Plato, p.UsuarioHosteleria_Id, p.Nombre, p.Descripcion, 
                        p.Imagen, p.Cantidad_Inicial, p.Cantidad_Stock, p.Fecha_Limite, p.Estado,
                        i.Id_Ingrediente as IngredienteId, i.Nombre as IngredienteNombre, i.Descripcion as IngredienteDescripcion,
                        i.Imagen as IngredienteImagen,
                        a.Id_Alergeno as AlergenoId, a.Nombre as AlergenoNombre, a.Descripcion as AlergenoDescripcion
                    FROM Plato p
                    LEFT JOIN Tener_Ingredientes ti ON p.Id_Plato = ti.Plato_Id
                    LEFT JOIN Ingrediente i ON ti.Ingrediente_Id = i.Id_Ingrediente
                    LEFT JOIN Tener_Alergenos ta ON i.Id_Ingrediente = ta.Ingrediente_Id
                    LEFT JOIN Alergeno a ON ta.Alergeno_Id = a.Id_Alergeno
                    WHERE p.Estado = @Estado";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Estado", estado.ToString());

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idPlato = Convert.ToInt32(reader["Id_Plato"]);

                        Plato plato = listaPlatos.FirstOrDefault(p => p.Id_Plato == idPlato);

                        if (plato == null)
                        {
                            plato = new Plato
                            {
                                Id_Plato = Convert.ToInt32(reader["Id_Plato"]),
                                UsuarioHosteleria_Id = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                                Imagen = Convert.ToString(reader["Imagen"]) ?? "Null",
                                Cantidad_Inicial = Convert.ToInt32(reader["Cantidad_Inicial"]),
                                Cantidad_Stock = Convert.ToInt32(reader["Cantidad_Stock"]),
                                Fecha_Limite = DateOnly.FromDateTime(Convert.ToDateTime(reader["Fecha_Limite"])),
                                Estado = Enum.Parse<EstadoEnum>(Convert.ToString(reader["Estado"]))
                            };

                            listaPlatos.Add(plato);
                        }

                        if (reader["IngredienteId"] != DBNull.Value)
                        {
                            int idIngrediente = Convert.ToInt32(reader["IngredienteId"]);

                            Ingrediente ingrediente = plato.Ingredientes.FirstOrDefault(i => i.Id == idIngrediente);

                            if (ingrediente == null)
                            {
                                ingrediente = new Ingrediente
                                {
                                    Id = idIngrediente,
                                    Nombre = Convert.ToString(reader["IngredienteNombre"]),
                                    Descripcion = Convert.ToString(reader["IngredienteDescripcion"]),
                                    Imagen = Convert.ToString(reader["IngredienteImagen"])
                                };

                                plato.Ingredientes.Add(ingrediente);
                            }

                            if (reader["AlergenoId"] != DBNull.Value)
                            {
                                int idAlergeno = Convert.ToInt32(reader["AlergenoId"]);

                                if (!ingrediente.Alergenos.Any(a => a.Id == idAlergeno))
                                {
                                    var alergeno = new Alergeno
                                    {
                                        Id = idAlergeno,
                                        Nombre = Convert.ToString(reader["AlergenoNombre"]),
                                        Descripcion = Convert.ToString(reader["AlergenoDescripcion"])
                                    };

                                    ingrediente.Alergenos.Add(alergeno);
                                }
                            }
                        }
                    }
                }
            }
        }

        return listaPlatos;
    }

    public async Task<IEnumerable<PlatoEstadisticasDtoOut>> GetTopPlatosMasRescatadosAsync(int top = 5)
    {
        List<PlatoEstadisticasDtoOut> lista = new List<PlatoEstadisticasDtoOut>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Select Top (@Top)
                            p.Id_Plato,
                            p.Nombre as Nombre_Plato,
                            u.Nombre_Comercial as Nombre_Establecimiento,
                            (p.Cantidad_Inicial - p.Cantidad_Stock) as Raciones_Rescatadas
                            from Plato p
                            inner join Usuario u on p.UsuarioHosteleria_Id = u.Id_Usuario
                            where (p.Cantidad_Inicial - p.Cantidad_Stock) > 0
                            order by Raciones_Rescatadas DESC";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Top", top);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new PlatoEstadisticasDtoOut
                        {
                            Id_Plato = Convert.ToInt32(reader["Id_Plato"]),
                            Nombre_Plato = Convert.ToString(reader["Nombre_Plato"]),
                            Nombre_Establecimiento = Convert.ToString(reader["Nombre_Establecimiento"]),
                            Raciones_Rescatadas = Convert.ToInt32(reader["Raciones_Rescatadas"])
                        });
                    }
                }
            }
        }

        return lista;
    }
}