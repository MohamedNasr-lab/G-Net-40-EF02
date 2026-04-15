using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCore2
{
    internal class OrganizerProfile

    {
        public int id {  get; set; }

        public string Website { get; set; }

        public string LogoUrl { get; set; }

        public string Biography {  get; set; }

        public Organizer Organizer { get; set; }

        public int OrganizerId { get; set; }
    }
}
