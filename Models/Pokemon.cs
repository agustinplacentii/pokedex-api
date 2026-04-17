namespace PokedexApi.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Type_Id { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public required string Weakness { get; set; } // obligatorio
    }
}