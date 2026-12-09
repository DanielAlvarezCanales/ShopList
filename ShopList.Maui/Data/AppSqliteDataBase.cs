using Microsoft.Data.Sqlite;
using ShopList.Maui.Models;

namespace ShopList.Maui.Data
{
    public static class AppSqliteDataBase
    {
        private const string DatabaseName = "ShopList.db3";
        private static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseName);

        public static async Task InicializeDataBaseAsync()
        {
            //Proposito: Crear la base de datos si no existe
            using var connection = new SqliteConnection($"Data Source={DatabasePath}");

            await connection.OpenAsync();
            //Creamos la tabla de base de datos
            using var query = connection.CreateCommand();
            query.CommandText =
                @"CREATE TABLE IF NOT EXISTS ShopListItems
                    (
                    Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    Nombre NVARCHAR(64) NOT NULL,
                    Cantidad INTEGER NOT NULL DEFAULT(1), 
                    Comprado INTEGER NOT NULL DEFAULT(0)
                    );";

            await query.ExecuteNonQueryAsync();

            //Cerramos la conexion
            await connection.CloseAsync();

            //Eliminamos la conexion
            await connection.DisposeAsync();
        }

        public static async Task<IEnumerable<ShopListItem>> GetAllAsync()
        {
            using var connection = new SqliteConnection($"Data Source={DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();


            query.CommandText = "SELECT * FROM ShopListItems;";
            var reader = await query.ExecuteReaderAsync();
            var items = new List<ShopListItem>();
            while (await reader.ReadAsync())
            {
                var item = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0? false : true,
                };
                items.Add(item);
            }
            return items;
        }

        public async static Task AddAsync(ShopListItem item)
        {
            using var connection = new SqliteConnection($"Data Source={DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();

            query.CommandText = @"INSERT INTO ShopListItems
                (Nombre, Cantidad, Comprado)
                VALUES($nombre, $cantidad, $comprado);";

            query.Parameters.AddWithValue("$nombre", item.Nombre);
            query.Parameters.AddWithValue("$cantidad", item.Cantidad);
            query.Parameters.AddWithValue("$comprado", item.Comprado);
            await query.ExecuteNonQueryAsync();
        }

        public async static Task DeleteAsync(ShopListItem item)
        {
            using var connection = new SqliteConnection($"Data Source={DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();

            query.CommandText = @"DELETE FROM ShopListItems
                WHERE Id = $id;";
            
            query.Parameters.AddWithValue("$id", item.Id);
            await query.ExecuteNonQueryAsync();

        }
    }
}
