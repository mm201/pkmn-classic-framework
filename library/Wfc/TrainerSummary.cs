using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PkmnFoundations.Structures;

namespace PkmnFoundations.Wfc
{
    public class TrainerSummary
    {
        public int PID { get; set; }
        public Generations Generation { get; set; }
        public string Name { get; set; }

        /// <summary>
        /// Null if the trainer hasn't sent a profile yet.
        /// </summary>
        public byte[] MacAddress { get; set; }
        public DateTime? LastSeen { get; set; }
    }
}
