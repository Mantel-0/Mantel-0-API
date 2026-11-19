using Mantel0API.Models;
using Microsoft.Data.SqlClient;

namespace Mantel0API.Repository;

public class AlergenoRepository : IAlergenoRepository
{
    private readonly string _connectionString;

    public async Task<IEnumerable<Alergeno>> GetAll()
    {
        var alergenos = new List<Alergeno>();
        using(var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "Select * from Alergeno";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while(await reader.ReadAsync())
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

    public AlergenoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Task<int> Add(Alergeno alergeno)
    {
        throw new NotImplementedException();
    }

    public Task Delete(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Alergeno> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task Update(Alergeno alergeno)
    {
        throw new NotImplementedException();
    }
}