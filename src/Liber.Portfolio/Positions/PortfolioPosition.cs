// PortfolioPosition.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;

namespace Liber.Positions;

public class PortfolioPosition : Position
{
    public PortfolioPosition(
        double twr,
        IEnumerable<(DateTime Date, double Amount)> flows,
        IReadOnlyList<Position> components) : base(
            components.Min(x => x.Opened),
            quantity: 1,
            cost: components.Sum(x => x.CostBasis),
            components.Sum(x => x.Commission),
            price: components.Sum(x => x.MarketValue),
            components.Sum(x => x.RealizedGain),
            components.Sum(x => x.Dividend),
            components.Sum(x => x.Invested),
            Financial.Xirr.Default.TryCalculate(flows, out double xirr) ? xirr : 0,
            twr,
            flows)
    {
        Components = components;
    }

    public IReadOnlyList<Position> Components { get; }

    public override IReadOnlyList<(DateTime Date, decimal Value)> GetMarketValueSeries(IEnumerable<DateTime> dates)
    {
        List<DateTime> days = dates
            .OrderBy(x => x)
            .ToList();
        decimal[] totals = new decimal[days.Count];

        foreach (Position component in Components)
        {
            IReadOnlyList<(DateTime Date, decimal Value)> series = component.GetMarketValueSeries(days);

            for (int i = 0; i < days.Count; i++)
            {
                totals[i] += series[i].Value;
            }
        }

        return days
            .Select((d, i) => (d, totals[i]))
            .ToList();
    }
}
