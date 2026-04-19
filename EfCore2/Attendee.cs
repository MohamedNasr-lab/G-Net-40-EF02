using EfCore2;

namespace EfCore2
{
    internal class Attendee
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public Address Address { get; set; } = null!;

        public Badge? Badge { get; set; }

        public ICollection<Registration> Registrations { get; set; }=new HashSet<Registration>();

        public ICollection<Event> Event { get; set; } = new HashSet<Event>();
    }
}