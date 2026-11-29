// ImportYahooFinanceTradesForm.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Liber.Forms.Accounts;

namespace Liber.Forms.Securities;

internal partial class ImportYahooFinanceTradesForm : ImportForm
{
    private readonly Portfolio _portfolio;
    private readonly List<YahooFinanceTrade> _trades;

    public ImportYahooFinanceTradesForm(Portfolio portfolio, IReadOnlyCollection<YahooFinanceTrade> trades)
    {
        _trades = new List<YahooFinanceTrade>(trades);

        SetDataSource(_trades);

        _portfolio = portfolio;
    }

    protected override void CommitChanges()
    {
        foreach (YahooFinanceTrade trade in _trades)
        {
            if (trade.Value.Type == TradeType.None)
            {
                continue;
            }

            if (!_portfolio.TryGetSecurity(trade.Symbol, out Security? security))
            {
                security = new Security(trade.Symbol);

                _portfolio.AddSecurity(security);
            }

            _portfolio.AddTrade(new Trade(Guid.Empty, security.Id, trade.Value.Posted, trade.Value.Type, trade.Value.Quantity)
            {
                Cost = trade.Value.Cost,
                Commission = trade.Value.Commission
            });
        }
    }
}
