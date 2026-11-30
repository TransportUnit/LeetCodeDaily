using LeetCodeDaily.Core;
using LeetCodeDaily.Extensions;

Case
    .CreateCase(
        ("Cashier", (dynamic)(3, 50, new int[] { 1, 2, 3, 4, 5, 6, 7 }, new int[] { 100, 200, 300, 400, 300, 200, 100 })),
        (double?)null)
    .CreateCase(
        ("getBill", (dynamic)(new int[] {1,2},new int[] {1,2})),
        (double?)500.0)
    .CreateCase(
        ("getBill", (dynamic)(new int[] {3,7},new int[] {10,10})),
        (double?)4000.0)
    .CreateCase(
        ("getBill", (dynamic)(new int[] {1,2,3,4,5,6,7},new int[] {1,1,1,1,1,1,1})),
        (double?)800.0)
    .CreateCase(
        ("getBill", (dynamic)(new int[] {4},new int[] {10})),
        (double?)4000.0)
    .CreateCase(
        ("getBill", (dynamic)(new int[] {7,3},new int[] {10,10})),
        (double?)4000.0)
    .CreateCase(
        ("getBill", (dynamic)(new int[] {7,5,3,1,6,4,2},new int[] {10,10,10,9,9,9,7})),
        (double?)7350.0)
    .CreateCase(
        ("getBill", (dynamic)(new int[] {2,3,5},new int[] {5,3,2})),
        (double?)2500.0)
    .Detect()
    .Run();