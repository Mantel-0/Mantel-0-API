using Mantel0API.Enums;
using Mantel0API.Models;
using Microsoft.Data.SqlClient;

namespace Mantel0API.Repository;

public class LoteDespensaRepository : ILoteDespensaRepository
{
    private readonly string _connectionString;
    public LoteDespensaRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public async Task<IEnumerable<LoteDespensa>> GetAll()
    {
        List<LoteDespensa> listaLoteDespensa = new List<LoteDespensa>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Select 
                            ld.Id_LoteDespensa, ld.UsuarioHosteleria_Id, ld.Ingrediente_Id, ld.Nombre, ld.Cantidad_Inicial, ld.Cantidad_Stock, ld.Fecha_Limite, ld.Estado, 
                            h.Tipo_Establecimiento, h.Horario_Apertura, h.Horario_Cierre, h.Latitud, h.Longitud,
                            u.Email, u.Telefono, u.Fecha_Registro, u.Nombre_Comercial, u.CIF, u.Persona_Contacto, u.Direccion, u.Codigo_Postal, u.Ciudad, u.Provincia, u.Rol,
                            i.Nombre as NombreIngrediente, i.Descripcion as DescripcionIngrediente, i.Imagen as ImagenIngrediente,
                            a.Id_Alergeno, a.Nombre as NombreAlergeno, a.Descripcion as DescripcionAlergeno
                            from Lote_Despensa ld
                            inner join Hosteleria h on ld.UsuarioHosteleria_Id = h.Id_Usuario
                            inner join Usuario u on h.Id_Usuario = u.Id_Usuario
                            inner join Ingrediente i on ld.Ingrediente_Id = i.Id_Ingrediente
                            left join Tener_Alergenos ta on i.Id_Ingrediente = ta.Ingrediente_Id
                            left join Alergeno a on ta.Alergeno_Id = a.Id_Alergeno
                            order by ld.Id_LoteDespensa";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idLote = Convert.ToInt32(reader["Id_LoteDespensa"]);
                        LoteDespensa lote = listaLoteDespensa.FirstOrDefault(l => l.Id_LoteDespensa == idLote);

                        if (lote == null)
                        {
                            lote = new LoteDespensa
                            {
                                Id_LoteDespensa = idLote,
                                Hosteleria_Id = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                UsuarioHosteleria = new Hosteleria
                                {
                                    Id_Usuario = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                    Email = Convert.ToString(reader["Email"]) ?? "Null",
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
                                },
                                Ingrediente_Id = Convert.ToInt32(reader["Ingrediente_Id"]),
                                Ingrediente = new Ingrediente
                                {
                                    Id = Convert.ToInt32(reader["Ingrediente_Id"]),
                                    Nombre = Convert.ToString(reader["NombreIngrediente"]) ?? "Null",
                                    Descripcion = Convert.ToString(reader["DescripcionIngrediente"]) ?? "Null",
                                    Imagen = Convert.ToString(reader["ImagenIngrediente"]) ?? "Null"
                                },
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Cantidad_Inicial = Convert.ToInt32(reader["Cantidad_Inicial"]),
                                Cantidad_Stock = Convert.ToInt32(reader["Cantidad_Stock"]),
                                Fecha_Limite = Convert.ToDateTime(reader["Fecha_Limite"]),
                                Estado = Enum.Parse<EstadoLote>(Convert.ToString(reader["Estado"]) ?? "Null")
                            };

                            listaLoteDespensa.Add(lote);
                        }

                        if (reader["Id_Alergeno"] != DBNull.Value)
                        {
                            var alergeno = new Alergeno
                            {
                                Id = Convert.ToInt32(reader["Id_Alergeno"]),
                                Nombre = Convert.ToString(reader["NombreAlergeno"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["DescripcionAlergeno"]) ?? "Null",
                            };

                            lote.Ingrediente.Alergenos.Add(alergeno);
                        }
                    }
                }
            }
        }
        return listaLoteDespensa;
    }

    public async Task<LoteDespensa> GetById(int id)
    {
        LoteDespensa loteDespensa = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Select 
                            ld.Id_LoteDespensa, ld.UsuarioHosteleria_Id, ld.Ingrediente_Id, ld.Nombre, ld.Cantidad_Inicial, ld.Cantidad_Stock, ld.Fecha_Limite, ld.Estado, 
                            h.Tipo_Establecimiento, h.Horario_Apertura, h.Horario_Cierre, h.Latitud, h.Longitud,
                            u.Email, u.Telefono, u.Fecha_Registro, u.Nombre_Comercial, u.CIF, u.Persona_Contacto, u.Direccion, u.Codigo_Postal, u.Ciudad, u.Provincia, u.Rol,
                            i.Nombre as NombreIngrediente, i.Descripcion as DescripcionIngrediente, i.Imagen as ImagenIngrediente,
                            a.Id_Alergeno, a.Nombre as NombreAlergeno, a.Descripcion as DescripcionAlergeno
                            from Lote_Despensa ld
                            inner join Hosteleria h on ld.UsuarioHosteleria_Id = h.Id_Usuario
                            inner join Usuario u on h.Id_Usuario = u.Id_Usuario
                            inner join Ingrediente i on ld.Ingrediente_Id = i.Id_Ingrediente
                            left join Tener_Alergenos ta on i.Id_Ingrediente = ta.Ingrediente_Id
                            left join Alergeno a on ta.Alergeno_Id = a.Id_Alergeno
                            where id_LoteDespensa = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        if (loteDespensa == null)
                        {
                            loteDespensa = new LoteDespensa
                            {
                                Id_LoteDespensa = Convert.ToInt32(reader["Id_LoteDespensa"]),
                                Hosteleria_Id = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                UsuarioHosteleria = new Hosteleria
                                {
                                    Id_Usuario = Convert.ToInt32(reader["UsuarioHosteleria_Id"]),
                                    Email = Convert.ToString(reader["Email"]) ?? "Null",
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
                                },
                                Ingrediente_Id = Convert.ToInt32(reader["Ingrediente_Id"]),
                                Ingrediente = new Ingrediente
                                {
                                    Id = Convert.ToInt32(reader["Ingrediente_Id"]),
                                    Nombre = Convert.ToString(reader["NombreIngrediente"]) ?? "Null",
                                    Descripcion = Convert.ToString(reader["DescripcionIngrediente"]) ?? "Null",
                                    Imagen = Convert.ToString(reader["ImagenIngrediente"]) ?? "Null"
                                },
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Cantidad_Inicial = Convert.ToInt32(reader["Cantidad_Inicial"]),
                                Cantidad_Stock = Convert.ToInt32(reader["Cantidad_Stock"]),
                                Fecha_Limite = Convert.ToDateTime(reader["Fecha_Limite"]),
                                Estado = Enum.Parse<EstadoLote>(Convert.ToString(reader["Estado"]) ?? "Null")
                            };
                        }

                        if (reader["Id_Alergeno"] != DBNull.Value)
                        {
                            var alergeno = new Alergeno
                            {
                                Id = Convert.ToInt32(reader["Id_Alergeno"]),
                                Nombre = Convert.ToString(reader["NombreAlergeno"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["DescripcionAlergeno"]) ?? "Null",
                            };

                            loteDespensa.Ingrediente.Alergenos.Add(alergeno);
                        }
                    }
                }
            }
        }

        return loteDespensa;
    }
    public async Task<int> Add(LoteDespensa loteDespensa)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"Insert into Lote_Despensa
                            (UsuarioHosteleria_Id, Ingrediente_Id, Nombre, Cantidad_Inicial, Cantidad_Stock, Fecha_Limite, Estado)
                            OUTPUT INSERTED.Id_LoteDespensa
                            values
                            (@UsuarioHosteleria_Id, @Ingrediente_Id, @Nombre, @Cantidad_Inicial, @Cantidad_Stock, @Fecha_Limite, @Estado)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UsuarioHosteleria_Id", loteDespensa.Hosteleria_Id);
                command.Parameters.AddWithValue("@Ingrediente_Id", loteDespensa.Ingrediente_Id);
                command.Parameters.AddWithValue("@Nombre", loteDespensa.Nombre);
                command.Parameters.AddWithValue("@Cantidad_Inicial", loteDespensa.Cantidad_Inicial);
                command.Parameters.AddWithValue("@Cantidad_Stock", loteDespensa.Cantidad_Stock);
                command.Parameters.AddWithValue("@Fecha_Limite", loteDespensa.Fecha_Limite);
                command.Parameters.AddWithValue("@Estado", loteDespensa.Estado.ToString());

                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
        }
    }

    public async Task Update(LoteDespensa loteDespensa)
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"Update Lote_Despensa set
                                UsuarioHosteleria_Id = @UsuarioHosteleria_Id,
                                Ingrediente_Id = @Ingrediente_Id,
                                Nombre = @Nombre,
                                Cantidad_Inicial = @Cantidad_Inicial,
                                Cantidad_Stock = @Cantidad_Stock,
                                Fecha_Limite = @Fecha_Limite,
                                Estado = @Estado
                                where Id_LoteDespensa = @Id_LoteDespensa";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id_LoteDespensa", loteDespensa.Id_LoteDespensa);
                    command.Parameters.AddWithValue("@UsuarioHosteleria_Id", loteDespensa.Hosteleria_Id);
                    command.Parameters.AddWithValue("@Ingrediente_Id", loteDespensa.Ingrediente_Id);
                    command.Parameters.AddWithValue("@Nombre", loteDespensa.Nombre);
                    command.Parameters.AddWithValue("@Cantidad_Inicial", loteDespensa.Cantidad_Inicial);
                    command.Parameters.AddWithValue("@Cantidad_Stock", loteDespensa.Cantidad_Stock);
                    command.Parameters.AddWithValue("@Fecha_Limite", loteDespensa.Fecha_Limite);
                    command.Parameters.AddWithValue("@Estado", loteDespensa.Estado.ToString());

                    await command.ExecuteNonQueryAsync();
                }
            }
        } catch(SqlException ex)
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
            
            string query ="Delete from Lote_Despensa where Id_LoteDespensa = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}