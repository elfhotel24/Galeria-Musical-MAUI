using SQLite;

namespace Parcial3_GaleriaMusical_LeonardoVentura.Models
{
    [Table("songs")]
    public class Song
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(200)]
        public string Title { get; set; }

        [MaxLength(100)]
        public string Artist { get; set; }

        [MaxLength(100)]
        public string FileName { get; set; }

        public int DurationSeconds { get; set; }
    }
}