using System.Collections.Generic;
using System.Text;

namespace GHPC_Russian
{
    /// <summary>Small JSON reader for a flat object of strings.</summary>
    internal static class MiniJson
    {
        public static Dictionary<string, string> ParseObject(string json)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            int i = 0;
            SkipWhite(json, ref i);
            if (i >= json.Length || json[i] != '{') return result;
            i++;
            while (i < json.Length)
            {
                SkipWhite(json, ref i);
                if (i < json.Length && json[i] == '}') break;
                if (i >= json.Length || json[i] != '"') break;
                string key = ReadString(json, ref i);
                SkipWhite(json, ref i);
                if (i >= json.Length || json[i] != ':') break;
                i++;
                SkipWhite(json, ref i);
                if (i >= json.Length || json[i] != '"') break;
                string value = ReadString(json, ref i);
                if (key != null && value != null) result[key] = value;
                SkipWhite(json, ref i);
                if (i < json.Length && json[i] == ',') i++;
            }
            return result;
        }

        private static void SkipWhite(string s, ref int i)
        {
            while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\r' || s[i] == '\n')) i++;
        }

        private static string ReadString(string s, ref int i)
        {
            StringBuilder sb = new StringBuilder();
            i++; // opening quote
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') return sb.ToString();
                if (c != '\\')
                {
                    sb.Append(c);
                    continue;
                }
                if (i >= s.Length) break;
                char e = s[i++];
                switch (e)
                {
                    case 'n': sb.Append('\n'); break;
                    case 't': sb.Append('\t'); break;
                    case 'r': sb.Append('\r'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'u':
                        if (i + 4 <= s.Length)
                        {
                            sb.Append((char)System.Convert.ToInt32(s.Substring(i, 4), 16));
                            i += 4;
                        }
                        break;
                    default: sb.Append(e); break;
                }
            }
            return sb.ToString();
        }
    }
}
