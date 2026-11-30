// Security.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.Json.Serialization;
using Liber.BasisMethods;
using Liber.Financial;

namespace Liber;

public class Security :
    ICloneable,
    IComparable<Security>,
    IComparable,
    IEquatable<Security>
{
    private static readonly Xirr s_xirr = new Xirr();

    internal readonly SortedSet<Trade> trades = new SortedSet<Trade>();
    internal readonly SortedSet<Price> prices;
    internal readonly SortedSet<Dividend> dividends;

    public Security()
    {
        Symbol = string.Empty;
        prices = new SortedSet<Price>();
        dividends = new SortedSet<Dividend>();
    }

    public Security(string symbol)
    {
        Symbol = symbol;
        prices = new SortedSet<Price>();
        dividends = new SortedSet<Dividend>();
    }

    [JsonConstructor]
    public Security(
        Guid id,
        string symbol,
        ICollection<Price> prices,
        ICollection<Dividend> dividends)
    {
        Id = id;
        Symbol = symbol;
        this.prices = new SortedSet<Price>(prices);
        this.dividends = new SortedSet<Dividend>(dividends);
    }

    public Guid Id { get; internal set; }
    public string Symbol { get; internal set; }
    public string? Name { get; set; }
    public Color Color { get; set; }

    [JsonIgnore]
    public IReadOnlyCollection<Trade> Trades
    {
        get
        {
            return trades;
        }
    }

    public ICollection<Price> Prices
    {
        get
        {
            return prices;
        }
    }

    public ICollection<Dividend> Dividends
    {
        get
        {
            return dividends;
        }
    }

    public SortedSet<Trade> GetTradesBefore(DateTime posted)
    {
        Trade? min = trades.Min;

        if (min == null || posted < min.Posted)
        {
            return new SortedSet<Trade>();
        }

        return trades.GetViewBetween(min, new Trade(posted));
    }

    public Price? GetPrice()
    {
        return prices.Max;
    }

    public Price? GetPrice(DateTime timestamp)
    {
        return GetPricesBefore(timestamp).Max;
    }

    public SortedSet<Price> GetPricesBefore(DateTime timestamp)
    {
        Price? min = prices.Min;

        if (min == null || timestamp < min.Timestamp)
        {
            return new SortedSet<Price>();
        }

        return prices.GetViewBetween(min, new Price(timestamp));
    }

    public SortedSet<Price> GetPricesAfter(DateTime timestamp)
    {
        Price? max = prices.Max;

        if (max == null || timestamp > max.Timestamp)
        {
            return new SortedSet<Price>();
        }

        return prices.GetViewBetween(new Price(timestamp), max);
    }
    public Position? GetPosition(DateTime posted, IBasisMethod basisMethod)
    {
        Price? price = GetPrice(posted);
        decimal commission = 0;
        decimal dividend = 0;
        SortedSet<Trade> subset = GetTradesBefore(posted);
        List<Dividend> list = dividends
            .Where(x => x.Paid.Date <= posted.Date)
            .ToList();
        int i = 0;
        List<(DateTime, double)> cashFlows = new List<(DateTime, double)>();
        (DateTime Timestamp, double Amount)? initialCashFlow = null;
        (DateTime Timestamp, double Amount)? finalCashFlow = null;
        double growth = 1;
        bool hasReturn = false;
        bool isReturnValid = true;
        decimal startValue = 0;
        decimal periodDividends = 0;
        DateTime? lastTradeDate = null;
        decimal lastTradePrice = 0;
        decimal invested = 0;

        void CloseSubPeriod(DateTime date, decimal endValue)
        {
            if (startValue > 0)
            {
                double periodReturn = (double)((endValue + periodDividends) / startValue) - 1;

                growth *= 1 + periodReturn;
                hasReturn = true;
            }

            periodDividends = 0;
        }

        void AddCashFlow(DateTime timestamp, double amount)
        {
            cashFlows.Add((timestamp, amount));

            if (initialCashFlow == null || timestamp < initialCashFlow.Value.Timestamp)
            {
                initialCashFlow = (timestamp, amount);
            }

            if (finalCashFlow == null || timestamp > finalCashFlow.Value.Timestamp)
            {
                finalCashFlow = (timestamp, amount);
            }
        }

        void CollectDividendsThrough(DateTime date)
        {
            while (i < list.Count && list[i].Timestamp.Date <= date.Date)
            {
                decimal amount = list[i].Value * basisMethod.Quantity;

                dividend += amount;
                periodDividends += amount;

                if (amount != 0)
                {
                    AddCashFlow(list[i].Paid, (double)amount);
                }

                i++;
            }
        }

        foreach (Trade trade in subset)
        {
            CollectDividendsThrough(trade.Posted);

            decimal quantityBefore = basisMethod.Quantity;
            decimal costBasisBefore = basisMethod.CostBasis;
            decimal realizedGainBefore = basisMethod.RealizedGain;

            basisMethod.Apply(trade);

            commission += trade.Commission;

            decimal cash = (basisMethod.RealizedGain - realizedGainBefore) - (basisMethod.CostBasis - costBasisBefore);

            AddCashFlow(trade.Posted, (double)(cash - trade.Commission));

            if (cash < 0)
            {
                invested -= cash;
            }

            decimal quantityChange = basisMethod.Quantity - quantityBefore;
            decimal tradePrice = quantityChange != 0 && cash != 0
                ? Math.Abs(cash / quantityChange)
                : (GetPrice(trade.Posted)?.Close ?? 0);

            if (startValue > 0)
            {
                if (tradePrice == 0)
                {
                    isReturnValid = false;
                }
                else
                {
                    CloseSubPeriod(trade.Posted, quantityBefore * tradePrice);
                }
            }

            if (basisMethod.Quantity > 0 && tradePrice == 0)
            {
                isReturnValid = false;
            }

            startValue = basisMethod.Quantity * tradePrice;
            periodDividends = 0;
            lastTradeDate = trade.Posted;
            lastTradePrice = tradePrice;
        }

        CollectDividendsThrough(posted);

        if (basisMethod.Quantity == 0 && commission == 0 && dividend == 0 && basisMethod.RealizedGain == 0)
        {
            return null;
        }

        decimal marketValue = 0;

        if (price != null)
        {
            marketValue = basisMethod.Quantity * (price.AdjustedClose ?? 0);

            if (marketValue != 0)
            {
                AddCashFlow(posted, (double)marketValue);
            }
        }

        // Close the final sub-period, from the last trade to the valuation date.
        if (startValue > 0)
        {
            decimal finalPrice = price?.Close ?? 0;

            // A price from before the last trade is staler than the trade's own price, so valuing with it
            // would invent a return. Fall back to the last trade's price (a flat final stub).
            if (lastTradeDate != null && (price == null || price.Timestamp.Date < lastTradeDate.Value.Date))
            {
                finalPrice = lastTradePrice;
            }

            if (finalPrice > 0)
            {
                CloseSubPeriod(posted, basisMethod.Quantity * finalPrice);
            }
            else
            {
                isReturnValid = false;
            }
        }

        return new Position(this)
        {
            Opened = subset.Min != null ? subset.Min.Posted : posted,
            Price = price?.Close ?? 0,
            Cost = basisMethod.Quantity == 0 ? 0 : basisMethod.CostBasis / basisMethod.Quantity,
            Quantity = basisMethod.Quantity,
            Commission = commission,
            Dividend = dividend,
            RealizedGain = basisMethod.RealizedGain,
            Invested = invested,
            Xirr = s_xirr.TryCalculate(cashFlows, out double xirr) ? xirr : 0,
            Twr = isReturnValid && hasReturn ? growth - 1 : 0
        };
    }

    public override string ToString()
    {
        if (Name != null)
        {
            return $"{Name} ({Symbol})";
        }

        return Symbol;
    }

    public Security Clone()
    {
        int priceLength = prices.Count;
        Price[] clonedPrices = new Price[priceLength];
        int i = 0;

        foreach (Price price in prices)
        {
            clonedPrices[i] = price.Clone();
            i++;
        }

        int dividendLength = dividends.Count;
        Dividend[] clonedDividend = new Dividend[dividendLength];
        int j = 0;

        foreach (Dividend dividend in dividends)
        {
            clonedDividend[j] = dividend.Clone();
            j++;
        }

        return new Security(Guid.Empty, Symbol, clonedPrices, clonedDividend)
        {
            Color = Color,
            Name = Name
        };
    }

    object ICloneable.Clone()
    {
        return Clone();
    }

    public int CompareTo(object? obj)
    {
        if (obj == null)
        {
            return 1;
        }

        if (obj is not Security other)
        {
            throw new ArgumentException(message: null, nameof(obj));
        }

        return CompareTo(other);
    }

    public int CompareTo(Security? other)
    {
        if (other is null)
        {
            return 1;
        }

        int result = Symbol.CompareTo(other.Symbol);

        if (result != 0)
        {
            return result;
        }

        return Id.CompareTo(other.Id);
    }

    public override bool Equals(object? obj)
    {
        if (obj == null)
        {
            return false;
        }

        if (ReferenceEquals(obj, this))
        {
            return true;
        }

        return obj is Security other && Equals(other);
    }

    public bool Equals(Security? other)
    {
        if (other is null)
        {
            return false;
        }

        return Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public static bool operator ==(Security? left, Security? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    public static bool operator !=(Security? left, Security? right)
    {
        return !(left == right);
    }

    public static bool operator <(Security? left, Security? right)
    {
        return left is null ? right is not null : left.CompareTo(right) < 0;
    }

    public static bool operator <=(Security? left, Security? right)
    {
        return left is null || left.CompareTo(right) <= 0;
    }

    public static bool operator >(Security? left, Security? right)
    {
        return left is not null && left.CompareTo(right) > 0;
    }

    public static bool operator >=(Security? left, Security? right)
    {
        return left is null ? right is null : left.CompareTo(right) >= 0;
    }
}
