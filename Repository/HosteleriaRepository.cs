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

    public async Task<List<Hosteleria>> GetAllAsync()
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
                            Id = Convert.ToInt32(reader["Id_Usuario"]),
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
                            Rol = Enum.Parse<Rol>(Convert.ToString(reader["Rol"])),
                            Tipo_Establecimiento = Enum.Parse<TipoEstablecimiento>(Convert.ToString(reader["Tipo_Establecimiento"])),
                            Horario_Apertura = Convert.ToString(reader["Horario_Apertura"]) ?? "Null",
                            Horario_Cierre = Convert.ToString(reader["Horario_Cierre"]) ?? "Null",
                            Latitud = Convert.ToInt32(reader["Latitud"]),
                            Longitud = Convert.ToInt32(reader["Longitud"])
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

        using(var connection = new SqlConnection(_connectionString))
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
                            Id = Convert.ToInt32(reader["Id_Usuario"]),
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
                            Rol = Enum.Parse<Rol>(Convert.ToString(reader["Rol"])),
                            Tipo_Establecimiento = Enum.Parse<TipoEstablecimiento>(Convert.ToString(reader["Tipo_Establecimiento"])),
                            Horario_Apertura = Convert.ToString(reader["Horario_Apertura"]) ?? "Null",
                            Horario_Cierre = Convert.ToString(reader["Horario_Cierre"]) ?? "Null",
                            Latitud = Convert.ToInt32(reader["Latitud"]),
                            Longitud = Convert.ToInt32(reader["Longitud"])
                        };
                    }
                }
            }
        }
        return hosteleria;
    }

    public async Task AddAsync(Hosteleria hosteleria)
    {
        throw new NotImplementedException();
    }

    public async Task UpdateAsync(Hosteleria hosteleria)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    
}