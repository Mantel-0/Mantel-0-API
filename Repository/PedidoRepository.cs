using Mantel0API.Models;
using Mantel0API.Enums;
using Microsoft.Data.SqlClient;
using System.ComponentModel;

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
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Pedido, p.UsuarioOrganizacion_Id, p.Fecha_Hora, p.Estado
                            FROM Pedido";
            
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var pedido = new Pedido
                        {
                            Id_Pedido = Convert.ToInt32(reader["Id_Pedido"]),
                            UsuarioOrganizacion_Id = Convert.ToInt32(reader["UsuarioOrganizacion_Id"]),
                            Fecha_Hora = Convert.ToDateTime(reader["Fecha_Hora"]),
                            Estado = Enum.Parse<EstadoPedidoEnum>(Convert.ToString(reader["Estado"]))
                        };

                        listaPedidos.Add(pedido);
                    }
                }
            }
        }

        return listaPedidos;
    }

    public async Task<Pedido> GetByIdAsync(int id)
    {
        Pedido pedido = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"SELECT p.Id_Pedido, p.UsuarioOrganizacion_Id, p.Fecha_Hora, p.Estado
                            FROM Pedido p
                            WHERE p.Id_Pedido = @Id";
            
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        pedido = new Pedido
                        {
                            Id_Pedido = Convert.ToInt32(reader["Id_Pedido"]),
                            UsuarioOrganizacion_Id = Convert.ToInt32(reader["UsuarioOrganizacion_Id"]),
                            Fecha_Hora = Convert.ToDateTime(reader["Fecha_Hora"]),
                            Estado = Enum.Parse<EstadoPedidoEnum>(Convert.ToString(reader["Estado"]))
                        };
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
                command.Parameters.AddWithValue("@UsuarioOrganizacion_Id", pedido.UsuarioOrganizacion_Id);
                command.Parameters.AddWithValue("@Fecha_Hora", pedido.Fecha_Hora);
                command.Parameters.AddWithValue("@Estado", pedido.Estado.ToString());

                return (int)(await command.ExecuteScalarAsync() ?? 0);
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
                    command.Parameters.AddWithValue("@UsuarioOrganizacion_Id", pedido.UsuarioOrganizacion_Id);
                    command.Parameters.AddWithValue("@Fecha_Hora", pedido.Fecha_Hora);
                    command.Parameters.AddWithValue("@Estado", pedido.Estado);

                    await command.ExecuteNonQueryAsync();
                }
            }
        } catch (SqlException ex)
        {
            Console.WriteLine($"Error Sql: {ex.Message}");
        }
    }

    public async Task DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"DELETE FROM Pedido WHERE Id_Pedido = @Id_Pedido";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id_Pedido", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}