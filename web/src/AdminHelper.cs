using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using PkmnFoundations.Admin;
using PkmnFoundations.Data;
using PkmnFoundations.Wfc;

namespace PkmnFoundations.Web
{
    public static class AdminHelper
    {
        public const string ROLE_MODERATOR = "Moderator";
        public const string ROLE_ADMINISTRATOR = "Administrator";

        public const int PASSWORD_MIN_LENGTH = 10;
        public const int INVITE_DAYS = 7;

        private const int PASSWORD_ITERATIONS = 200000;
        private const int MAX_LOGIN_FAILURES = 10;
        private const int LOGIN_FAILURE_MINUTES = 15;
        private const string FORM_TOKEN_KEY = "pkmncfFormToken";

        public static bool IsModerator(HttpContext context)
        {
            return context.User != null && context.User.IsInRole(ROLE_MODERATOR);
        }

        public static bool IsAdministrator(HttpContext context)
        {
            return context.User != null && context.User.IsInRole(ROLE_ADMINISTRATOR);
        }

        #region Login
        /// <summary>
        /// Replaces the user from the login cookie with one based on what's in
        /// the database right now, so changes to admins take effect immediately.
        /// </summary>
        public static void Authenticate(HttpContext context)
        {
            if (context.User == null) return;
            FormsIdentity identity = context.User.Identity as FormsIdentity;
            if (identity == null) return;

            WebAdmin admin = null;
            uint id;
            if (UInt32.TryParse(identity.Ticket.Name, out id))
                admin = Database.Instance.AdminGet(id);

            // Database IDs can be reused after a deletion, so the ticket has to match the salt too.
            if (admin == null || identity.Ticket.UserData != Convert.ToBase64String(admin.PasswordSalt))
            {
                context.User = new GenericPrincipal(new GenericIdentity(""), new string[0]);
                return;
            }

            List<string> roles = new List<string>();
            if (admin.Level >= AdminLevels.Moderator) roles.Add(ROLE_MODERATOR);
            if (admin.Level >= AdminLevels.Administrator) roles.Add(ROLE_ADMINISTRATOR);
            context.User = new GenericPrincipal(new GenericIdentity(admin.Username), roles.ToArray());
            context.Items[FORM_TOKEN_KEY] = Convert.ToBase64String(HashCode("form" + identity.Ticket.UserData));
        }

        /// <summary>
        /// Gets a value only the logged in user's own pages know.
        /// </summary>
        public static string GetFormToken(HttpContext context)
        {
            return (string)context.Items[FORM_TOKEN_KEY] ?? "";
        }

        /// <summary>
        /// Checks a username and password.
        /// </summary>
        /// <returns>The matching admin or null</returns>
        public static WebAdmin CheckLogin(HttpContext context, string username, string password)
        {
            string key = "pkmncfLoginFailures" + context.Request.UserHostAddress;
            int failures = Convert.ToInt32(context.Cache[key]);
            if (failures >= MAX_LOGIN_FAILURES) return null;

            WebAdmin admin = Database.Instance.AdminGet(username);
            // Hash the password even if there's no such admin so response times don't give it away.
            byte[] salt = admin == null ? new byte[16] : admin.PasswordSalt;
            int iterations = admin == null ? PASSWORD_ITERATIONS : admin.PasswordIterations;
            byte[] hash = HashPassword(password, salt, iterations);
            if (admin != null && SlowEquals(hash, admin.PasswordHash)) return admin;

            context.Cache.Insert(key, failures + 1, null,
                DateTime.UtcNow.AddMinutes(LOGIN_FAILURE_MINUTES),
                System.Web.Caching.Cache.NoSlidingExpiration);
            return null;
        }

        public static void Login(HttpContext context, WebAdmin admin)
        {
            // Mono doesn't load the timeout from web.config until this runs.
            FormsAuthentication.Initialize();

            DateTime now = DateTime.Now;
            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, admin.ID.ToString(),
                now, now.Add(FormsAuthentication.Timeout), false,
                Convert.ToBase64String(admin.PasswordSalt), FormsAuthentication.FormsCookiePath);

            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
            cookie.HttpOnly = true;
            cookie.Secure = FormsAuthentication.RequireSSL;
            cookie.Path = FormsAuthentication.FormsCookiePath;
            context.Response.Cookies.Add(cookie);
        }
        #endregion

        #region Registration
        public static bool IsUsernameValid(string username)
        {
            return Regex.IsMatch(username, "^[A-Za-z0-9_-]{3,32}\\z");
        }

        public static AdminRegisterResults Register(string code, string username, string password)
        {
            byte[] salt = RandomBytes(16);
            WebAdmin admin = new WebAdmin(username, HashPassword(password, salt, PASSWORD_ITERATIONS),
                salt, PASSWORD_ITERATIONS, AdminLevels.None);

            // The setup key only works while there are no administrators.
            string setupKey = ConfigurationManager.AppSettings["AdminSetupKey"];
            if (!String.IsNullOrEmpty(setupKey) && SlowEquals(HashCode(setupKey), HashCode(code)))
                return Database.Instance.AdminRegisterFirst(admin);

            return Database.Instance.AdminRegister(admin, HashCode(code));
        }

        /// <summary>
        /// Creates an invite and returns its code. Only a hash gets stored, so
        /// the code can't be shown again later.
        /// </summary>
        public static string CreateInvite(string createdBy, AdminLevels level)
        {
            string code = HttpServerUtility.UrlTokenEncode(RandomBytes(24));
            AdminInvite invite = new AdminInvite()
            {
                Level = level,
                CreatedBy = createdBy,
                Expires = DateTime.UtcNow.AddDays(INVITE_DAYS)
            };
            Database.Instance.AdminAddInvite(invite, HashCode(code));
            return code;
        }
        #endregion

        #region Consoles
        /// <summary>
        /// Gets the MAC addresses a trainer is known to have connected from.
        /// </summary>
        public static byte[][] GetConsoles(int pid)
        {
            List<byte[]> result = new List<byte[]>();
            foreach (TrainerSummary trainer in Database.Instance.TrainerSearch(pid))
            {
                byte[] mac = trainer.MacAddress;
                if (mac == null || mac.All(b => b == 0)) continue;
                if (!result.Any(other => other.SequenceEqual(mac))) result.Add(mac);
            }
            return result.ToArray();
        }

        /// <summary>
        /// Counts how many other trainers have connected from these consoles.
        /// </summary>
        public static int CountOtherTrainers(byte[][] consoles, int pid)
        {
            return consoles.SelectMany(mac => Database.Instance.TrainerGetPidsForMac(mac))
                .Distinct().Count(other => other != pid);
        }

        public static string FormatMacAddress(byte[] mac)
        {
            return BitConverter.ToString(mac).Replace('-', ':');
        }

        public static byte[] ParseMacAddress(string mac)
        {
            return mac.Split(':').Select(s => Convert.ToByte(s, 16)).ToArray();
        }
        #endregion

        public static void Log(string username, string action, string details)
        {
            Database.Instance.ModerationLogAdd(new ModerationLogEntry(username, action, details, DateTime.UtcNow));
        }

        #region Cryptography
        private static byte[] RandomBytes(int count)
        {
            byte[] result = new byte[count];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                rng.GetBytes(result);
            return result;
        }

        private static byte[] HashPassword(string password, byte[] salt, int iterations)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
                return pbkdf2.GetBytes(20);
        }

        private static byte[] HashCode(string code)
        {
            using (SHA256 sha = SHA256.Create())
                return sha.ComputeHash(Encoding.UTF8.GetBytes(code));
        }

        /// <summary>
        /// Compares two hashes without giving away how much of them matched.
        /// </summary>
        private static bool SlowEquals(byte[] first, byte[] second)
        {
            if (first.Length != second.Length) return false;
            int diff = 0;
            for (int x = 0; x < first.Length; x++)
                diff |= first[x] ^ second[x];
            return diff == 0;
        }
        #endregion
    }
}
