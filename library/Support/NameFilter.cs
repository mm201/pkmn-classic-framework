using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using PkmnFoundations.Pokedex;
using PkmnFoundations.Structures;

namespace PkmnFoundations.Support
{
    /// <summary>
    /// Checks names against a block list and an allow list. Names are blocked
    /// if they have blocked text anywhere in them, unless the whole name is on
    /// the allow list.
    /// </summary>
    public class NameFilter
    {
        public NameFilter(IEnumerable<string> blocked, IEnumerable<string> allowed)
        {
            m_blocked = blocked.Select(s => new KeyValuePair<string, string>(Normalize(s), s)).Where(pair => pair.Key.Length > 0).ToArray();
            m_allowed = new HashSet<string>(allowed.Select(s => Normalize(s)));
        }

        private KeyValuePair<string, string>[] m_blocked; // normalized, as entered
        private HashSet<string> m_allowed;

        public bool IsBlocked(string name)
        {
            return FindBlocked(name) != null;
        }

        public bool IsAllowed(string name)
        {
            return m_allowed.Contains(Normalize(name));
        }

        /// <summary>
        /// Finds the block list entry which blocks a name.
        /// </summary>
        /// <returns>The entry, or null if the name isn't blocked</returns>
        public string FindBlocked(string name)
        {
            if (IsAllowed(name)) return null;
            string normalized = Normalize(name);
            return m_blocked.Where(pair => normalized.Contains(pair.Key)).Select(pair => pair.Value).FirstOrDefault();
        }

        /// <summary>
        /// Checks a Pokémon's nickname. Pokémon without a nickname have their
        /// species name here, which is always fine.
        /// </summary>
        public bool IsNicknameBlocked(PokemonBase pokemon)
        {
            string nickname = pokemon.Nickname;
            if (!IsBlocked(nickname)) return false;

            try
            {
                Species species = pokemon.Species;
                return species == null || !IsSpeciesName(species, nickname);
            }
            catch (KeyNotFoundException)
            {
                return true; // species not in pokedex
            }
        }

        public static bool IsSpeciesName(Species species, string name)
        {
            string normalized = Normalize(name);
            return species.Name.Values.Any(s => Normalize(s) == normalized);
        }

        /// <summary>
        /// Removes the differences which don't matter when comparing names:
        /// upper and lower case, full width letters, spaces and punctuation.
        /// </summary>
        public static string Normalize(string name)
        {
            if (name == null) return "";

            StringBuilder builder = new StringBuilder();
            foreach (char c in name)
            {
                // Names from the games aren't always valid Unicode.
                if (Char.IsSurrogate(c) || Char.GetUnicodeCategory(c) == UnicodeCategory.OtherNotAssigned) continue;
                builder.Append(c);
            }

            string compatible = builder.ToString().Normalize(NormalizationForm.FormKC).ToUpperInvariant();
            return new String(compatible.Where(c => !Char.IsWhiteSpace(c) && !Char.IsPunctuation(c) && !Char.IsControl(c)).ToArray());
        }
    }
}
