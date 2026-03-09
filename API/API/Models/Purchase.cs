using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models{

    /// <summary>
    /// data realted  with the photos the user buy
    /// </summary>
    public class Purchase {

        /// <summary>
        /// PK
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// the date of the buy
        /// </summary>
      

        public string Title { get; set; }
        /// <summary>
        /// name of photo
        /// </summary>



        public  DateTime Date { get; set; }

        /// <summary>
        /// state of the buy
        /// </summary>

        [ForeignKey(nameof)]

        public State State { get; set; }

        pu
} 


    public enum State{
        Pending,
        Paid,
        Sent, 
        Delivered, 
        Closed



    }
}
