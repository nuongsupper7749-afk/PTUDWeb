namespace CongChua.Models
{
    public class BookingRoom
    {
        public int BookingRoomId { get; set; }
        public int BookingId { get; set; }
        public int RoomTypeId { get; set; }
        public int? RoomId { get; set; }
        public int Quantity { get; set; } = 1;
        public int Nights { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

        public Booking? Booking { get; set; }
        public RoomType? RoomType { get; set; }
        public Room? Room { get; set; }
    }
}
