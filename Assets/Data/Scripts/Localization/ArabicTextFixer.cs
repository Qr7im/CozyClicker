using System.Collections.Generic;
using System.Text;

namespace GameLocalization
{
    /// <summary>
    /// Arabic shaping + visual ordering for TextMeshPro, which renders
    /// glyphs left-to-right without OpenType shaping.
    /// Converts logical-order Arabic text into presentation-form glyphs
    /// in visual order. Latin words, numbers and {placeholders} keep
    /// their internal order. Written for this offline Arabic build.
    /// </summary>
    public static class ArabicTextFixer
    {
        // char -> [isolated, final, initial, medial] presentation forms.
        // 0 means the form does not exist (non-joining letters).
        private static readonly Dictionary<char, int[]> Forms = new Dictionary<char, int[]>
        {
            {'\u0621', new[]{0xFE80,0,0,0}},          // hamza
            {'\u0622', new[]{0xFE81,0xFE82,0,0}},     // alef madda
            {'\u0623', new[]{0xFE83,0xFE84,0,0}},     // alef hamza above
            {'\u0624', new[]{0xFE85,0xFE86,0,0}},     // waw hamza
            {'\u0625', new[]{0xFE87,0xFE88,0,0}},     // alef hamza below
            {'\u0626', new[]{0xFE89,0xFE8A,0xFE8B,0xFE8C}}, // yeh hamza
            {'\u0627', new[]{0xFE8D,0xFE8E,0,0}},     // alef
            {'\u0628', new[]{0xFE8F,0xFE90,0xFE91,0xFE92}}, // beh
            {'\u0629', new[]{0xFE93,0xFE94,0,0}},     // teh marbuta
            {'\u062A', new[]{0xFE95,0xFE96,0xFE97,0xFE98}}, // teh
            {'\u062B', new[]{0xFE99,0xFE9A,0xFE9B,0xFE9C}}, // theh
            {'\u062C', new[]{0xFE9D,0xFE9E,0xFE9F,0xFEA0}}, // jeem
            {'\u062D', new[]{0xFEA1,0xFEA2,0xFEA3,0xFEA4}}, // hah
            {'\u062E', new[]{0xFEA5,0xFEA6,0xFEA7,0xFEA8}}, // khah
            {'\u062F', new[]{0xFEA9,0xFEAA,0,0}},     // dal
            {'\u0630', new[]{0xFEAB,0xFEAC,0,0}},     // thal
            {'\u0631', new[]{0xFEAD,0xFEAE,0,0}},     // reh
            {'\u0632', new[]{0xFEAF,0xFEB0,0,0}},     // zain
            {'\u0633', new[]{0xFEB1,0xFEB2,0xFEB3,0xFEB4}}, // seen
            {'\u0634', new[]{0xFEB5,0xFEB6,0xFEB7,0xFEB8}}, // sheen
            {'\u0635', new[]{0xFEB9,0xFEBA,0xFEBB,0xFEBC}}, // sad
            {'\u0636', new[]{0xFEBD,0xFEBE,0xFEBF,0xFEC0}}, // dad
            {'\u0637', new[]{0xFEC1,0xFEC2,0xFEC3,0xFEC4}}, // tah
            {'\u0638', new[]{0xFEC5,0xFEC6,0xFEC7,0xFEC8}}, // zah
            {'\u0639', new[]{0xFEC9,0xFECA,0xFECB,0xFECC}}, // ain
            {'\u063A', new[]{0xFECD,0xFECE,0xFECF,0xFED0}}, // ghain
            {'\u0641', new[]{0xFED1,0xFED2,0xFED3,0xFED4}}, // feh
            {'\u0642', new[]{0xFED5,0xFED6,0xFED7,0xFED8}}, // qaf
            {'\u0643', new[]{0xFED9,0xFEDA,0xFEDB,0xFEDC}}, // kaf
            {'\u0644', new[]{0xFEDD,0xFEDE,0xFEDF,0xFEE0}}, // lam
            {'\u0645', new[]{0xFEE1,0xFEE2,0xFEE3,0xFEE4}}, // meem
            {'\u0646', new[]{0xFEE5,0xFEE6,0xFEE7,0xFEE8}}, // noon
            {'\u0647', new[]{0xFEE9,0xFEEA,0xFEEB,0xFEEC}}, // heh
            {'\u0648', new[]{0xFEED,0xFEEE,0,0}},     // waw
            {'\u0649', new[]{0xFEEF,0xFEF0,0,0}},     // alef maksura
            {'\u064A', new[]{0xFEF1,0xFEF2,0xFEF3,0xFEF4}}, // yeh
            {'\u0671', new[]{0xFB50,0xFB51,0,0}},     // alef wasla
            {'\u067E', new[]{0xFB56,0xFB57,0xFB58,0xFB59}}, // peh
            {'\u0686', new[]{0xFB7A,0xFB7B,0xFB7C,0xFB7D}}, // tcheh
            {'\u0698', new[]{0xFB8A,0xFB8B,0,0}},     // jeh
            {'\u06A4', new[]{0xFB6A,0xFB6B,0xFB6C,0xFB6D}}, // veh
            {'\u06AF', new[]{0xFB92,0xFB93,0xFB94,0xFB95}}, // gaf
        };

        private static bool IsArabic(char c)
        {
            return (c >= '\u0621' && c <= '\u064A') || (c >= '\u0660' && c <= '\u0669')
                   || (c >= '\u0671' && c <= '\u06D3') || c == '\u0640';
        }

        private static bool JoinsToNext(char c)
        {
            return Forms.TryGetValue(c, out int[] f) && f[2] != 0;
        }

        private static bool JoinsToPrev(char c)
        {
            return Forms.TryGetValue(c, out int[] f) && f[1] != 0;
        }

        public static bool ContainsArabic(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            foreach (char c in text)
            {
                if (IsArabic(c)) return true;
            }
            return false;
        }

        /// <summary>Shape one logical-order line into visual order.</summary>
        public static string Fix(string text)
        {
            if (!ContainsArabic(text)) return text;

            // Split into lines, fix each, keep line order.
            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = FixLine(lines[i]);
            }
            return string.Join("\n", lines);
        }

        private static string FixLine(string line)
        {
            // Tokenize into runs: Arabic runs are shaped and reversed,
            // everything else (Latin, digits, placeholders, punctuation
            // attached to them) keeps its order. Neutral characters
            // (spaces/punctuation) attach to the preceding run, or to the
            // following run at line start.
            var runs = new List<(bool arabic, string text)>();
            var current = new StringBuilder();
            bool currentArabic = false;
            bool hasCurrent = false;

            void Flush()
            {
                if (hasCurrent && current.Length > 0)
                {
                    runs.Add((currentArabic, current.ToString()));
                }
                current.Clear();
                hasCurrent = false;
            }

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (IsArabic(c))
                {
                    if (hasCurrent && !currentArabic) Flush();
                    currentArabic = true;
                    hasCurrent = true;
                    current.Append(c);
                }
                else if (char.IsLetterOrDigit(c) || c == '{' || c == '}' || c == '%' || c == '+' || c == 'x')
                {
                    if (hasCurrent && currentArabic) Flush();
                    currentArabic = false;
                    hasCurrent = true;
                    current.Append(c);
                }
                else
                {
                    // Neutral: stays with current run if any, else starts an LTR run.
                    if (!hasCurrent)
                    {
                        currentArabic = false;
                        hasCurrent = true;
                    }
                    current.Append(c);
                }
            }
            Flush();

            // Visual order: reverse run order (base direction RTL),
            // shape+reverse Arabic runs, keep other runs as-is.
            var result = new StringBuilder();
            for (int i = runs.Count - 1; i >= 0; i--)
            {
                result.Append(runs[i].arabic ? ShapeRun(runs[i].text) : runs[i].text);
            }
            return result.ToString();
        }

        private static string ShapeRun(string run)
        {
            // Build shaped glyphs in logical order, then reverse.
            var glyphs = new List<char>();
            for (int i = 0; i < run.Length; i++)
            {
                char c = run[i];

                // Lam-alef ligatures.
                if (c == '\u0644' && i + 1 < run.Length)
                {
                    char next = run[i + 1];
                    int ligature = next switch
                    {
                        '\u0622' => PrevJoins(run, i) ? 0xFEF6 : 0xFEF5,
                        '\u0623' => PrevJoins(run, i) ? 0xFEF8 : 0xFEF7,
                        '\u0625' => PrevJoins(run, i) ? 0xFEFA : 0xFEF9,
                        '\u0627' => PrevJoins(run, i) ? 0xFEFC : 0xFEFB,
                        _ => 0
                    };
                    if (ligature != 0)
                    {
                        glyphs.Add((char)ligature);
                        i++;
                        continue;
                    }
                }

                if (Forms.TryGetValue(c, out int[] f))
                {
                    bool prev = PrevJoins(run, i);
                    bool next = i + 1 < run.Length && JoinsToNext(c) && JoinsToPrev(run[i + 1]);
                    int form;
                    if (prev && next && f[3] != 0) form = f[3];
                    else if (prev && f[1] != 0) form = f[1];
                    else if (next && f[2] != 0) form = f[2];
                    else form = f[0];
                    glyphs.Add((char)form);
                }
                else
                {
                    // Arabic-Indic digits, tatweel, diacritics: pass through.
                    glyphs.Add(c);
                }
            }

            glyphs.Reverse();
            return new string(glyphs.ToArray());
        }

        private static bool PrevJoins(string run, int index)
        {
            if (index == 0) return false;
            char prev = run[index - 1];
            return JoinsToNext(prev) && JoinsToPrev(run[index]);
        }
    }
}
