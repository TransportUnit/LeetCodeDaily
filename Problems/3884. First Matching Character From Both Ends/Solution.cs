using LeetCodeDaily.Core;

namespace _3884.First_Matching_Character_From_Both_Ends;

public class Solution
{
    [ResultGenerator]
    public int FirstMatchingIndex(string s)
    {
        int l = 0;
        int r = s.Length - 1;

        while (l <= r)
        {
            if (s[l] == s[r])
            {
                return l;
            }
            l++;
            r--;
        }

        return -1;
    }
}