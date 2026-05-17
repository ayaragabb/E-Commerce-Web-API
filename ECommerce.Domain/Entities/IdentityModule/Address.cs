namespace ECommerce.Domain.Entities.IdentityModule
{
    public class Address
    {
        public int Id { get; set; }
        public string Street { get; set; } = default!;

        public string City { get; set; } = default!;

        public string country { get; set; } = default!;


        public string FirstName { get; set; } = default!;

        public string LastName { get; set; } = default!;

        public ApplactionUser User { get; set; } = default!;

        public string UserId { get; set; } = default!;
    }
}