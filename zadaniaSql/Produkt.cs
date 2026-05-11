using SQLite;

namespace zadaniaSql
{
    public class Produkt
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nazwa { get; set; }
        public int Ilosc { get; set; }
        public bool CzyKupiony { get; set; }
    }
}