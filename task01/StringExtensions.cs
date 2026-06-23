using System.Linq;
public static class StringExtensions
{
    public static bool IsPalindrome(this string input)
    {
        if (string.IsNullOrEmpty(input))    
            return false;
        string s = new string(input.ToLower());
        string str = new string(s.Where(x => !char.IsPunctuation(x) && !char.IsWhiteSpace(x)).ToArray());
        if (string.IsNullOrEmpty(str))
            return false;
        string reverseStr = new string(str.Reverse().ToArray());
        return str == reverseStr;
    }
}
