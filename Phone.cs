using System.Text;

namespace OldPhone
{
    public class Phone
    {
        private static readonly Dictionary<char, string> KeypadMapping = new()
        {
            { '0', " " },
            { '1', "&'("},
            { '2', "ABC" },
            { '3', "DEF" },
            { '4', "GHI" },
            { '5', "JKL" },
            { '6', "MNO" },
            { '7', "PQRS" },
            { '8', "TUV" },
            { '9', "WXYZ" }
        };

        public static string OldPhonePad(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            var result = new StringBuilder();
            char? lastChar = null;
            int pressCount = 0;

            void CommitCharacter()
            {
                if (lastChar.HasValue && KeypadMapping.TryGetValue(lastChar.Value, out var letters))
                {
                    result.Append(letters[(pressCount - 1) % letters.Length]);
                }
            }

            foreach (char c in input)
            {
                switch (c)
                {
                    case '#':
                        CommitCharacter();
                        return result.ToString();

                    case '*':
                        CommitCharacter();
                        if (result.Length > 0)
                            result.Length--; // delete last character

                        lastChar = null;
                        pressCount = 0;
                        continue;

                    case ' ':
                        CommitCharacter();
                        lastChar = null;
                        pressCount = 0;
                        continue;

                    default:
                        if (KeypadMapping.ContainsKey(c))
                        {
                            if (lastChar == c)
                            {
                                pressCount++;
                            }
                            else
                            {
                                CommitCharacter();
                                lastChar = c;
                                pressCount = 1;
                            }
                        }
                        break;
                }
            }
            return result.ToString();
        }
    }
}
