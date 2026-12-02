using LeetCodeDaily.Core;

namespace _1352.Product_of_the_Last_K_Numbers;

public class Shell
{
    private ProductOfNumbers? productOfNumbers1 = null;
    private ProductOfNumbers2? productOfNumbers2 = null;

    [ResultGenerator(ApproachIndex = 0)]
    public int? CallApproach0(string call, int? payload)
    {
        return CallInternal(ref productOfNumbers1!, call, payload);
    }

    [ResultGenerator(ApproachIndex = 1)]
    public int? CallApproach1(string call, int? payload)
    {
        return CallInternal(ref productOfNumbers2!, call, payload);
    }

    public int? CallInternal<T>(ref T productOfNumbers, string call, int? payload) where T : IProductOfNumbers, new()
    {
        call = call.ToLower();

        if (call.Equals("getproduct"))
        {
            return productOfNumbers?.GetProduct(payload!.Value);
        }
        else if (call.Equals("add"))
        {
            productOfNumbers?.Add(payload!.Value);
            return null;
        }
        else if (call.Equals("productofnumbers"))
        {
            productOfNumbers = new T();
        }

        return null;
    }
}

public interface IProductOfNumbers
{
    void Add(int num);
    int GetProduct(int k);
}

public class ProductOfNumbers : IProductOfNumbers
{

    private int[] _prefix;
    private int _counter;
    private bool _hadZero;

    public ProductOfNumbers()
    {
        _prefix = new int[4 * 10 * 10 * 10 * 10 + 1];
        _counter = 0;
        _hadZero = false;
    }

    public void Add(int num)
    {
        if (num > 0)
        {
            _prefix[_counter] = num * (_counter == 0 ? 1 : _prefix[_counter - 1]);
            _counter++;
        }
        else
        {
            _counter = 0;
            _hadZero = true;
        }
    }

    public int GetProduct(int k)
    {
        if (
            _counter <= 0 ||
            (_hadZero && k > _counter)
            )
        {
            return 0;
        }

        int indexLast = _counter - 1;

        if (k < _counter)
        {
            return _prefix[indexLast] / _prefix[indexLast - k];
        }
        else
        {
            return _prefix[indexLast];
        }
    }
}

public class ProductOfNumbers2 : IProductOfNumbers
{
    private readonly List<int> _prefix;

    public ProductOfNumbers2()
    {
        _prefix = new List<int> { 1 };
    }

    public void Add(int num)
    {
        if (num == 0)
        {
            _prefix.Clear();
            _prefix.Add(1);
        }
        else
        {
            _prefix.Add(_prefix[^1] * num);
        }
    }

    public int GetProduct(int k)
    {
        if (k >= _prefix.Count)
        {
            return 0;
        }

        return _prefix[^1] / _prefix[_prefix.Count - 1 - k];
    }
}

/**
 * Your ProductOfNumbers object will be instantiated and called as such:
 * ProductOfNumbers obj = new ProductOfNumbers();
 * obj.Add(num);
 * int param_2 = obj.GetProduct(k);
 */
/**
 * Your ProductOfNumbers object will be instantiated and called as such:
 * ProductOfNumbers obj = new ProductOfNumbers();
 * obj.Add(num);
 * int param_2 = obj.GetProduct(k);
 */
