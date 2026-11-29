// TradeType.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System.ComponentModel;
using CsvHelper.Configuration.Attributes;

namespace Liber;

public enum TradeType
{
    [LocalizedDescription(nameof(None))]
    [Name("", "Credit Interest", "Qual Div Reinvest", "Reinvest Dividend", "Qualified Dividend", "MoneyLink Transfer", "Cash Dividend", "Journal", "Reinvestment Adj", "Stock Split")]
    None = 0,

    [LocalizedDescription(nameof(Purchase))]
    [Name("BUY", "Buy", "Reinvest Shares")]
    Purchase = 1,

    [LocalizedDescription(nameof(Sale))]
    [Name("SELL", "Sell", "Full Redemption Adj", "Full Redemption")]
    Sale = -1,

    [LocalizedDescription(nameof(Adjustment))]
    [Name("Cash/Stock Merger", "Cash In Lieu", "Bond Interest", "Foreign Tax Paid")]
    Adjustment = 2
}
