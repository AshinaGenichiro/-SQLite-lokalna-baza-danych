using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace zadaniaSql
{
    public class NotatkaDatabase
    {
        SQLiteAsyncConnection database;
        async Task Init()
        {
            if (database is not null)
                return;
            database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            await database.CreateTableAsync<Notatka>();
        }
        public async Task<List<Notatka>> PobierzWszystkieAsync()
        {
            await Init();
            return await database.Table<Notatka>().ToListAsync();
        }
        public async Task<int> ZapiszAsync(Notatka notatka)
        {
            await Init();

            if (notatka.Id != 0)
            {
                return await database.UpdateAsync(notatka);
            }
            else
            {
                return await database.InsertAsync(notatka);
            }
        }
       public async Task<int> UsunNotatkeAsync(Notatka notatka)
            {
            await Init();
            return await database.DeleteAsync(notatka);
            }
    }
 }

