using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace פרקטיקוד_2
{
    internal class Selector
    {
        public string? TagName { get; set; }
        public string? Id { get; set; }
        public List<string> Classes { get; set; }
        public Selector? Child { get; set; }
        public Selector? Parent { get; set; }

        public Selector()
        {
            Classes = new List<string>();
        }

        public static Selector Parse(string selectorString)
        {
            var parts = selectorString.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Selector root = new Selector();
            Selector current = root;

            foreach (var part in parts)
            {
                ParseSelectorPart(current, part);

                if (part != parts[parts.Length - 1])
                {
                    Selector child = new Selector();
                    child.Parent = current;
                    current.Child = child;
                    current = child;
                }
            }

            return root;
        }

        // Parse a single selector part (e.g., "div#mydiv.class-name")
        private static void ParseSelectorPart(Selector selector, string part)
        {
            var htmlHelper = HtmlHelper.Instance;

            var tokens = SplitWithDelimiters(part, new[] { '#', '.' });

            foreach (var token in tokens)
            {
                if (string.IsNullOrEmpty(token))
                    continue;

                if (token.StartsWith("#"))
                {
                    selector.Id = token.Substring(1);
                }
                else if (token.StartsWith("."))
                {
                    selector.Classes.Add(token.Substring(1));
                }
                else
                {
                    if (htmlHelper.arr1.Contains(token))
                    {
                        selector.TagName = token;
                    }
                }
            }
        }

        private static List<string> SplitWithDelimiters(string input, char[] delimiters)
        {
            var result = new List<string>();
            var currentToken = new StringBuilder();

            foreach (char c in input)
            {
                if (delimiters.Contains(c))
                {
                    // Add the current token if not empty
                    if (currentToken.Length > 0)
                    {
                        result.Add(currentToken.ToString());
                        currentToken.Clear();
                    }
                    // Add the delimiter with its prefix
                    currentToken.Append(c);
                }
                else
                {
                    currentToken.Append(c);
                }
            }

            // Add the last token
            if (currentToken.Length > 0)
            {
                result.Add(currentToken.ToString());
            }

            return result;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(TagName))
                sb.Append(TagName);

            if (!string.IsNullOrEmpty(Id))
                sb.Append($"#{Id}");

            foreach (var cls in Classes)
                sb.Append($".{cls}");

            if (Child != null)
                sb.Append($" {Child.ToString()}");

            return sb.ToString();
        }
    }
}
