using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Data.Models
{
    public class Reservation
    {
        [Key]
        [Column("reservation_id")]
        public int reservation_id { get; set; }

        [Column("guest_id")]
        public int guest_id { get; set; }

        [Column("check_in")]
        public DateTime check_in { get; set; }

        [Column("check_out")]
        public DateTime check_out { get; set; }

        [Column("user_id")]
        public int? user_id { get; set; }

        public User User { get; set; }

        public Guest Guest { get; set; }
        public List<Room> Rooms { get; set; } = new List<Room>();
    }
}