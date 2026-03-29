using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Data.Models
{
    public class Room
    {
        [Key]
        [Column("room_id")]
        public int room_id { get; set; }

        [Column("room_number")]
        public int room_number { get; set; }

        [Column("type")]
        public string type { get; set; }

        [Column("price_per_night")]
        public decimal price_per_night { get; set; }

        [Column("hotel_id")]
        public int hotel_id { get; set; }
         
        public Hotel Hotel { get; set; }

        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}