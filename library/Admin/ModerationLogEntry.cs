using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PkmnFoundations.Admin
{
    public class ModerationLogEntry
    {
        public ModerationLogEntry()
        {

        }

        public ModerationLogEntry(string username, string action, string details, DateTime timeAdded)
        {
            Username = username;
            Action = action;
            Details = details;
            TimeAdded = timeAdded;
        }

        public string Username { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public DateTime TimeAdded { get; set; }
    }
}
