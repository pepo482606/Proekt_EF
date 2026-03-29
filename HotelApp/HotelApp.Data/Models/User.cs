using HotelApp.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class User
{
    [Key]
    public int user_id { get; set; }
    public string username { get; set; }
    public string password { get; set; }
    public string role { get; set; }

    public List<Guest> Guests { get; set; } = new List<Guest>();
    public List<Reservation> Reservations { get; set; } = new List<Reservation>();
}