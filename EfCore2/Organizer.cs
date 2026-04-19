using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCore2
{
    internal class Organizer
    {
        public int Id { get; set; }
        public string Name {  get; set; }

        public string? CompanyName {  get; set; }

        public OrganizerProfile Profile { get; set; }

        public ICollection<OrganizerEvents> OrganizerEvents { get; set; }=new HashSet<OrganizerEvents>();




        
    }
}
