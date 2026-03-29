using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Data.Models
{
    public class Hotel
    {
        [Key]
        [Column("hotel_id")]
        public int hotel_id { get; set; }

        [Column("name")]
        public string name { get; set; }

        [Column("city")]
        public string city { get; set; }

        [Column("stars")]
        public int stars { get; set; }

        public List<Room> Rooms { get; set; } = new List<Room>();
    }
}