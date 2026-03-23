using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    public class Photography
    {
        /// <summary>
        /// Chave Primária (PK)
        /// </summary>
        public int Id { get; set; }

        [StringLength(200)]
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        [Display(Name = "Ficheiro")]
        public string File { get; set; } = ""; // Inicializado para evitar Warning CS8618

        [Required(ErrorMessage = "O título é obrigatório")]
        [Display(Name = "Título")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Descrição opcional da fotografia (Espaço para observações)
        /// </summary>
        [StringLength(500)]
        [Display(Name = "Descrição/Observações")]
        public string? Description { get; set; } // O '?' permite que seja nulo

        [Display(Name = "Data")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Data { get; set; } = DateTime.Now;

        [Display(Name = "Preço")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        /*********************
         * Relationships
         *********************/

        /// <summary>
        /// Chave Estrangeira (FK) para a Categoria
        /// </summary>
        [Display(Name = "Categoria")]
        public int CategoryFK { get; set; }

        [ForeignKey(nameof(CategoryFK))]
        public Category Category { get; set; } = null!; // O '!' evita o aviso de nulidade

        /// <summary>
        /// Lista de compras onde esta fotografia aparece
        /// </summary>
        public ICollection<Purchase> ListOfPurchases { get; set; } = [];

    } 
} 