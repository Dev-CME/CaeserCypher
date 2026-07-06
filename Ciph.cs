using System.Text;

namespace CaesarCipher
{
    internal class Ciph
    {
        private readonly int shift;

        public Ciph(int shift)
        {
            this.shift = shift % 26;
        }

        public string Encrypt(string text)
        {
            StringBuilder result = new();

            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                {
                    result.Append(c);
                    continue;
                }

                char start = char.IsUpper(c) ? 'A' : 'a';

                result.Append((char)((c - start + shift) % 26 + start));
            }

            return result.ToString();
        }

        public string Decrypt(string text)
        {
            StringBuilder result = new();

            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                {
                    result.Append(c);
                    continue;
                }

                char start = char.IsUpper(c) ? 'A' : 'a';

                result.Append((char)((c - start - shift + 26) % 26 + start));
            }

            return result.ToString();
        }

        public static (int Shift, string Text) AutoDecrypt(string text)
        {
            double bestScore = double.MaxValue;
            int bestShift = 0;
            string bestText = text;

            for (int shift = 0; shift < 26; shift++)
            {
                Ciph cipher = new Ciph(shift);
                string decrypted = cipher.Decrypt(text);

                double chiScore = ChiSquared(decrypted);
                int patternBonus = PatternScore(decrypted);
                double finalScore = chiScore - patternBonus;

                if (finalScore < bestScore)
                {
                    bestScore = finalScore;
                    bestShift = shift;
                    bestText = decrypted;
                }
            }

            return (bestShift, bestText);
        }

        private static readonly double[] EnglishFreq =
        {
            8.167, // A
            1.492, // B
            2.782, // C
            4.253, // D
            12.702,// E
            2.228, // F
            2.015, // G
            6.094, // H
            6.966, // I
            0.153, // J
            0.772, // K
            4.025, // L
            2.406, // M
            6.749, // N
            7.507, // O
            1.929, // P
            0.095, // Q
            5.987, // R
            6.327, // S
            9.056, // T
            2.758, // U
            0.978, // V
            2.360, // W
            0.150, // X
            1.974, // Y
            0.074  // Z
        };

        private static readonly string[] CommonBigrams =
        {
            "TH", "HE", "IN", "ER", "AN",
            "RE", "ON", "AT", "EN", "ND",
            "TI", "ES", "OR", "TE", "OF",
            "ED", "IS", "IT", "AL", "AR",
            "ST", "TO", "NT", "NG", "SE",
            "HA", "AS", "OU", "IO", "LE",
            "VE", "CO", "ME", "DE", "HI",
            "RI", "RO", "IC", "NE", "EA",
            "RA", "CE", "LI", "CH", "LL",
            "BE", "MA", "SI", "OM", "UR"
        };

        private static readonly string[] CommonTrigrams =
        {
            "THE", "AND", "ING", "HER", "ERE",
            "ENT", "THA", "NTH", "WAS", "ETH",
            "FOR", "DTH", "HAT", "HIS", "TIO",
            "NOT", "ION", "EST", "ATI", "ALL",
            "ANT", "ITH", "MEN", "INT", "ERS",
            "ING", "VER", "TER", "OUN", "OFT",
            "ARE", "BUT", "HAD", "HIM", "HAS",
            "ONE", "OUR", "OUT", "WHO", "ITS",
            "NOW", "TWO", "HOW", "DID", "GET",
            "COM", "HEY", "SHE", "USE", "WAY"
        };

        private static double ChiSquared(string text)
        {
            int[] observed = new int[26];
            int totalLetters = 0;

            foreach (char c in text.ToUpper())
            {
                if (c >= 'A' && c <= 'Z')
                {
                    observed[c - 'A']++;
                    totalLetters++;
                }
            }

            double chi = 0;

            for (int i = 0; i < 26; i++)
            {
                double expected = totalLetters * EnglishFreq[i] / 100.0;

                if (expected > 0)
                {
                    double diff = observed[i] - expected;
                    chi += diff * diff / expected;
                }
            }

            return chi;
        }

        private static int PatternScore(string text)
        {
            int score = 0;
            string upper = text.ToUpper();

            foreach (string b in CommonBigrams)
                score += CountOccurrences(upper, b) * 5;

            foreach (string t in CommonTrigrams)
                score += CountOccurrences(upper, t) * 15;

            return score;
        }

        private static int CountOccurrences(string text, string pattern)
        {
            int count = 0;
            int index = 0;

            while ((index = text.IndexOf(pattern, index)) != -1)
            {
                count++;
                index += pattern.Length;
            }

            return count;
        }
    }
}