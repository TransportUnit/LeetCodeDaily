using LeetCodeDaily.Core;
using LeetCodeDaily.Extensions;

"""
"abcacbd"
1

"abc"
1

"abcdab"
-1

"a"
0
"""
.ParseCases<string, int>()
.DetectAndRun();
