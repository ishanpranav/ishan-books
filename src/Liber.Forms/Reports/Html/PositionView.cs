// PositionView.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json.Serialization;
using Liber.Positions;

namespace Liber.Forms.Reports.Html;

internal sealed class PositionView
{
    private readonly Security _security;

    public PositionView(Position position, Security security, IReadOnlyCollection<decimal> timeSeries, IReadOnlyCollection<DateTime> labels)
    {
        _security = security;
        Position = position;
        TimeSeries = timeSeries;
        Labels = labels;
    }

    public string? Symbol
    {
        get
        {
            return _security.Symbol;
        }
    }

    public string? Name
    {
        get
        {
            return _security.Name;
        }
    }

    [JsonConverter(typeof(ChartJSColorConverter))]
    public Color Color
    {
        get
        {
            if (_security.Color.IsEmpty)
            {
                return Djb2Color.GetColorFromHash(Colors.BlueBell, _security.Symbol);
            }

            return _security.Color;
        }
    }

    public Position Position { get; }
    public IReadOnlyCollection<decimal> TimeSeries { get; }
    public IReadOnlyCollection<DateTime> Labels { get; }

    public static PositionView FromSecurityPosition(Security security, Position position)
    {
        SortedSet<Price> prices = security.GetPricesAfter(position.Opened);
        decimal[] timeSeries;
        DateTime[] labels;
        int i = 0;

        timeSeries = new decimal[prices.Count];
        labels = new DateTime[prices.Count];

        foreach (Price price in prices)
        {
            timeSeries[i] = price.AdjustedClose ?? price.Close;
            labels[i] = price.Timestamp;
            i++;
        }

        return new PositionView(position, security, timeSeries, labels);
    }
}
