using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PkmnFoundations.Admin
{
    public class WebAdmin
    {
        public WebAdmin()
        {

        }

        public WebAdmin(string username, byte[] passwordHash, byte[] passwordSalt, int passwordIterations, AdminLevels level)
        {
            Username = username;
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
            PasswordIterations = passwordIterations;
            Level = level;
        }

        public uint ID { get; set; }
        public string Username { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public int PasswordIterations { get; set; }
        public AdminLevels Level { get; set; }
        public DateTime TimeAdded { get; set; }
    }

    public enum AdminLevels
    {
        None = 0,

        /// <summary>
        /// Can remove Pokémon from the GTS and ban trainers.
        /// </summary>
        Moderator = 1,

        /// <summary>
        /// Can do everything a moderator can, and add or remove other admins.
        /// </summary>
        Administrator = 2,
    }

    public enum AdminRegisterResults
    {
        Success,
        InvalidInvite,
        UsernameTaken,
    }
}
