using System.Text;

namespace Iyrilai.Encoder.Tamil;

public static class Converter
{
    private static readonly Trie UnicodeToTsciiTrie;
    private static readonly Trie UnicodeToTace16Trie;

    static Converter()
    {
        UnicodeToTsciiTrie = new Trie(TamilCharacterMap.TamilUnicode, TamilCharacterMap.TSCII);
        UnicodeToTace16Trie = new Trie(TamilCharacterMap.TamilUnicode, TamilCharacterMap.TACE16);
    }

    /// <summary>
    /// Converts a string from a source encoding to a target encoding.
    /// </summary>
    /// <param name="text">The input string to convert.</param>
    /// <param name="fromEncoding">The current encoding of the text.</param>
    /// <param name="toEncoding">The target encoding to convert the text to.</param>
    /// <returns>The converted string in the new encoding.</returns>
    public static string Convert(string text, Encoding fromEncoding, Encoding toEncoding)
    {
        if (fromEncoding == toEncoding || string.IsNullOrEmpty(text))
        {
            return text;
        }

        var trie = GetConversionTrie(fromEncoding, toEncoding);
        var resultBuilder = new StringBuilder(text.Length);
        int index = 0;

        while (index < text.Length)
        {
            // Find the longest match starting from the current index using the Trie.
            var (matchFound, keyLength, replacementValue) = trie.FindLongestMatch(text, index);

            if (matchFound)
            {
                resultBuilder.Append(replacementValue);
                index += keyLength; // Jump ahead by the length of the matched key
            }
            else
            {
                // No match found in the trie, so append the character as is.
                resultBuilder.Append(text[index]);
                index++;
            }
        }

        return resultBuilder.ToString();
    }

    private static Trie GetConversionTrie(Encoding from, Encoding to)
    {
        if (from == Encoding.Unicode_ISCII)
        {
            if (to == Encoding.TSCII) return UnicodeToTsciiTrie;
            if (to == Encoding.TACE16) return UnicodeToTace16Trie;
        }

        throw new NotSupportedException("The requested conversion is not supported.");
    }

    #region Trie Implementation

    /// <summary>
    /// Represents a node in the Trie.
    /// </summary>
    private class TrieNode
    {
        public readonly Dictionary<char, TrieNode> Children = new Dictionary<char, TrieNode>();
        public string Value { get; set; }
    }

    /// <summary>
    /// A memory-efficient Trie data structure for fast, multi-character string replacement.
    /// </summary>
    private class Trie
    {
        private readonly TrieNode _root = new TrieNode();

        public Trie(string[] keys, string[] values)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                Insert(keys[i], values[i]);
            }
        }

        private void Insert(string key, string value)
        {
            var node = _root;
            foreach (char c in key)
            {
                if (!node.Children.TryGetValue(c, out var child))
                {
                    child = new TrieNode();
                    node.Children[c] = child;
                }

                node = child;
            }

            node.Value = value;
        }

        /// <summary>
        /// Finds the longest key in the Trie that is a prefix of the text at the given starting position.
        /// </summary>
        /// <returns>A tuple containing whether a match was found, the length of the matched key, and the replacement value.</returns>
        public (bool Found, int KeyLength, string Value) FindLongestMatch(string text, int startIndex)
        {
            var node = _root;
            string lastFoundValue = null;
            int lastFoundLength = 0;

            for (int i = 0; i < text.Length - startIndex; i++)
            {
                char c = text[startIndex + i];
                if (!node.Children.TryGetValue(c, out var child))
                {
                    break;
                }

                node = child;
                if (node.Value != null)
                {
                    lastFoundValue = node.Value;
                    lastFoundLength = i + 1;
                }
            }

            return (lastFoundValue != null, lastFoundLength, lastFoundValue);
        }
    }

    #endregion
}