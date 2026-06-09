using System;
using System.Linq;

namespace DatabaseIDZ.Models
{
    public partial class Booking
    {
        public string BilledAmount
        {
            get
            {
                if (Bills != null && Bills.Any())
                {
                    return Bills.First().PayBill.ToString();
                }
                return StatusBooking == "Закончен" ? "0.00 руб." : "Не рассчитан";
            }
        }
    }
}
