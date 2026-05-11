using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace zadaniaSql
{
   public static class Constants
    {
        public const string DatabaseFilename = "pojazd.db3";

        public const SQLite.SQLiteOpenFlags Flags = 
            SQLite.SQLiteOpenFlags.ReadWrite |
            SQLite.SQLiteOpenFlags.Create |
            SQLite.SQLiteOpenFlags.SharedCache;
        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}
