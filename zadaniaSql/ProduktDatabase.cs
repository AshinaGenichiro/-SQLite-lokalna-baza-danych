using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace zadaniaSql
{
    public class ProduktDatabase
    {
        SQLiteAsyncConnection database;

        async Task Init()
        {
            if (database is not null) return;
            database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            await database.CreateTableAsync<Produkt>();
        }

        public async Task<List<Produkt>> PobierzWszystkieAsync()
        {
            await Init();
            return await database.Table<Produkt>().ToListAsync();
        }

        public async Task<int> ZapiszAsync(Produkt produkt)
        {
            await Init();
            if (produkt.Id != 0)
                return await database.UpdateAsync(produkt);
            else
                return await database.InsertAsync(produkt);
        }

        public async Task UsunKupioneAsync()
        {
            await Init();
            var kupione = await database.Table<Produkt>().Where(p => p.CzyKupiony).ToListAsync();
            foreach (var p in kupione)
            {
                await database.DeleteAsync(p);
            }
        }
    }
}