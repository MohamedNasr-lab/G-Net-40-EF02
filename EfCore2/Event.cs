using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCore2
{
    internal class Event
    {
        public int EventId { get; set; }
        public string Title {  get; set; }
        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int MaxAttendees {  get; set; }

        public OrganizerEvents? OrganizerEvents { get; set; }

        public ICollection<Registration> registrations { get; set; } = new HashSet<Registration>();

        public ICollection<Attendee> Attendee { get; set; } = new HashSet<Attendee>();

        public int? ParentEventId { get; set; }      
        public Event? ParentEvent { get; set; }

        public ICollection<Event> Sessions { get; set; }
        = new HashSet<Event>();

    }
}
