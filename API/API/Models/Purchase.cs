using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    /// <summary>
    /// Data related with the photos the user buys
    /// </summary>
    public class Purchase
    {
        /// <summary>
        /// Chave Primária (PK)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome da fotografia comprada
        /// </summary>
        [Required]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Data da compra
        /// </summary>
        public DateTime Date { get; set; } = DateTime.Now;

        /// <summary>
        /// Estado atual da compra
        /// </summary>
        public PurchaseState State { get; set; }

        /*********************
         * Relationships
         *********************/

        // Se quiseres ligar à fotografia:
        public int PhotographyFK { get; set; }
        [ForeignKey(nameof(PhotographyFK))]
        public Photography Photography { get; set; } = null!;

        // Se quiseres ligar ao utilizador:
        public int MyuserFK { get; set; }
        [ForeignKey(nameof(MyuserFK))]
        public Myuser Myuser { get; set; } = null!;

    } // Fecha a classe Purchase

    // É melhor colocar o Enum fora da classe para ser mais fácil de usar em todo o projeto
    public enum PurchaseState
    {
        Pending,
        Paid,
        Sent,
        Delivered,
        Closed
    }
} // Fecha o namespace API.Models