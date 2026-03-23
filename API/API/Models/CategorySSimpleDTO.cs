using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class CategorySimpleDTO{

        /// <summary>
        /// the ´name´ of the category
        /// </summary>
        [StringLength(50)]//the max length of the text
        [Required()]
        public string Name { get; set; } = "";



    }
}
