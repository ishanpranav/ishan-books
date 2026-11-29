// CharlesSchwabDateConverter.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using CsvHelper.Configuration;

namespace CsvHelper.TypeConversion;

public class CharlesSchwabDateConverter : DateTimeConverter
{
    public override object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData)
    {
        if (text == null)
        {
            return null;
        }

        return DateTime.Parse(text.Split(' ')[0]);
    }
}
