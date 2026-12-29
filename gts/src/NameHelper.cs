using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PkmnFoundations.Data;
using PkmnFoundations.Structures;
using PkmnFoundations.Support;
using PkmnFoundations.Wfc;

namespace PkmnFoundations.GTS
{
    public static class NameHelper
    {
        /// <summary>
        /// Checks the Pokémon's nickname and OT name, and the name of the
        /// trainer who is offering it.
        /// </summary>
        public static bool HasBlockedName(GtsRecordBase record)
        {
            NameFilter filter = GetFilter();
            if (filter == null) return false;

            return filter.IsBlocked(record.TrainerName) ||
                filter.IsBlocked(record.Pokemon.TrainerName) ||
                filter.IsNicknameBlocked(record.Pokemon);
        }

        /// <summary>
        /// Checks a trainer's name and their party's nicknames.
        /// </summary>
        public static bool HasBlockedName(string trainerName, IEnumerable<PokemonBase> party)
        {
            NameFilter filter = GetFilter();
            if (filter == null) return false;

            return filter.IsBlocked(trainerName) || party.Any(p => filter.IsNicknameBlocked(p));
        }

        private static NameFilter GetFilter()
        {
            try
            {
                return new NameFilter(
                    Database.Instance.GetBlockedNames().Select(pair => pair.Key),
                    Database.Instance.GetAllowedNames().Select(pair => pair.Key));
            }
            catch (Exception)
            {
                // the games still have to work if the lists can't be read.
                return null;
            }
        }
    }
}
