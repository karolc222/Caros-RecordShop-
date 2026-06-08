namespace CarosRecordShop.Models
{
    public class Album {
        public int AlbumId { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Genre { get; set; }
        public DateTime ReleaseDate { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
    }
}
