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
        /// available states related with a buy
        /// </summary>



        public State State { get; set; }
}


    public enum State{
        Pending,
        Paid,
        Sent, 
        Delivered, 
        Closed



    }
}
