using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Category
    {
        /// <summary>
        /// Identificador único da categoria
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome descritivo da categoria
        /// </summary>
        [StringLength(50)]  // Define o limite máximo de caracteres
        [Required(ErrorMessage = "O nome da categoria é obrigatório")]  // Validação de campo vazio
        [Display(Name = "Nome da categoria")]  // Nome que aparece na interface (UI)
        public string Name { get; set; } = "";

        /*********************
         * Relationships
         *********************/

        /// <summary>
        /// Lista de fotografias que pertencem a esta categoria
        /// </summary>
        public ICollection<Photography> ListOfPhotos { get; set; } = [];

    }
}