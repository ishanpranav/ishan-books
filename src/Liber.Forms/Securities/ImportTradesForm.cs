// ImportTradesForm.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Liber.AlphaVantage;
using Liber.Forms.Accounts;
using Liber.Forms.Forms;

namespace Liber.Forms.Securities;

internal partial class ImportTradesForm : ImportForm
{
    private readonly Portfolio _portfolio;
    private readonly FormFactory _factory;
    private readonly List<YahooFinanceTrade> _trades;
    private readonly AlphaVantageClient _client;

    public ImportTradesForm(
        Portfolio portfolio,
        FormFactory factory,
        IReadOnlyCollection<YahooFinanceTrade> trades,
        AlphaVantageClient client)
    {
        _trades = new List<YahooFinanceTrade>(trades);

        SetDataSource(_trades);

        _portfolio = portfolio;
        _factory = factory;
        _client = client;
    }

    protected override void CommitChanges()
    {
        _factory.Kill(typeof(SecuritiesForm).GUID);

        foreach (YahooFinanceTrade trade in _trades)
        {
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

        _factory.Register(typeof(SecuritiesForm).GUID, new SecuritiesForm(_portfolio, _client)
        {
            TabPage = SecuritiesFormTabPage.Trades
        });
    }
}
