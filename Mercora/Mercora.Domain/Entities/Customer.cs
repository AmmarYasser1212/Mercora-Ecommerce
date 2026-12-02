namespace Mercora.Domain.Entities
{
    public class Customer
    {

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;


    }
}
