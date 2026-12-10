// FlowView.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using CsvHelper.Configuration.Attributes;

namespace Liber.Forms.Securities;

internal sealed class FlowView
{
    [Format("yyyy-MM-dd")]
    public DateTime Date { get; set; }

    public string Symbol { get; set; } = string.Empty;

    [Format("0.0000")]
    public double Amount { get; set; }
}
