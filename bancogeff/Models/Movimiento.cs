using System.ComponentModel.DataAnnotations;

namespace bancogeff.Models
{
    public class Movimiento
    {
        // Clave primaria
        public int Id { get; set; }

        // Fecha en la que se realizo la operacioon 
        [Required]
        public DateTime FechaOperacion { get; set; }

        // Fecha de valorr del movimiento
        [Required]
        public DateTime FechaValor { get; set; }

        // Importe del movimiento-----
        // Positivo es ingresoo
        // Negativo es gastoo
        // No permito 0  
        [Required]
        [Range(typeof(decimal), "-1000000000", "1000000000",
            ErrorMessage = "El importe no puede ser cero.")]
        public decimal Importe { get; set; }


        // Descripción textual del movimiento---
        [Required]
        [MaxLength(200)]
        public string Descripcion { get; set; } = string.Empty;

        // Categoría del movimiento---
        [Required]
        [MaxLength(100)]
        public string Categoria { get; set; } = string.Empty;
    }
}