using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCore2
{
    internal class OrganizerEvents
    {
        public int OrganizerId {  get; set; }

        public Organizer Organizer { get; set; }

        public Event Event { get; set; }
        [Key]
        public int EventId { get; set; }
    }
}
