using SQLite;
using CampeanAncaLusiaLab7.Models;

namespace CampeanAncaLusiaLab7.Data;

public class ShoppingListDatabase
{
    private SQLiteAsyncConnection? database;
    private readonly SemaphoreSlim initializationLock = new(1, 1);

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        await initializationLock.WaitAsync();

        try
        {
            if (database is not null)
                return database;

            var connection = new SQLiteAsyncConnection(
                Constants.DatabasePath,
                Constants.Flags);

            await connection.CreateTableAsync<ShopList>();
            database = connection;

            return database;
        }
        finally
        {
            initializationLock.Release();
        }
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return await GetShopListsAsync();

        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
            .Where(s => s.Description.Contains(text))
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
            .Where(s => s.ID == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();

        if (slist.ID != 0)
            return await db.UpdateAsync(slist);

        return await db.InsertAsync(slist);
    }

    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();

        return await db.DeleteAsync(slist);
    }
}