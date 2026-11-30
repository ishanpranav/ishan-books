// CharlesSchwabTrade.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.Globalization;
using CsvHelper.Configuration.Attributes;
using CsvHelper.TypeConversion;

namespace Liber;

public class CharlesSchwabTrade 
{
    public CharlesSchwabTrade()
    {
        Value = new Trade();
    }

    [LocalizedDisplayName("CharlesSchwabTrade.Posted")]
    [Name("Date")]
    [CsvHelper.Configuration.Attributes.TypeConverter(typeof(CharlesSchwabDateConverter))]
    public DateTime Posted
    {
        get
        {
            return Value.Posted;
        }
        set
        {
            Value.Posted = value;
        }
    }

    [LocalizedDisplayName(nameof(Type))]
    [Name("Action")]
    [System.ComponentModel.TypeConverter(typeof(LocalizedEnumConverter<TradeType>))]
    public TradeType Type
    {
        get
        {
            return Value.Type;
        }
        set
        {
            Value.Type = value;
        }
    }

    [LocalizedDisplayName(nameof(Symbol))]
    [Name("Symbol")]
    public string Symbol { get; set; } = string.Empty;

    [LocalizedDisplayName(nameof(Name))]
    [Name("Description")]
    public string Name { get; set; }

    [Default(0)]
    [LocalizedDisplayName(nameof(Quantity))]
    [Name("Quantity")]
    [Optional]
    public decimal Quantity
    {
        get
        {
            return Value.Quantity;
        }
        set
        {
            Value.Quantity = value;
        }
    }

    [CultureInfo("en-US")]
    [Default(0)]
    [LocalizedDisplayName(nameof(Cost))]
    [Name("Price")]
    [NumberStyles(NumberStyles.Currency)]
    [Optional]
    public decimal Cost
    {
        get
        {
            return Value.Cost;
        }
        set
        {
            Value.Cost = value;
        }
    }

    [CultureInfo("en-US")]
    [Default(0)]
    [LocalizedDisplayName(nameof(Commission))]
    [Name("Fees & Comm")]
    [NumberStyles(NumberStyles.Currency)]
    [Optional]
    public decimal Commission
    {
        get
        {
            return Value.Commission;
        }
        set
        {
            Value.Commission = value;
        }
    }

    [Browsable(false)]
    [CultureInfo("en-US")]
    [Default(0)]
    [Name("Amount")]
    [NumberStyles(NumberStyles.Currency)]
    [Optional]
    public decimal Amount { get; set; }

    [Browsable(false)]
    [Ignore]
    public Trade Value { get; set; }
}
