using LeetCodeDaily.Core;

namespace _3360.Stone_Removal_Game;

public class Solution
{
    [ResultGenerator]
    public bool CanAliceWin(int n)
    {
        //int k = (int)((19 - Math.Sqrt(441 - 8 * n)) / 2);

        //return n >= 10 && (k & 1) == 0;

        ulong mask = 0x30F81FC03FE00UL;

        return ((mask >> (n - 1)) & 1) != 0;
    }
}

//1-9 false
//10-18 true
//19-26 false
//27-33 true
//34-39 false
//40-44 true
//45-48 false
//49-50 true
