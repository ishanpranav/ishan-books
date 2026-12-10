// Portfolio.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Text.Json.Serialization;
using Liber.BasisMethods;
using Liber.Positions;

namespace Liber;

/// <summary>
/// Represents a portfolio of securities.
/// </summary>
public class Portfolio : ICloneable
{
    private readonly Dictionary<Guid, Security> _securities;
    private readonly Dictionary<Guid, Trade> _trades;
    private readonly SortedDictionary<string, Security> _securitiesBySymbol =
        new SortedDictionary<string, Security>(StringComparer.InvariantCultureIgnoreCase);

    private string? _name;

    /// <summary>
    /// Initializes a new instance of the <see cref="Portfolio"/> class.
    /// </summary>
    public Portfolio()
    {
        _securities = new Dictionary<Guid, Security>();
        _trades = new Dictionary<Guid, Trade>();
    }

    [JsonConstructor]
    public Portfolio(
        IReadOnlyCollection<Security>? securities,
        IReadOnlyCollection<Trade>? trades)
    {
        securities ??= Array.Empty<Security>();
        trades ??= Array.Empty<Trade>();
        _securities = securities.ToDictionary(x => x.Id);
        _trades = trades.ToDictionary(x => x.Id);

        foreach (Security security in securities)
        {
            _securitiesBySymbol[security.Symbol] = security;

            AddPriceReferences(security, security.Prices);
            AddDividendReferences(security, security.Dividends);
        }

        foreach (Trade trade in trades)
        {
            AddTradeReference(trade, trade.SecurityId);
        }
    }

    public string? Name
    {
        get
        {
            return _name;
        }
        set
        {
            if (_name != value)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    value = null;
                }

                _name = value;

                NameChanged?.Invoke(sender: this, EventArgs.Empty);
            }
        }
    }
    public Color Color { get; set; } = Colors.BlueBell;

    [JsonIgnore]
    public string? Password { get; set; }

    [JsonIgnore]
    public string DisplayName
    {
        get
        {
            return Name ?? PortfolioResources.DefaultPortfolioName;
        }
    }

    public IReadOnlyCollection<Security> Securities
    {
        get
        {
            return _securitiesBySymbol.Values;
        }
    }

    public IReadOnlyCollection<Trade> Trades
    {
        get
        {
            return _trades.Values;
        }
    }

    public event EventHandler? NameChanged;
    public event EventHandler<GuidEventArgs>? SecuritiesChanged;
    public event EventHandler<GuidEventArgs>? TradeAdded;
    public event EventHandler<GuidEventArgs>? TradeUpdated;
    public event EventHandler<GuidEventArgs>? TradeRemoved;

    private void AddTradeReference(Trade value, Guid securityId)
    {
        Security security = _securities[securityId];

        value.security = security;
        security.trades.Add(value);
    }

    private void RemoveSecurityReference(Trade value)
    {
        Security security = _securities[value.SecurityId];

        security.trades.Remove(value);

        value.security = null;
    }

    private void AddPriceReferences(Security value, ICollection<Price> prices)
    {
        foreach (Price price in prices)
        {
            if (price.Close == 0)
            {
                continue;
            }

            price.security = value;
        }
    }

    private void RemovePriceReferences(Security value)
    {
        foreach (Price price in value.prices)
        {
            price.security = null;
        }
    }

    private void AddDividendReferences(Security value, ICollection<Dividend> dividends)
    {
        foreach (Dividend dividend in dividends)
        {
            if (dividend.Value == 0)
            {
                continue;
            }

            dividend.security = value;
        }
    }

    private void RemoveDividendReferences(Security value)
    {
        foreach (Dividend dividend in value.dividends)
        {
            dividend.security = null;
        }
    }

    public Security GetSecurity(Guid id)
    {
        return _securities[id];
    }

    public bool TryGetSecurity(string symbol, [NotNullWhen(true)] out Security? value)
    {
        return _securitiesBySymbol.TryGetValue(symbol, out value);
    }

    public void AddSecurity(Security value)
    {
        if (value.Id != Guid.Empty)
        {
            throw new InvalidOperationException();
        }

        if (_securitiesBySymbol.ContainsKey(value.Symbol))
        {
            throw new InvalidOperationException();
        }

        Guid id = Guid.NewGuid();

        value.Id = id;

        AddPriceReferences(value, value.Prices);
        AddDividendReferences(value, value.Dividends);
        _securities.Add(value.Id, value);
        _securitiesBySymbol.Add(value.Symbol, value);
        SecuritiesChanged?.Invoke(sender: this, new GuidEventArgs(value.Id));
    }

    public void UpdateSecurity(Guid id, string symbol)
    {
        if (!_securities.TryGetValue(id, out Security? value))
        {
            throw new InvalidOperationException();
        }

        if (symbol != value.Symbol && _securitiesBySymbol.ContainsKey(symbol))
        {
            throw new InvalidOperationException();
        }

        _securitiesBySymbol.Remove(value.Symbol);

        value.Symbol = symbol;

        _securitiesBySymbol.Add(symbol, value);
        SecuritiesChanged?.Invoke(sender: this, new GuidEventArgs(value.Id));
    }

    public void RemoveSecurity(Guid id)
    {
        if (!_securities.TryGetValue(id, out Security? value))
        {
            throw new InvalidOperationException();
        }

        foreach (Trade trade in value.trades)
        {
            trade.security = null;
        }

        RemovePriceReferences(value);
        RemoveDividendReferences(value);
        _securities.Remove(id);
        _securitiesBySymbol.Remove(value.Symbol);
        SecuritiesChanged?.Invoke(sender: this, new GuidEventArgs(id));
    }

    public void AddTrade(Trade value)
    {
        if (value.Id != Guid.Empty)
        {
            throw new InvalidOperationException();
        }

        Guid id = Guid.NewGuid();

        value.Id = id;

        AddTradeReference(value, value.SecurityId);
        _trades.Add(id, value);
        TradeAdded?.Invoke(sender: this, new GuidEventArgs(value.Id));
    }

    public void UpdateTrade(
        Guid id,
        Guid securityId,
        DateTime posted,
        TradeType type,
        decimal quantity)
    {
        if (!_trades.TryGetValue(id, out Trade? value))
        {
            throw new InvalidOperationException();
        }

        if (securityId != value.SecurityId)
        {
            RemoveSecurityReference(value);
            AddTradeReference(value, securityId);
        }

        value.Posted = posted;
        value.Type = type;
        value.Quantity = quantity;

        TradeUpdated?.Invoke(sender: this, new GuidEventArgs(id));
    }

    public void RemoveTrade(Guid id)
    {
        if (!_trades.TryGetValue(id, out Trade? value))
        {
            throw new InvalidOperationException();
        }

        RemoveSecurityReference(value);
        _trades.Remove(id);
        TradeRemoved?.Invoke(sender: this, new GuidEventArgs(id));
    }

    public PortfolioPosition? GetPosition(DateTime posted, Func<IBasisMethod> basisMethodFactory)
    {
        DateTime latest = _securities.Values
            .SelectMany(x => new[] { x.LastPriceDate, x.LastTradeDate })
            .Where(x => x != null)
            .Select(x => x!.Value)
            .DefaultIfEmpty(posted)
            .Max();

        posted = posted < latest ? posted : latest;

        List<Simulation> simulations = _securities.Values
            .Select(x => x.Simulate(posted, basisMethodFactory()))
            .ToList();

        double twr = Twr.Calculate(simulations, posted, out IReadOnlyDictionary<Simulation, double> componentTwrs);
        List<Position> components = new List<Position>();

        foreach (Simulation simulation in simulations)
        {
            simulation.AddTerminal();

            SecurityPosition position = simulation.ToPosition(componentTwrs[simulation]);

            if (!position.IsEmpty)
            {
                components.Add(position);
            }
        }

        if (components.Count == 0)
        {
            return null;
        }

        List<(DateTime Date, double Amount)> flows = components
            .SelectMany(x => x.Flows)
            .OrderBy(x => x.Date)
            .ToList();

        return new PortfolioPosition(twr, flows, components);
    }

    public override string ToString()
    {
        return DisplayName;
    }

    public Portfolio Clone()
    {
        return new Portfolio(
            _securities.Select(x => x.Value.Clone()).ToList(),
            _trades.Select(x => x.Value.Clone()).ToList())
        {
            Name = Name,
            Password = Password,
            Color = Color
        };
    }

    object ICloneable.Clone()
    {
        return Clone();
    }
}
