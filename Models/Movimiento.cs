using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioMVC.Models
{
    public class Movimiento
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }

        [ForeignKey("ProductoId")]
        public Producto? Producto { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Cantidad { get; set; }

        public bool EsEntrada { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}