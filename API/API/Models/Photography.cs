using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models
{
    public class Photography{

        /// <summary>
        /// PK
        /// </summary>
        public int Id { get; set; }


        public string File { get; set; }


      



        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime Data { get; set; }

        public decimal Price { get; set; }
        /*
         * Relationships
         * 
         * 
         * 
         */
        




        [ForeignKey(nameof(Category))]


        public Category Category { get; set; }


        public ICollection<Purchase> ListofPurchases {  get; set; }


    }
}
