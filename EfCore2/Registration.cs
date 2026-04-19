using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCore2
{
    internal class Registration
    {
        public int Id { get; set; }

        public string Note { get; set; }

        public DateTime RegisteredAt { get; set; }

        public int AttendeeId {  get; set; }

        public Attendee Attendee { get; set; } = default!;

        public int EventId { get; set; }

        public Event Event { get; set; } = default!;
    }
}
