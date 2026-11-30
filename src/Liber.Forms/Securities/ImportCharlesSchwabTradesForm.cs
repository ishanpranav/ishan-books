// ImportCharlesSchwabTradesForm.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Liber.Forms.Accounts;

namespace Liber.Forms.Securities;

internal partial class ImportCharlesSchwabTradesForm : ImportForm
{
    private readonly Portfolio _portfolio;
    private readonly List<CharlesSchwabTrade> _trades;

    public ImportCharlesSchwabTradesForm(Portfolio portfolio, IReadOnlyCollection<CharlesSchwabTrade> trades)
    {
        _trades = new List<CharlesSchwabTrade>(trades.Count);

        foreach (CharlesSchwabTrade trade in trades)
        {
            switch (trade.Type)
            {
                case TradeType.None: continue;
                case TradeType.Adjustment:
                    if (trade.Amount < 0)
                    {
                        trade.Type = TradeType.Sale;
                    }
                    else
                    {
                        trade.Type = TradeType.Purchase;
                    }
                    break;
            }

            if (trade.Quantity == 0)
            {
                trade.Commission -= Math.Sign((int)trade.Type) * trade.Amount;
                trade.Cost = 0;
            }
            else if (trade.Quantity < 0)
            {
                trade.Type = TradeType.Sale;
                trade.Quantity = -trade.Quantity;
            }

            _trades.Add(trade);
        }

        SetDataSource(_trades);

        _portfolio = portfolio;
    }

    protected override void CommitChanges()
    {
        foreach (CharlesSchwabTrade trade in _trades)
        {
            if (!_portfolio.TryGetSecurity(trade.Symbol, out Security? security))
            {
                security = new Security(trade.Symbol)
                {
                    Name = trade.Name
                };

                _portfolio.AddSecurity(security);
            }

            _portfolio.AddTrade(new Trade(Guid.Empty, security.Id, trade.Value.Posted, trade.Type, trade.Quantity)
            {
                Cost = trade.Cost,
                Commission = trade.Commission
            });
        }
    }
}
