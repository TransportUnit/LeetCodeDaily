using LeetCodeDaily.Core;
using LeetCodeDaily.Extensions;

"""
ProductOfNumbers
null
null

add
3
null

add
0
null

add
2
null

add
5
null

add
4
null

getProduct
2
20

getProduct
3
40

getProduct
4
0

add
8
null

getProduct
2
32
"""
.ParseCases<string, int?, int?>()
.DetectAndRun(0)
.DetectAndRun(1);