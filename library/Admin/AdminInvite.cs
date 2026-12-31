using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PkmnFoundations.Admin
{
    public class AdminInvite
    {
        public uint ID { get; set; }
        public AdminLevels Level { get; set; }
        public string CreatedBy { get; set; }
        public DateTime TimeAdded { get; set; }
        public DateTime Expires { get; set; }
    }
}
