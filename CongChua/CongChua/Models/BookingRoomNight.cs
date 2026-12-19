namespace CongChua.Models
{
    public class BookingRoomNight
    {
        public int BookingRoomNightId { get; set; }
        public int BookingId { get; set; }
        public int RoomTypeId { get; set; }
        public int? RoomId { get; set; }
        public DateTime StayDate { get; set; }
        public decimal NightRate { get; set; }

        public Booking? Booking { get; set; }
        public RoomType? RoomType { get; set; }
        public Room? Room { get; set; }
    }
}
