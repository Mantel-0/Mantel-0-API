using Mantel0API.Models;
using Mantel0API.Enums;
using Microsoft.Data.SqlClient;

namespace Mantel0API.Repository;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString;

    public PedidoRepository(string connectionString)
    {
        this._connectionString = connectionString;
    }

    public async Task<IEnumerable<Pedido>> GetAllAsync()
    {
        var listaPedidos = new List<Pedido>();

        var pedidos = new Dictionary<int, Pedido>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Pedido, p.UsuarioOrganizacion_Id, p.Fecha_Hora, p.Estado, 
                            u.Id_Usuario, u.Email, u.Contrasenia, u.Telefono, u.Fecha_Registro, u.Nombre_Comercial, u.CIF, u.Persona_Contacto, u.Direccion, u.Codigo_Postal, u.Ciudad, u.Provincia, u.Rol, 
                            o.Numero_Registro_Asociaciones, o.Tipo_Entidad, o.Numero_Beneficiarios,
                            l.Pedido_Id, l.Plato_Id, l.Cantidad,
                            lpl.Pedido_Id PedidoIdLote, lpl.LoteDespensa_Id, lpl.Cantidad as CantidadLote
                            FROM Pedido p
                            INNER JOIN Organizacion o 
                                ON p.UsuarioOrganizacion_Id = o.Id_Usuario
                            INNER JOIN Usuario u 
                                ON o.Id_Usuario = u.Id_Usuario
                            LEFT JOIN Linea_Pedido_Plato l
                                ON p.Id_Pedido = l.Pedido_Id
                            LEFT JOIN Linea_Pedido_Lote lpl
                                ON p.Id_Pedido = lpl.Pedido_Id
                            ORDER BY p.Id_Pedido";

            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idPedido = Convert.ToInt32(reader["Id_Pedido"]);
                        if (!pedidos.ContainsKey(idPedido))
                        {
                            var pedido = new Pedido
                            {
                                Id_Pedido = Convert.ToInt32(reader["Id_Pedido"]),
                                UsuarioOrganizacion = new Organizacion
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

                                    NumeroRegistroAsociaciones = Convert.ToString(reader["Numero_Registro_Asociaciones"]) ?? "Null",
                                    TipoEntidad = Enum.Parse<TipoEntidadEnum>(Convert.ToString(reader["Tipo_Entidad"])),
                                    NumeroBeneficiarios = Convert.ToInt32(reader["Numero_Beneficiarios"])
                                },
                                Fecha_Hora = Convert.ToDateTime(reader["Fecha_Hora"]),
                                Estado = Enum.Parse<EstadoPedidoEnum>(Convert.ToString(reader["Estado"])),

                                ListaPedidosPlatos = new List<LineaPedidoPlato>(),
                                ListaPedidosLoteDespensa = new List<LineaPedidoLote>()
                            };

                            pedidos.Add(idPedido, pedido);
                        }

                        if (reader["Pedido_Id"] != DBNull.Value)
                        {
                            int platoId = Convert.ToInt32(reader["Plato_Id"]);
                            if (!pedidos[idPedido].ListaPedidosPlatos.Any(plato => plato.Plato_Id == platoId))
                            {
                                LineaPedidoPlato lineaPedido = new LineaPedidoPlato
                                {
                                    Pedido_Id = Convert.ToInt32(reader["Pedido_Id"]),
                                    Plato_Id = Convert.ToInt32(reader["Plato_Id"]),
                                    Cantidad = Convert.ToInt32(reader["Cantidad"])
                                };

                                pedidos[idPedido].ListaPedidosPlatos.Add(lineaPedido);
                            }
                        }

                        if (reader["PedidoIdLote"] != DBNull.Value)
                        {
                            int loteId = Convert.ToInt32(reader["LoteDespensa_Id"]);
                            if (!pedidos[idPedido].ListaPedidosLoteDespensa.Any(lote => lote.LoteDespensa_Id == loteId))
                            {
                                LineaPedidoLote lineaPedidoLote = new LineaPedidoLote
                                {
                                    Pedido_Id = Convert.ToInt32(reader["PedidoIdLote"]),
                                    LoteDespensa_Id = Convert.ToInt32(reader["LoteDespensa_Id"]),
                                    Cantidad = Convert.ToInt32(reader["CantidadLote"])
                                };

                                pedidos[idPedido].ListaPedidosLoteDespensa.Add(lineaPedidoLote);
                            }
                        }
                    }
                }
            }
        }
        listaPedidos = pedidos.Values.ToList();

        return listaPedidos;
    }

    public async Task<Pedido> GetByIdAsync(int id)
    {
        Pedido pedido = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Pedido, p.UsuarioOrganizacion_Id, p.Fecha_Hora, p.Estado, 
                        u.Id_Usuario, u.Email, u.Contrasenia, u.Telefono, u.Fecha_Registro, u.Nombre_Comercial, u.CIF, u.Persona_Contacto, u.Direccion, u.Codigo_Postal, u.Ciudad, u.Provincia, u.Rol, 
                        o.Numero_Registro_Asociaciones, o.Tipo_Entidad, o.Numero_Beneficiarios,
                        l.Pedido_Id, l.Plato_Id, l.Cantidad,
                        lpl.Pedido_Id PedidoIdLote, lpl.LoteDespensa_Id, lpl.Cantidad as CantidadLote
                        FROM Pedido p
                        INNER JOIN Organizacion o 
                            ON p.UsuarioOrganizacion_Id = o.Id_Usuario
                        INNER JOIN Usuario u 
                            ON o.Id_Usuario = u.Id_Usuario
                        LEFT JOIN Linea_Pedido_Plato l
                            ON p.Id_Pedido = l.Pedido_Id
                        LEFT JOIN Linea_Pedido_Lote lpl
                                ON p.Id_Pedido = lpl.Pedido_Id
                        WHERE p.Id_Pedido = @Id
                        ORDER BY p.Id_Pedido";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        if (pedido == null)
                        {
                            pedido = new Pedido
                            {
                                Id_Pedido = Convert.ToInt32(reader["Id_Pedido"]),
                                UsuarioOrganizacion = new Organizacion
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
                                    NumeroRegistroAsociaciones = Convert.ToString(reader["Numero_Registro_Asociaciones"]) ?? "Null",
                                    TipoEntidad = Enum.Parse<TipoEntidadEnum>(Convert.ToString(reader["Tipo_Entidad"])),
                                    NumeroBeneficiarios = reader["Numero_Beneficiarios"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["Numero_Beneficiarios"])
                                },
                                Fecha_Hora = Convert.ToDateTime(reader["Fecha_Hora"]),
                                Estado = Enum.Parse<EstadoPedidoEnum>(Convert.ToString(reader["Estado"])),
                                ListaPedidosPlatos = new List<LineaPedidoPlato>(),
                                ListaPedidosLoteDespensa = new List<LineaPedidoLote>()
                            };
                        }

                        if (reader["Pedido_Id"] != DBNull.Value)
                        {
                            int platoId = Convert.ToInt32(reader["Plato_Id"]);
                            if (!pedido.ListaPedidosPlatos.Any(plato => plato.Plato_Id == platoId))
                            {
                                LineaPedidoPlato lineaPedido = new LineaPedidoPlato
                                {
                                    Pedido_Id = Convert.ToInt32(reader["Pedido_Id"]),
                                    Plato_Id = Convert.ToInt32(reader["Plato_Id"]),
                                    Cantidad = Convert.ToInt32(reader["Cantidad"])
                                };

                                pedido.ListaPedidosPlatos.Add(lineaPedido);
                            }
                        }

                        if (reader["PedidoIdLote"] != DBNull.Value)
                        {
                            int loteId = Convert.ToInt32(reader["LoteDespensa_Id"]);
                            if (!pedido.ListaPedidosLoteDespensa.Any(lote => lote.LoteDespensa_Id == loteId))
                            {
                                LineaPedidoLote lineaPedidoLote = new LineaPedidoLote
                                {
                                    Pedido_Id = Convert.ToInt32(reader["PedidoIdLote"]),
                                    LoteDespensa_Id = Convert.ToInt32(reader["LoteDespensa_Id"]),
                                    Cantidad = Convert.ToInt32(reader["CantidadLote"])
                                };

                                pedido.ListaPedidosLoteDespensa.Add(lineaPedidoLote);
                            }
                        }
                    }
                }
            }
        }

        return pedido;
    }

    public async Task<int> AddAsync(Pedido pedido)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"INSERT INTO Pedido
                                (UsuarioOrganizacion_Id, Fecha_Hora, Estado)
                            OUTPUT INSERTED.Id_Pedido
                            VALUES
                                (@UsuarioOrganizacion_Id, @Fecha_Hora, @Estado)";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UsuarioOrganizacion_Id", pedido.UsuarioOrganizacion.Id_Usuario);
                command.Parameters.AddWithValue("@Fecha_Hora", pedido.Fecha_Hora);
                command.Parameters.AddWithValue("@Estado", pedido.Estado.ToString());

                var newPedidoId = Convert.ToInt32(await command.ExecuteScalarAsync());

                foreach (LineaPedidoPlato linea in pedido.ListaPedidosPlatos)
                {
                    string queryLinea = @"INSERT INTO Linea_Pedido_Plato
                                            (Pedido_Id, Plato_Id, Cantidad)
                                            VALUES
                                            (@Pedido_Id, @Plato_Id, @Cantidad)";

                    using (var commandLinea = new SqlCommand(queryLinea, connection))
                    {
                        commandLinea.Parameters.AddWithValue("@Pedido_Id", newPedidoId);
                        commandLinea.Parameters.AddWithValue("@Plato_Id", linea.Plato_Id);
                        commandLinea.Parameters.AddWithValue("@Cantidad", linea.Cantidad);

                        await commandLinea.ExecuteNonQueryAsync();
                    }

                    string queryStockPlato = @"UPDATE Plato
                                                SET Cantidad_Stock = Cantidad_Stock - @Cantidad
                                                WHERE Id_Plato = @Plato_Id
                                                AND Cantidad_Stock >= @Cantidad";

                    using (var commandStockPlato = new SqlCommand(queryStockPlato, connection))
                    {
                        commandStockPlato.Parameters.AddWithValue("@Plato_Id", linea.Plato_Id);
                        commandStockPlato.Parameters.AddWithValue("@Cantidad", linea.Cantidad);

                        await commandStockPlato.ExecuteNonQueryAsync();
                    }
                }

                foreach (LineaPedidoLote linea in pedido.ListaPedidosLoteDespensa)
                {
                    string queryLinea = @"INSERT INTO Linea_Pedido_Lote
                                            (Pedido_Id, LoteDespensa_Id, Cantidad)
                                            VALUES
                                            (@Pedido_Id, @LoteDespensa_Id, @Cantidad)";

                    using (var commandLinea = new SqlCommand(queryLinea, connection))
                    {
                        commandLinea.Parameters.AddWithValue("@Pedido_Id", newPedidoId);
                        commandLinea.Parameters.AddWithValue("@LoteDespensa_Id", linea.LoteDespensa_Id);
                        commandLinea.Parameters.AddWithValue("@Cantidad", linea.Cantidad);

                        await commandLinea.ExecuteNonQueryAsync();
                    }

                    string queryStockLote = @"UPDATE Lote_Despensa
                                                SET Cantidad_Stock = Cantidad_Stock - @Cantidad
                                                WHERE Id_LoteDespensa = @LoteDespensa_Id
                                                AND Cantidad_Stock >= @Cantidad";

                    using (var commandStockLote = new SqlCommand(queryStockLote, connection))
                    {
                        commandStockLote.Parameters.AddWithValue("@LoteDespensa_Id", linea.LoteDespensa_Id);
                        commandStockLote.Parameters.AddWithValue("@Cantidad", linea.Cantidad);

                        await commandStockLote.ExecuteNonQueryAsync();
                    }
                }

                return newPedidoId;
            }
        }
    }

    public async Task UpdateAsync(Pedido pedido)
    {
        try
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = @"UPDATE Pedido SET
                                    UsuarioOrganizacion_Id = @UsuarioOrganizacion_Id,
                                    Fecha_Hora = @Fecha_Hora,
                                    Estado = @Estado
                                WHERE Id_Pedido = @Id_Pedido";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id_Pedido", pedido.Id_Pedido);
                    command.Parameters.AddWithValue("@UsuarioOrganizacion_Id", pedido.UsuarioOrganizacion.Id_Usuario);
                    command.Parameters.AddWithValue("@Fecha_Hora", pedido.Fecha_Hora);
                    command.Parameters.AddWithValue("@Estado", pedido.Estado.ToString());

                    await command.ExecuteNonQueryAsync();
                }

                //antes de borrar las lineas anteriores devolver la cantidad a sus correspondientes platos y lotes para que no haya errrores de stock negativo
                string queryDevolverPlatos = @"UPDATE p
                                                SET p.Cantidad_Stock = p.Cantidad_Stock + l.Cantidad
                                                FROM Plato p
                                                INNER JOIN Linea_Pedido_Plato l ON p.Id_Plato = l.Plato_Id
                                                WHERE l.Pedido_Id = @Pedido_Id";

                using (var commandDevolverPlatos = new SqlCommand(queryDevolverPlatos, connection))
                {
                    commandDevolverPlatos.Parameters.AddWithValue("@Pedido_Id", pedido.Id_Pedido);
                    await commandDevolverPlatos.ExecuteNonQueryAsync();
                }

                string queryDevolverLotes = @"UPDATE ld
                                                SET ld.Cantidad_Stock = ld.Cantidad_Stock + lpl.Cantidad
                                                FROM Lote_Despensa ld
                                                INNER JOIN Linea_Pedido_Lote lpl ON ld.Id_LoteDespensa = lpl.LoteDespensa_Id
                                                WHERE lpl.Pedido_Id = @Pedido_Id";

                using (var commandDevolverLotes = new SqlCommand(queryDevolverLotes, connection))
                {
                    commandDevolverLotes.Parameters.AddWithValue("@Pedido_Id", pedido.Id_Pedido);
                    await commandDevolverLotes.ExecuteNonQueryAsync();
                }

                string queryDeleteLineas = @"DELETE FROM Linea_Pedido_Plato WHERE Pedido_Id = @Pedido_Id
                                            DELETE FROM Linea_Pedido_Lote WHERE Pedido_Id = @Pedido_Id";

                using (var commandDelete = new SqlCommand(queryDeleteLineas, connection))
                {
                    commandDelete.Parameters.AddWithValue("@Pedido_Id", pedido.Id_Pedido);
                    await commandDelete.ExecuteNonQueryAsync();
                }

                foreach (LineaPedidoPlato linea in pedido.ListaPedidosPlatos)
                {
                    string queryLinea = @"INSERT INTO Linea_Pedido_Plato
                                            (Pedido_Id, Plato_Id, Cantidad)
                                        VALUES
                                            (@Pedido_Id, @Plato_Id, @Cantidad)";

                    using (var commandLinea = new SqlCommand(queryLinea, connection))
                    {
                        commandLinea.Parameters.AddWithValue("@Pedido_Id", pedido.Id_Pedido);
                        commandLinea.Parameters.AddWithValue("@Plato_Id", linea.Plato_Id);
                        commandLinea.Parameters.AddWithValue("@Cantidad", linea.Cantidad);

                        await commandLinea.ExecuteNonQueryAsync();
                    }

                    string queryStockPlato = @"UPDATE Plato
                                                SET Cantidad_Stock = Cantidad_Stock - @Cantidad
                                                WHERE Id_Plato = @Plato_Id
                                                AND Cantidad_Stock >= @Cantidad";

                    using (var commandStockPlato = new SqlCommand(queryStockPlato, connection))
                    {
                        commandStockPlato.Parameters.AddWithValue("@Plato_Id", linea.Plato_Id);
                        commandStockPlato.Parameters.AddWithValue("@Cantidad", linea.Cantidad);

                        await commandStockPlato.ExecuteNonQueryAsync();
                    }
                }

                foreach (LineaPedidoLote linea in pedido.ListaPedidosLoteDespensa)
                {
                    string queryLinea = @"INSERT INTO Linea_Pedido_Lote
                                            (Pedido_Id, LoteDespensa_Id, Cantidad)
                                            VALUES
                                            (@Pedido_Id, @LoteDespensa_Id, @Cantidad)";

                    using (var commandLinea = new SqlCommand(queryLinea, connection))
                    {
                        commandLinea.Parameters.AddWithValue("@Pedido_Id", pedido.Id_Pedido);
                        commandLinea.Parameters.AddWithValue("@LoteDespensa_Id", linea.LoteDespensa_Id);
                        commandLinea.Parameters.AddWithValue("@Cantidad", linea.Cantidad);

                        await commandLinea.ExecuteNonQueryAsync();
                    }

                    string queryStockLote = @"UPDATE Lote_Despensa
                                                SET Cantidad_Stock = Cantidad_Stock - @Cantidad
                                                WHERE Id_LoteDespensa = @LoteDespensa_Id
                                                AND Cantidad_Stock >= @Cantidad";

                    using (var commandStockLote = new SqlCommand(queryStockLote, connection))
                    {
                        commandStockLote.Parameters.AddWithValue("@LoteDespensa_Id", linea.LoteDespensa_Id);
                        commandStockLote.Parameters.AddWithValue("@Cantidad", linea.Cantidad);

                        await commandStockLote.ExecuteNonQueryAsync();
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

            //antes de borrar el pedido devolver la cantidad a sus correspondientes platos y lotes para que no haya errrores de stock negativo
            string queryDevolverPlatos = @"UPDATE p
                                                SET p.Cantidad_Stock = p.Cantidad_Stock + l.Cantidad
                                                FROM Plato p
                                                INNER JOIN Linea_Pedido_Plato l ON p.Id_Plato = l.Plato_Id
                                                WHERE l.Pedido_Id = @Pedido_Id";

            using (var commandDevolverPlatos = new SqlCommand(queryDevolverPlatos, connection))
            {
                commandDevolverPlatos.Parameters.AddWithValue("@Pedido_Id", id);
                await commandDevolverPlatos.ExecuteNonQueryAsync();
            }

            string queryDevolverLotes = @"UPDATE ld
                                                SET ld.Cantidad_Stock = ld.Cantidad_Stock + lpl.Cantidad
                                                FROM Lote_Despensa ld
                                                INNER JOIN Linea_Pedido_Lote lpl ON ld.Id_LoteDespensa = lpl.LoteDespensa_Id
                                                WHERE lpl.Pedido_Id = @Pedido_Id";

            using (var commandDevolverLotes = new SqlCommand(queryDevolverLotes, connection))
            {
                commandDevolverLotes.Parameters.AddWithValue("@Pedido_Id", id);
                await commandDevolverLotes.ExecuteNonQueryAsync();
            }

            string query = @"DELETE FROM Pedido WHERE Id_Pedido = @Id_Pedido";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id_Pedido", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}