using Mantel0API.Enums;
using Mantel0API.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;

namespace Mantel0API.Repository;

public class HosteleriaRepository : IHosteleriaRepository
{
    private readonly string _connectionString;

    public HosteleriaRepository(string connectionString)
    {
        this._connectionString = connectionString;
    }

    public async Task<IEnumerable<Hosteleria>> GetAllAsync()
    {
        var listaHosteleros = new List<Hosteleria>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT u.Id_Usuario, u.Email, u.Contrasenia, u.Telefono, u.Fecha_Registro, u.Nombre_Comercial, u.CIF, u.Persona_Contacto, u.Direccion,
                            u.Codigo_Postal, u.Ciudad, u.Provincia, u.Rol, h.Tipo_Establecimiento, h.Horario_Apertura, h.Horario_Cierre, h.Latitud, h.Longitud
                        FROM Usuario u
                        INNER JOIN Hosteleria h 
                        ON u.Id_Usuario = h.Id_Usuario";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var hostelero = new Hosteleria
                        {
                            Id_Usuario = Convert.ToInt32(reader["Id_Usuario"]),
                            Email = Convert.ToString(reader["Email"]) ?? "Null",
                            Password = Convert.ToString(reader["Contrasenia"]) ?? "Null",
                            Telefono = Convert.ToString(reader["Telefono"]) ?? "Null",
                            Fecha_Registro = Convert.ToDateTime(reader["Fecha_Registro"]),
                            Nombre_Comercial = Convert.ToString(reader["Nombre_Comercial"]) ?? "Null",
                            CIF = Convert.ToString(reader["CIF"]) ?? "Null",
                            Persona_Contacto = Convert.ToString(reader["Persona_Contacto"]) ?? "Null",
                            Direccion = Convert.ToString(reader["Direccion"]) ?? "Null",
                            Codigo_Postal = Convert.ToString(reader["Codigo_Postal"]) ?? "Null",
                            Ciudad = Convert.ToString(reader["Ciudad"]) ?? "Null",
                            Provincia = Convert.ToString(reader["Provincia"]) ?? "Null",
                            Rol = Enum.Parse<RolEnum>(Convert.ToString(reader["Rol"])),
                            Tipo_Establecimiento = Enum.Parse<TipoEstablecimientoEnum>(Convert.ToString(reader["Tipo_Establecimiento"])),
                            Horario_Apertura = Convert.ToString(reader["Horario_Apertura"]) ?? "Null",
                            Horario_Cierre = Convert.ToString(reader["Horario_Cierre"]) ?? "Null",
                            Latitud = Convert.ToDecimal(reader["Latitud"]),
                            Longitud = Convert.ToDecimal(reader["Longitud"])
                        };

                        listaHosteleros.Add(hostelero);
                    }
                }
            }
        }

        return listaHosteleros;
    }

    public async Task<Hosteleria> GetByIdAsync(int id)
    {
        Hosteleria hosteleria = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT u.Id_Usuario, u.Email, u.Contrasenia, u.Telefono, u.Fecha_Registro, u.Nombre_Comercial, u.CIF, u.Persona_Contacto, u.Direccion,
                            u.Codigo_Postal, u.Ciudad, u.Provincia, u.Rol, h.Tipo_Establecimiento, h.Horario_Apertura, h.Horario_Cierre, h.Latitud, h.Longitud
                        FROM Usuario u
                        INNER JOIN Hosteleria h 
                        ON u.Id_Usuario = h.Id_Usuario
                        WHERE u.Id_Usuario = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        hosteleria = new Hosteleria
                        {
                            Id_Usuario = Convert.ToInt32(reader["Id_Usuario"]),
                            Email = Convert.ToString(reader["Email"]) ?? "Null",
                            Password = Convert.ToString(reader["Contrasenia"]) ?? "Null",
                            Telefono = Convert.ToString(reader["Telefono"]) ?? "Null",
                            Fecha_Registro = Convert.ToDateTime(reader["Fecha_Registro"]),
                            Nombre_Comercial = Convert.ToString(reader["Nombre_Comercial"]) ?? "Null",
                            CIF = Convert.ToString(reader["CIF"]) ?? "Null",
                            Persona_Contacto = Convert.ToString(reader["Persona_Contacto"]) ?? "Null",
                            Direccion = Convert.ToString(reader["Direccion"]) ?? "Null",
                            Codigo_Postal = Convert.ToString(reader["Codigo_Postal"]) ?? "Null",
                            Ciudad = Convert.ToString(reader["Ciudad"]) ?? "Null",
                            Provincia = Convert.ToString(reader["Provincia"]) ?? "Null",
                            Rol = Enum.Parse<RolEnum>(Convert.ToString(reader["Rol"])),
                            Tipo_Establecimiento = Enum.Parse<TipoEstablecimientoEnum>(Convert.ToString(reader["Tipo_Establecimiento"])),
                            Horario_Apertura = Convert.ToString(reader["Horario_Apertura"]) ?? "Null",
                            Horario_Cierre = Convert.ToString(reader["Horario_Cierre"]) ?? "Null",
                            Latitud = Convert.ToDecimal(reader["Latitud"]),
                            Longitud = Convert.ToDecimal(reader["Longitud"])
                        };
                    }
                }
            }
        }
        return hosteleria;
    }

    public async Task<int> AddAsync(Hosteleria hosteleria)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"INSERT INTO Usuario 
                                (Email, Contrasenia, Telefono, Fecha_Registro, Nombre_Comercial, CIF, Persona_Contacto, Direccion, Codigo_Postal, Ciudad, Provincia, Rol)
                            OUTPUT INSERTED.Id_Usuario
                            VALUES 
                                (@Email, @Contrasenia, @Telefono, @Fecha_Registro, @Nombre_Comercial, @CIF, @Persona_Contacto, @Direccion, @Codigo_Postal, @Ciudad, @Provincia, @Rol);";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Email", hosteleria.Email);
                command.Parameters.AddWithValue("@Contrasenia", hosteleria.Password);
                command.Parameters.AddWithValue("@Telefono", hosteleria.Telefono);
                command.Parameters.AddWithValue("@Fecha_Registro", hosteleria.Fecha_Registro);
                command.Parameters.AddWithValue("@Nombre_Comercial", hosteleria.Nombre_Comercial);
                command.Parameters.AddWithValue("@CIF", hosteleria.CIF);
                command.Parameters.AddWithValue("@Persona_Contacto", hosteleria.Persona_Contacto);
                command.Parameters.AddWithValue("@Direccion", hosteleria.Direccion);
                command.Parameters.AddWithValue("@Codigo_Postal", hosteleria.Codigo_Postal);
                command.Parameters.AddWithValue("@Ciudad", hosteleria.Ciudad);
                command.Parameters.AddWithValue("@Provincia", hosteleria.Provincia);
                command.Parameters.AddWithValue("@Rol", hosteleria.Rol.ToString());

                var newUserId = Convert.ToInt32(await command.ExecuteScalarAsync());

                string queryHosteleria = @"INSERT INTO Hosteleria 
                                                (Id_Usuario, Tipo_Establecimiento, Horario_Apertura, Horario_Cierre, Latitud, Longitud)
                                            VALUES 
                                                (@Id_Usuario, @Tipo_Establecimiento, @Horario_Apertura, @Horario_Cierre, @Latitud, @Longitud)";

                using (var commandHosteleria = new SqlCommand(queryHosteleria, connection))
                {
                    commandHosteleria.Parameters.AddWithValue("@Id_Usuario", newUserId);
                    commandHosteleria.Parameters.AddWithValue("@Tipo_Establecimiento", hosteleria.Tipo_Establecimiento.ToString());
                    commandHosteleria.Parameters.AddWithValue("@Horario_Apertura", hosteleria.Horario_Apertura);
                    commandHosteleria.Parameters.AddWithValue("@Horario_Cierre", hosteleria.Horario_Cierre);
                    commandHosteleria.Parameters.AddWithValue("@Latitud", hosteleria.Latitud);
                    commandHosteleria.Parameters.AddWithValue("@Longitud", hosteleria.Longitud);
                    await commandHosteleria.ExecuteNonQueryAsync();
                }

                return newUserId;
            }
        }
    }

    public async Task UpdateAsync(Hosteleria hosteleria)
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"UPDATE Usuario SET 
                            Email = @Email,
                            Contrasenia = @Contrasenia,
                            Telefono = @Telefono,
                            Nombre_Comercial = @Nombre_Comercial,
                            CIF = @CIF,
                            Persona_Contacto = @Persona_Contacto,
                            Direccion = @Direccion,
                            Codigo_Postal = @Codigo_Postal,
                            Ciudad = @Ciudad,
                            Provincia = @Provincia,
                            Rol = @Rol
                        WHERE Id_Usuario = @Id_Usuario";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id_Usuario", hosteleria.Id_Usuario);
                    command.Parameters.AddWithValue("@Email", hosteleria.Email);
                    command.Parameters.AddWithValue("@Contrasenia", hosteleria.Password);
                    command.Parameters.AddWithValue("@Telefono", hosteleria.Telefono);
                    command.Parameters.AddWithValue("@Nombre_Comercial", hosteleria.Nombre_Comercial);
                    command.Parameters.AddWithValue("@CIF", hosteleria.CIF);
                    command.Parameters.AddWithValue("@Persona_Contacto", hosteleria.Persona_Contacto);
                    command.Parameters.AddWithValue("@Direccion", hosteleria.Direccion);
                    command.Parameters.AddWithValue("@Codigo_Postal", hosteleria.Codigo_Postal);
                    command.Parameters.AddWithValue("@Ciudad", hosteleria.Ciudad);
                    command.Parameters.AddWithValue("@Provincia", hosteleria.Provincia);
                    command.Parameters.AddWithValue("@Rol", hosteleria.Rol.ToString());

                    await command.ExecuteNonQueryAsync();
                }

                string queryHosteleria = @"UPDATE Hosteleria SET
                                            Tipo_Establecimiento = @Tipo_Establecimiento,
                                            Horario_Apertura = @Horario_Apertura,
                                            Horario_Cierre = @Horario_Cierre,
                                            Latitud = @Latitud,
                                            Longitud = @Longitud
                                        WHERE Id_Usuario = @Id_Usuario";

                using (var commandHosteleria = new SqlCommand(queryHosteleria, connection))
                {
                    commandHosteleria.Parameters.AddWithValue("@Id_Usuario", hosteleria.Id_Usuario);
                    commandHosteleria.Parameters.AddWithValue("@Tipo_Establecimiento", hosteleria.Tipo_Establecimiento.ToString());
                    commandHosteleria.Parameters.AddWithValue("@Horario_Apertura", hosteleria.Horario_Apertura);
                    commandHosteleria.Parameters.AddWithValue("@Horario_Cierre", hosteleria.Horario_Cierre);
                    commandHosteleria.Parameters.AddWithValue("@Latitud", hosteleria.Latitud);
                    commandHosteleria.Parameters.AddWithValue("@Longitud", hosteleria.Longitud);

                    await commandHosteleria.ExecuteNonQueryAsync();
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

            string query = @"DELETE FROM Usuario WHERE Id_Usuario = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<bool> ExisteHosteleriaAsync(int idUsuario)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT COUNT(*)
                                FROM Hosteleria
                                WHERE Id_Usuario = @Id_Usuario";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id_Usuario", idUsuario);

                int result = Convert.ToInt32(await command.ExecuteScalarAsync());
                return result > 0;
            }
        }
    }

    public async Task<IEnumerable<HosteleriaEstadisticasDtoOut>> GetEstadisticasAsync()
    {
        List<HosteleriaEstadisticasDtoOut> lista = new List<HosteleriaEstadisticasDtoOut>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Select u.Id_Usuario, u.Nombre_Comercial,
                                ISNULL(p.Total_Platos, 0) AS Total_Platos,
                                ISNULL(p.Total_Raciones_Ofrecidas, 0) AS Total_Raciones_Ofrecidas,
                                ISNULL(p.Total_Raciones_Rescatadas, 0) AS Total_Raciones_Rescatadas,
                                ISNULL(p.Stock_Platos_Disponible, 0) AS Stock_Platos_Disponible,
                                ISNULL(ld.Total_Lotes, 0) AS Total_Lotes,
                                ISNULL(ld.Total_Lotes_Ofrecidos, 0) AS Total_Lotes_Ofrecidos,
                                ISNULL(ld.Total_Lotes_Rescatados, 0) AS Total_Lotes_Rescatados,
                                ISNULL(ld.Stock_Lotes_Disponible, 0) AS Stock_Lotes_Disponible
                                FROM Hosteleria h
                                INNER JOIN Usuario u ON h.Id_Usuario = u.Id_Usuario
                                LEFT JOIN (
                                    SELECT UsuarioHosteleria_Id,
                                    COUNT(Id_Plato) AS Total_Platos,
                                    SUM(Cantidad_Inicial) AS Total_Raciones_Ofrecidas,
                                    SUM(Cantidad_Inicial - Cantidad_Stock) AS Total_Raciones_Rescatadas,
                                    SUM(Cantidad_Stock) AS Stock_Platos_Disponible
                                FROM Plato
                                GROUP BY UsuarioHosteleria_Id
                                ) p ON h.Id_Usuario = p.UsuarioHosteleria_Id
                                LEFT JOIN (
                                    SELECT UsuarioHosteleria_Id,
                                        COUNT(Id_LoteDespensa) AS Total_Lotes,
                                        SUM(Cantidad_Inicial) AS Total_Lotes_Ofrecidos,
                                        SUM(Cantidad_Inicial - Cantidad_Stock) AS Total_Lotes_Rescatados,
                                        SUM(Cantidad_Stock) AS Stock_Lotes_Disponible
                                    FROM Lote_Despensa
                                    GROUP BY UsuarioHosteleria_Id
                                ) ld ON h.Id_Usuario = ld.UsuarioHosteleria_Id
                                ORDER BY Total_Raciones_Rescatadas DESC";
            
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while(await reader.ReadAsync())
                    {
                        lista.Add(new HosteleriaEstadisticasDtoOut
                        {
                            Id_Usuario = Convert.ToInt32(reader["Id_Usuario"]),
                            Nombre_Comercial = Convert.ToString(reader["Nombre_Comercial"]),
                            Total_Platos = Convert.ToInt32(reader["Total_Platos"]),
                            Total_Raciones_Ofrecidas = Convert.ToInt32(reader["Total_Raciones_Ofrecidas"]),
                            Total_Raciones_Rescatadas = Convert.ToInt32(reader["Total_Raciones_Rescatadas"]),
                            Stock_Platos_Disponible = Convert.ToInt32(reader["Stock_Platos_Disponible"]),
                            Total_Lotes = Convert.ToInt32(reader["Total_Lotes"]),
                            Total_Lotes_Ofrecidos = Convert.ToInt32(reader["Total_Lotes_Ofrecidos"]),
                            Total_Lotes_Rescatados = Convert.ToInt32(reader["Total_Lotes_Rescatados"]),
                            Stock_Lotes_Disponible = Convert.ToInt32(reader["Stock_Lotes_Disponible"])
                        });
                    }
                }
            }
        }
        return lista;
    }
}