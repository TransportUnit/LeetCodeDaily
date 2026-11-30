using LeetCodeDaily.Core;
using LeetCodeDaily.Extensions;

namespace _1357.Apply_Discount_Every_n_Orders;

public class Shell
{
    private Cashier? cashier = null;

    [ResultGenerator]
    public double? Call(string call, dynamic payload)
    {
        call = call.ToLower();

        if (call.Equals("getbill"))
        {
            return cashier?.GetBill(payload.Item1, payload.Item2);   
        }
        else if (call.Equals("cashier"))
        {
            cashier = new Cashier(payload.Item1, payload.Item2, payload.Item3, payload.Item4);
            return null;
        }

        return null;
    }
}

public class Cashier
{
    private int n;
    private double discountFactor;
    private int[] prices;
    private int counter;

    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        this.n = n;
        this.discountFactor = (100 - discount) / 100.0;
        this.counter = 0;

        this.prices = new int[201];

        for (int i = 0; i < products.Length; i++)
        {
            int id = products[i];
            this.prices[id] = prices[i];
        }
    }

    // Who in their right mind calculates subtotals and prices with double?
    public double GetBill(int[] product, int[] amount)
    {
        int subtotal = 0;
        for (int i = 0; i < product.Length; i++)
        {
            subtotal += this.prices[product[i]] * amount[i];
        }

        counter++;
        if (counter % n == 0)
        {
            return subtotal * discountFactor;
        }

        return (double)subtotal;
    }
}

/**
 * Your Cashier object will be instantiated and called as such:
 * Cashier obj = new Cashier(n, discount, products, prices);
 * double param_1 = obj.GetBill(product,amount);
 */

/**
 * Your Cashier object will be instantiated and called as such:
 * Cashier obj = new Cashier(n, discount, products, prices);
 * double param_1 = obj.GetBill(product,amount);
 */
