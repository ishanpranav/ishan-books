// HtmlPortfolioReport.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using Liber.BasisMethods;
using Liber.Positions;

namespace Liber.Forms.Reports.Html;

[ClassInterface(ClassInterfaceType.AutoDual)]
[ComVisible(true)]
public class HtmlPortfolioReport
{
    private readonly Portfolio _portfolio;

    public HtmlPortfolioReport(Portfolio portfolio)
    {
        _portfolio = portfolio;
    }

    public string Title
    {
        get
        {
            return _portfolio.DisplayName;
        }
        set
        {
            _portfolio.Name = value;
        }
    }

    public string GetPosition()
    {
        PortfolioPosition? position = _portfolio.GetPosition(DateTime.Today, () => new FifoBasisMethod());

        if (position == null || position.IsEmpty)
        {
            return "{}";
        }

        return JsonSerializer.Serialize(PositionView.FromSecurityPosition(new Security(), position), SerializationOptions.HtmlJson);
    }

    public string GetPositions()
    {
        List<PositionView> items = new List<PositionView>();
        DateTime today = DateTime.Today;

        foreach (Security security in _portfolio.Securities)
        {
            Position position = security.GetPosition(today, new FifoBasisMethod());

            if (position.IsEmpty)
            {
                continue;
            }

            items.Add(PositionView.FromSecurityPosition(security, position));
        }

        return JsonSerializer.Serialize(items, SerializationOptions.HtmlJson);
    }
}
