using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class Category {


        /// <summary>
        /// 
        /// </summary>


        public int Id { get; set; }
        /// <summary>
        /// 
        /// </summary>

        [StringLength(50)]  //the max length of the text
        [Required(ErrorMessage ="o nome da categoria é obrigatório")]  //error message if you do not write 
        [Display(Name="Nome da categoria")]  //the name to show on screen 
        public string Name { get; set; } = "";

        /*********************
         * Relationaships
         * */

        ///<sumamay>
        ///lsit of photos that a category has
        /// </sumamay>

        public ICollection<Photography> Listofphotos { get; set; } = [];

    }
}
