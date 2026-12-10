// SecurityPosition.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;

namespace Liber.Positions;

public class SecurityPosition : Position
{
    private readonly Security _security;

    public SecurityPosition(
        Security security,
        DateTime opened,
        decimal quantity,
        decimal cost,
        decimal commission,
        decimal price,
        decimal realizedGain,
        decimal dividend,
        decimal invested,
        double xirr,
        double twr,
        IEnumerable<(DateTime Date, double Amount)> flows,
        IReadOnlyList<(DateTime Timestamp, decimal Quantity)> holdings) :
        base(opened, quantity, cost, commission, price, realizedGain, dividend, invested, xirr, twr, flows)
    {
        _security = security;
        Holdings = holdings;
    }

    public IReadOnlyList<(DateTime Timestamp, decimal Quantity)> Holdings { get; }

    public override IReadOnlyList<(DateTime Date, decimal Value)> GetMarketValueSeries(IEnumerable<DateTime> dates)
    {
        List<DateTime> days = dates.OrderBy(d => d).ToList();
        List<(DateTime, decimal)> result = new(days.Count);
        int h = 0;
        decimal quantity = 0;

        foreach (DateTime day in days)
        {
            while (h < Holdings.Count && Holdings[h].Timestamp.Date <= day.Date)
            {
                quantity = Holdings[h++].Quantity;
            }

            decimal price = quantity == 0 ? 0 : (_security.GetPrice(day)?.Close ?? 0);

            result.Add((day, quantity * price));
        }

        return result;
    }

    public override string ToString()
    {
        return _security.Symbol;
    }
}
