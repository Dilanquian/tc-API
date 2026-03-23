namespace API.Models
{
    /// <summary>
    /// web shop user's
    /// </summary>
    public class Myuser
    {
        public int Id { get; set; }

        /// <summary>
        /// name of user
        /// </summary>
        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string TaxNumber { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Nif { get; set; } = string.Empty;

        public string Cellphone { get; set; } = string.Empty;
    }
}