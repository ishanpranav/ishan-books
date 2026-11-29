// PositionView.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.Json.Serialization;

namespace Liber.Forms.Reports.Html;

internal sealed class PositionView
{
    public PositionView(Position position, IReadOnlyCollection<decimal> timeSeries, IReadOnlyCollection<DateTime> labels)
    {
        Position = position;
        TimeSeries = timeSeries;
        Labels = labels;
    }

    public string? Symbol
    {
        get
        {
            return Position.Security.Symbol;
        }
    }

    public string? Name
    {
        get
        {
            return Position.Security.Name;
        }
    }

    [JsonConverter(typeof(ChartJSColorConverter))]
    public Color Color
    {
        get
        {
            if (Position.Security.Color.IsEmpty)
            {
                return Djb2Color.GetColorFromHash(Colors.BlueBell, Position.Security.Symbol);
            }

            return Position.Security.Color;
        }
    }

    public Position Position { get; }
    public IReadOnlyCollection<decimal> TimeSeries { get; }
    public IReadOnlyCollection<DateTime> Labels { get; }
}
