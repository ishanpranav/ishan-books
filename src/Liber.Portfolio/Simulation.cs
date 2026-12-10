// Simulation.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Liber.BasisMethods;
using Liber.Financial;
using Liber.Positions;

namespace Liber;

public sealed class Simulation
{
    private readonly DateTime _posted;
    private readonly IBasisMethod _basisMethod;
    private readonly SortedSet<Trade> _sortedTrades;
    private readonly IReadOnlyList<Dividend> _dividends;
    private readonly Price? _price;
    private readonly List<(DateTime Date, double Amount)> _flows = new List<(DateTime Date, double Amount)>();
    private readonly List<(DateTime Date, decimal Quantity)> _holdings = new List<(DateTime Date, decimal Quantity)>();
    private int _nextDividend;
    private decimal _commission;
    private decimal _dividend;
    private decimal _invested;
    private decimal _pendingAdjustment;

    public Simulation(
        Security security,
        DateTime posted,
        IBasisMethod basisMethod,
        IReadOnlyCollection<Trade> trades,
        IReadOnlyList<Dividend> dividends)
    {
        Security = security;
        _posted = posted;
        _basisMethod = basisMethod;
        _sortedTrades = new SortedSet<Trade>(trades);
        _dividends = dividends;
        _price = security.GetPrice(posted);
    }

    public Security Security { get; }

    public IReadOnlyCollection<Trade> Trades
    {
        get
        {
            return _sortedTrades;
        }
    }

    public DateTime? LastTradeDate { get; private set; }
    public decimal LastTradePrice { get; private set; }

    public decimal Price
    {
        get
        {
            if (LastTradeDate != null && (_price == null || _price.Timestamp < LastTradeDate.Value))
            {
                return LastTradePrice;
            }

            return _price?.Close ?? 0;
        }
    }

    public decimal Quantity
    {
        get
        {
            return _basisMethod.Quantity;
        }
    }

    public decimal CollectDividendsThrough(DateTime posted)
    {
        decimal sum = 0;

        while (_nextDividend < _dividends.Count && _dividends[_nextDividend].Timestamp.Date <= posted.Date)
        {
            Dividend dividend = _dividends[_nextDividend];
            decimal amount = dividend.Value * _basisMethod.Quantity;

            _dividend += amount;
            sum += amount;

            if (amount != 0)
            {
                _flows.Add((dividend.Paid.Date, (double)amount));
            }

            _nextDividend++;
        }

        return sum;
    }

    public decimal MakeAdjustments()
    {
        decimal value = _pendingAdjustment;

        _pendingAdjustment = 0;

        return value;
    }

    public void Apply(Trade trade, out decimal before, out decimal price)
    {
        before = _basisMethod.Quantity;

        if (trade.Type == TradeType.Adjustment) 
        {
            decimal income = -trade.Commission;

            _dividend += income;
            _pendingAdjustment += income;

            if (income != 0)
            {
                _flows.Add((trade.Posted.Date, (double)income));
            }

            price = Security.GetPrice(trade.Posted)?.Close ?? 0;

            return;
        }

        decimal costBasisBefore = _basisMethod.CostBasis;
        decimal realizedGainBefore = _basisMethod.RealizedGain;

        _basisMethod.Apply(trade);
        _holdings.Add((trade.Posted, _basisMethod.Quantity));

        _commission += trade.Commission;

        decimal cash = (_basisMethod.RealizedGain - realizedGainBefore) - (_basisMethod.CostBasis - costBasisBefore);

        _flows.Add((trade.Posted.Date, (double)(cash - trade.Commission)));

        if (cash < 0)
        {
            _invested -= cash;
        }

        decimal change = _basisMethod.Quantity - before;

        price = change != 0 && cash != 0
            ? Math.Abs(cash / change)
            : (Security.GetPrice(trade.Posted)?.Close ?? 0);

        LastTradeDate = trade.Posted;
        LastTradePrice = price;
    }

    public void AddTerminal()
    {
        if (_price == null)
        {
            return;
        }

        decimal marketValue = _basisMethod.Quantity * Price;

        if (marketValue != 0)
        {
            _flows.Add((_posted.Date, (double)marketValue));
        }
    }

    public SecurityPosition ToPosition(double twr)
    {
        return new SecurityPosition(
            Security,
            opened: _sortedTrades.Min != null ? _sortedTrades.Min.Posted : _posted,
            _basisMethod.Quantity,
            cost: _basisMethod.Quantity == 0 ? 0 : _basisMethod.CostBasis / _basisMethod.Quantity,
            _commission,
            Price,
            _basisMethod.RealizedGain,
            _dividend,
            _invested,
            Xirr.Default.TryCalculate(_flows, out double xirr) ? xirr : 0,
            twr,
            _flows,
            _holdings);
    }
}
