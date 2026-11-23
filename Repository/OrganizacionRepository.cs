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
                            Rol = Enum.Parse<Rol>(Convert.ToString(reader["Rol"])),
                            NumeroRegistroAsociaciones = Convert.ToString(reader["Numero_Registro_Asociaciones"]),
                            TipoEntidad = Enum.Parse<TipoEntidad>(Convert.ToString(reader["Tipo_Entidad"])),
                            NumeroBeneficiarios = Convert.ToInt32(reader["Numero_Beneficiarios"])
                        };
                        listaOrganizaciones.Add(organizacion);
                    }
                }
            }
        }
        return listaOrganizaciones;
    }
    public Task<int> Add(OrganizacionDtoIn organizacion)
    {
        throw new NotImplementedException();
    }

    public Task Delete(int id)
    {
        throw new NotImplementedException();
    }



    public Task<Organizacion> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task InicializarDatos()
    {
        throw new NotImplementedException();
    }

    public Task Update(OrganizacionDtoIn organizacion)
    {
        throw new NotImplementedException();
    }
}