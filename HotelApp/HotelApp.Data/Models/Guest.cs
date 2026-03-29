using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Data.Models
{
    public class Guest
    {
        [Key]
        [Column("guest_id")]
        public int guest_id { get; set; }

        [Column("first_name")]
        public string first_name { get; set; }

        [Column("last_name")]
        public string last_name { get; set; }

        [Column("phone")]
        public string phone { get; set; }

        [Column("email")]
        public string email { get; set; }

        [Column("user_id")]
        public int? user_id { get; set; }
        public User User { get; set; }
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

    }
}