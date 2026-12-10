// Position.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;

namespace Liber.Positions;

public abstract class Position
{
    protected Position(DateTime opened,
        decimal quantity,
        decimal cost,
        decimal commission,
        decimal price,
        decimal realizedGain,
        decimal dividend,
        decimal invested,
        double xirr,
        double twr,
        IEnumerable<(DateTime Date, double Amount)> flows)
    {
        Opened = opened;
        Quantity = quantity;
        Cost = cost;
        Commission = commission;
        Price = price;
        RealizedGain = realizedGain;
        Dividend = dividend;
        Invested = invested;
        Xirr = xirr;
        Twr = twr;
        Flows = flows;
    }

    public DateTime Opened { get; }
    public decimal Quantity { get; }
    public decimal Cost { get; }
    public decimal Commission { get; }
    public decimal Price { get; }
    public decimal RealizedGain { get; }
    public decimal Dividend { get; }
    public decimal Invested { get; }
    public double Xirr { get; }
    public double Twr { get; }
    public IEnumerable<(DateTime Date, double Amount)> Flows { get; }

    public decimal CostBasis
    {
        get
        {
            return Cost * Quantity;
        }
    }

    public decimal MarketValue
    {
        get
        {
            return Price * Quantity;
        }
    }

    public decimal UnrealizedGain
    {
        get
        {
            return MarketValue - CostBasis;
        }
    }

    public decimal TotalGain
    {
        get
        {
            return RealizedGain + UnrealizedGain + Dividend - Commission;
        }
    }

    public double TotalReturn
    {
        get
        {
            if (Invested == 0)
            {
                return (double)TotalGain / (double)CostBasis;
            }

            return (double)TotalGain / (double)Invested;
        }
    }

    public bool IsEmpty
    {
        get
        {
            return Quantity == 0 && TotalGain == 0;
        }
    }

    public abstract IReadOnlyList<(DateTime Date, decimal Value)> GetMarketValueSeries(IEnumerable<DateTime> dates);

    public override string ToString()
    {
        return string.Empty;
    }
}
