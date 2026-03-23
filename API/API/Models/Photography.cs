using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace API.Models
{
    public class Photography{

        /// <summary>
        /// PK
        /// </summary>
        public int Id { get; set; }

        [StringLength(200)]
        [Required(ErrorMessage = "o{0} é obrigatório")]
        [Display(Name ="Titulo")]
        public string File { get; set; }


      



        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }



        [Display(Name = "Data")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",
            ApplyFormatInEditMode = true)]
        public DateTime Data { get; set; }

        [Display(Name = "Preço")]
        public decimal Price { get; set; }
        /*
         * Relationships
         * 
         * 
         * 
         */





        [ForeignKey(nameof(Category))]

        
        public Category Category { get; set; } = null;


        public ICollection<Purchase> ListofPurchases { get; set; } = [];


    }
}
