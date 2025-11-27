namespace GestionProductosDeportivos.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        // Relación uno a muchos
        public ICollection<Producto>? Productos { get; set; }
    }
}
