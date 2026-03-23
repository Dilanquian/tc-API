namespace API.Models
{
    public class CategoryDTO{

        /// <summary>
        /// the ID of the category on database
        /// </summary>

        public int Id { get; set; }


        /// <summary>
        /// the name of the categry
        /// </summary>

        public string Name { get; set; } = ""; // <=> string.Empty;


    }
}
