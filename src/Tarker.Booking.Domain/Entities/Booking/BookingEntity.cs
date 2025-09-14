using Tarker.Booking.Domain.Entities.Customer;
using Tarker.Booking.Domain.Entities.User;

namespace Tarker.Booking.Domain.Entities.Booking
{
    public class BookingEntity
    {
        public int BookingId { get; set; }

        public int RegisterDate { get; set; }

        public int Code { get; set; }

        public int Type { get; set; }

        public int CustomerId { get; set; }

        public int UserId { get; set; }

        public UserEntity User { get; set; }

        public CustomerEntity Customer { get; set; }

    }
}
