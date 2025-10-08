namespace mauiTourCompany.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public int TourId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CardNumber { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }

        public string TourName { get; set; }
        public string UserName { get; set; }
    }
}