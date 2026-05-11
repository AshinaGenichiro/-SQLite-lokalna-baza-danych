using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace zadaniaSql
{
    public class Notatka
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Tytul { get; set; }
        public string Tresc { get; set; }
        public DateTime DataUtworzenia { get; set;}
    }

}
