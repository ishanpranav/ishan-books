// Twr.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;

namespace Liber;

internal static class Twr
{
    public static double Calculate(
        IReadOnlyList<Simulation> simulations,
        DateTime posted,
        out IReadOnlyDictionary<Simulation, double> componentTwrs)
    {
        TwrChain portfolio = new TwrChain();
        Dictionary<Simulation, TwrChain> chains = simulations.ToDictionary(x => x, _ => new TwrChain());

        IEnumerable<IGrouping<DateTime, (Simulation Simulation, Trade Trade)>> days = simulations
            .SelectMany(s => s.Trades.Select(t => (Simulation: s, Trade: t)))
            .GroupBy(x => x.Trade.Posted.Date)
            .OrderBy(g => g.Key);

        foreach (IGrouping<DateTime, (Simulation Simulation, Trade Trade)> day in days)
        {
            DateTime date = day.Key;

            foreach (Simulation simulation in simulations)
            {
                decimal dividend = simulation.CollectDividendsThrough(date);

                portfolio.AddDividend(dividend);
                chains[simulation].AddDividend(dividend);
            }

            Dictionary<Simulation, decimal> preQuantities = simulations.ToDictionary(x => x, x => x.Quantity);
            Dictionary<Simulation, decimal> prices = new Dictionary<Simulation, decimal>();
            decimal adjustments = 0;

            foreach ((Simulation simulation, Trade trade) in day.OrderBy(x => x.Trade.Posted))
            {
                simulation.Apply(trade, out decimal before, out decimal price);

                prices[simulation] = price;

                decimal adjustment = simulation.MakeAdjustments();

                adjustments += adjustment;
                
                TwrChain chain = chains[simulation];

                chain.AddDividend(adjustment);

                if (chain.StartValue > 0)
                {
                    if (price == 0)
                    {
                        chain.Invalidate();
                    }
                    else
                    {
                        chain.Close(before * price);
                    }
                }

                if (simulation.Quantity > 0 && price == 0)
                {
                    chain.Invalidate();
                }

                chain.Restart(simulation.Quantity * price);
            }

            portfolio.AddDividend(adjustments);

            decimal endValue = 0, startValue = 0;
            bool missingBefore = false, missingAfter = false;

            foreach (Simulation s in simulations)
            {
                decimal before = preQuantities[s];
                decimal after = s.Quantity;

                if (before == 0 && after == 0)
                {
                    continue;
                }

                if (!prices.TryGetValue(s, out decimal price))
                {
                    price = s.Security.GetPrice(date)?.Close ?? 0;
                }

                endValue += before * price;
                startValue += after * price;

                if (price == 0)
                {
                    missingBefore |= before > 0;
                    missingAfter |= after > 0;
                }
            }

            if (portfolio.StartValue > 0)
            {
                if (missingBefore)
                {
                    portfolio.Invalidate();
                }
                else
                {
                    portfolio.Close(endValue);
                }
            }

            if (missingAfter) portfolio.Invalidate();

            portfolio.Restart(startValue);
        }

        foreach (Simulation simulation in simulations)
        {
            decimal dividend = simulation.CollectDividendsThrough(posted);

            portfolio.AddDividend(dividend);
            chains[simulation].AddDividend(dividend);

            TwrChain chain = chains[simulation];

            if (chain.StartValue > 0)
            {
                if (simulation.Price > 0)
                {
                    chain.Close(simulation.Quantity * simulation.Price);
                }
                else
                {
                    chain.Invalidate();
                }
            }
        }

        if (portfolio.StartValue > 0)
        {
            decimal finalValue = 0;
            bool missing = false;

            foreach (Simulation simulation in simulations)
            {
                if (simulation.Quantity == 0)
                {
                    continue;
                }

                if (simulation.Price <= 0)
                {
                    missing = true;

                    continue;
                }

                finalValue += simulation.Quantity * simulation.Price;
            }

            if (missing) portfolio.Invalidate();
            else portfolio.Close(finalValue);
        }

        componentTwrs = chains.ToDictionary(x => x.Key, x => x.Value.Value);

        return portfolio.Value;
    }
}
