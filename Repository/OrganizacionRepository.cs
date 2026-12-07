using Mantel0API.Enums;
using Mantel0API.Models;
using Microsoft.Data.SqlClient;

namespace Mantel0API.Repository;

public class OrganizacionRepository : IOrganizacionRepository
{
    private readonly string _connectionString;

    public OrganizacionRepository(string connectionString)
    {
        this._connectionString = connectionString;
    }
    public async Task<IEnumerable<Organizacion>> GetAll()
    {
        var listaOrganizaciones = new List<Organizacion>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"Select u.Id_Usuario, u.Email, u.Contrasenia, u.Telefono, u.Fecha_Registro, u.Nombre_Comercial, u.CIF, u.Persona_Contacto, u.Direccion,
                            u.Codigo_Postal, u.Ciudad, u.Provincia, u.Rol, o.Numero_Registro_Asociaciones, o.Tipo_Entidad, o.Numero_Beneficiarios
                            FROM Usuario u
                            INNER JOIN Organizacion o
                            ON u.Id_Usuario = o.Id_Usuario";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var organizacion = new Organizacion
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
                            NumeroRegistroAsociaciones = Convert.ToString(reader["Numero_Registro_Asociaciones"]),
                            TipoEntidad = Enum.Parse<TipoEntidadEnum>(Convert.ToString(reader["Tipo_Entidad"])),
                            NumeroBeneficiarios = Convert.ToInt32(reader["Numero_Beneficiarios"])
                        };
                        listaOrganizaciones.Add(organizacion);
                    }
                }
            }
        }
        return listaOrganizaciones;
    }

    public async Task<Organizacion> GetById(int id)
    {
        Organizacion organizacion = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Select u.Id_Usuario, u.Email, u.Contrasenia, u.Telefono, u.Fecha_Registro, u.Nombre_Comercial, u.CIF, u.Persona_Contacto, u.Direccion,
                            u.Codigo_Postal, u.Ciudad, u.Provincia, u.Rol, o.Numero_Registro_Asociaciones, o.Tipo_Entidad, o.Numero_Beneficiarios
                            FROM Usuario u
                            INNER JOIN Organizacion o
                            ON u.Id_Usuario = o.Id_Usuario
                            where u.Id_Usuario = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        organizacion = new Organizacion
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
                            NumeroRegistroAsociaciones = Convert.ToString(reader["Numero_Registro_Asociaciones"]),
                            TipoEntidad = Enum.Parse<TipoEntidadEnum>(Convert.ToString(reader["Tipo_Entidad"])),
                            NumeroBeneficiarios = Convert.ToInt32(reader["Numero_Beneficiarios"])
                        };
                    }
                }
            }
        }

        return organizacion;
    }
    public async Task<int> Add(Organizacion organizacion)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Insert into Usuario
                                (Email, Contrasenia, Telefono, Fecha_Registro, Nombre_Comercial, CIF, Persona_Contacto, Direccion, Codigo_Postal, Ciudad, Provincia, Rol)
                            output inserted.Id_Usuario
                            values
                                (@Email, @Contrasenia, @Telefono, @Fecha_Registro, @Nombre_Comercial, @CIF, @Persona_Contacto, @Direccion, @Codigo_Postal, @Ciudad, @Provincia, @Rol)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Email", organizacion.Email);
                command.Parameters.AddWithValue("@Contrasenia", organizacion.Password);
                command.Parameters.AddWithValue("@Telefono", organizacion.Telefono);
                command.Parameters.AddWithValue("@Fecha_Registro", organizacion.Fecha_Registro);
                command.Parameters.AddWithValue("@Nombre_Comercial", organizacion.Nombre_Comercial);
                command.Parameters.AddWithValue("@CIF", organizacion.CIF);
                command.Parameters.AddWithValue("@Persona_Contacto", organizacion.Persona_Contacto);
                command.Parameters.AddWithValue("@Direccion", organizacion.Direccion);
                command.Parameters.AddWithValue("@Codigo_Postal", organizacion.Codigo_Postal);
                command.Parameters.AddWithValue("@Ciudad", organizacion.Ciudad);
                command.Parameters.AddWithValue("@Provincia", organizacion.Provincia);
                command.Parameters.AddWithValue("@Rol", organizacion.Rol.ToString());

                var newUserId = Convert.ToInt32(await command.ExecuteScalarAsync());

                string queryOrganizacion = @"Insert into Organizacion
                                                (Id_Usuario, Numero_Registro_Asociaciones, Tipo_Entidad, Numero_Beneficiarios)
                                            values (@Id_Usuario, @Numero_Registro_Asociaciones, @Tipo_Entidad, @Numero_Beneficiarios)";

                using (var commandOrganizacion = new SqlCommand(queryOrganizacion, connection))
                {
                    commandOrganizacion.Parameters.AddWithValue("@Id_Usuario", newUserId);
                    commandOrganizacion.Parameters.AddWithValue("@Numero_Registro_Asociaciones", organizacion.NumeroRegistroAsociaciones);
                    commandOrganizacion.Parameters.AddWithValue("@Tipo_Entidad", organizacion.TipoEntidad.ToString());
                    commandOrganizacion.Parameters.AddWithValue("@Numero_Beneficiarios", organizacion.NumeroBeneficiarios);
                    await commandOrganizacion.ExecuteNonQueryAsync();
                }

                return newUserId;
            }
        }
    }

    public async Task Update(Organizacion organizacion)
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
                    command.Parameters.AddWithValue("@Id_Usuario", organizacion.Id_Usuario);
                    command.Parameters.AddWithValue("@Email", organizacion.Email);
                    command.Parameters.AddWithValue("@Contrasenia", organizacion.Password);
                    command.Parameters.AddWithValue("@Telefono", organizacion.Telefono);
                    command.Parameters.AddWithValue("@Fecha_Registro", organizacion.Fecha_Registro);
                    command.Parameters.AddWithValue("@Nombre_Comercial", organizacion.Nombre_Comercial);
                    command.Parameters.AddWithValue("@CIF", organizacion.CIF);
                    command.Parameters.AddWithValue("@Persona_Contacto", organizacion.Persona_Contacto);
                    command.Parameters.AddWithValue("@Direccion", organizacion.Direccion);
                    command.Parameters.AddWithValue("@Codigo_Postal", organizacion.Codigo_Postal);
                    command.Parameters.AddWithValue("@Ciudad", organizacion.Ciudad);
                    command.Parameters.AddWithValue("@Provincia", organizacion.Provincia);
                    command.Parameters.AddWithValue("@Rol", organizacion.Rol.ToString());

                    await command.ExecuteNonQueryAsync();

                    string queryOrganizacion = @"Update Organizacion set
                                                    Numero_Registro_Asociaciones = @Numero_Registro_Asociaciones,
                                                    Tipo_Entidad = @Tipo_Entidad,
                                                    Numero_Beneficiarios = @Numero_Beneficiarios
                                                where Id_Usuario = @Id_Usuario";

                    using (var commandOrganizacion = new SqlCommand(queryOrganizacion, connection))
                    {
                        commandOrganizacion.Parameters.AddWithValue("@Id_Usuario", organizacion.Id_Usuario);
                        commandOrganizacion.Parameters.AddWithValue("@Numero_Registro_Asociaciones", organizacion.NumeroRegistroAsociaciones);
                        commandOrganizacion.Parameters.AddWithValue("@Tipo_Entidad", organizacion.TipoEntidad.ToString());
                        commandOrganizacion.Parameters.AddWithValue("@Numero_Beneficiarios", organizacion.NumeroBeneficiarios);

                        await commandOrganizacion.ExecuteNonQueryAsync();
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Error sql: {ex.Message}");
        }
    }

    public async Task Delete(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Delete from Usuario where Id_Usuario=@Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task<bool> ExisteOrganizacionAsync(int idUsuario)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT COUNT(*)
                            FROM Organizacion
                            WHERE Id_Usuario = @Id_Usuario";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id_Usuario", idUsuario);

                int result = Convert.ToInt32(await command.ExecuteScalarAsync());
                return result > 0;
            }
        }
    }

    public async Task<IEnumerable<OrganizacionEstadisticasDtoOut>> GetEstadisticasAsync()
    {
        List<OrganizacionEstadisticasDtoOut> lista = new List<OrganizacionEstadisticasDtoOut>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query= @"SELECT o.Tipo_Entidad,
                            COUNT(o.Id_Usuario) AS Total_Organizaciones,
                            ISNULL(SUM(o.Numero_Beneficiarios), 0) AS Total_Beneficiarios
                            FROM Organizacion o
                            GROUP BY o.Tipo_Entidad
                            ORDER BY Total_Beneficiarios DESC";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while(await reader.ReadAsync())
                    {
                        lista.Add(new OrganizacionEstadisticasDtoOut
                        {
                            TipoEntidadEnum = Enum.Parse<TipoEntidadEnum>(Convert.ToString(reader["Tipo_Entidad"])),
                            Total_Organizaciones = Convert.ToInt32(reader["Total_Organizaciones"]),
                            Total_Beneficiarios = Convert.ToInt32(reader["Total_Beneficiarios"])
                        });
                    }
                }
            }
        }

        return lista;
    }
}