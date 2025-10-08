namespace mauiTourCompany.Models
{
    public class Tour
    {
        public int TourId { get; set; }
        public string TourName { get; set; }
        public string Description { get; set; }
        public string Route { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsArchived { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public string DisplayInfo => $"{TourName} - {DurationDays} дней - {Price:C}";
    }
}