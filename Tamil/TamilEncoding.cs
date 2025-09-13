using System;
using Iyrilai.Encoder.Tamil;

namespace TamilEncoder
{
    public enum TamilFontEncoding
    {
        TSCII,
        Unicode_ISCII,
        TACE16
    }

    public sealed class TamilEncoding
    {
        public static int TotalTamilCharater { get => TamilCharacterMap.TamilUnicode.Length; }

        public static string Convert(TamilFontEncoding currentFontEncoding, TamilFontEncoding newFontEncoding, string text)
        {
            if (currentFontEncoding == newFontEncoding) return text;

            string[] currectChar = GetCharater(currentFontEncoding);
            string[] newChar = GetCharater(newFontEncoding);

            for (int i = 0; i < TotalTamilCharater; i++)
                text = text.Replace(currectChar[i], newChar[i]);

            return text;
        }

        public static string ConvertFromUnicode(string unicodeCharaters, TamilFontEncoding newFontEncode = TamilFontEncoding.TSCII)
        {
            return Convert(TamilFontEncoding.Unicode_ISCII, newFontEncode, unicodeCharaters);
        }

        static string[] GetCharater(TamilFontEncoding encoding)
        {
            return encoding switch
            {
                TamilFontEncoding.Unicode_ISCII => TamilCharacterMap.TamilUnicode,
                TamilFontEncoding.TSCII => TamilCharacterMap.TSCII,
                TamilFontEncoding.TACE16 => TamilCharacterMap.TACE16,
                _ => throw new Exception("Charater Encoding Not Found")
            };
        }
    }
}