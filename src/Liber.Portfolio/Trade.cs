// Trade.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text.Json.Serialization;
using Humanizer;

namespace Liber;

public class Trade :
    ICloneable,
    IComparable<Trade>,
    IComparable,
    IEquatable<Trade>
{
    internal Security? security;

    public Trade() { }

    public Trade(DateTime posted)
    {
        Posted = posted;
    }

    [JsonConstructor]
    public Trade(
        Guid id,
        Guid securityId,
        DateTime posted,
        TradeType type,
        decimal quantity)
    {
        Id = id;
        SecurityId = securityId;
        Posted = posted;
        Type = type;
        Quantity = quantity;
    }

    public Guid Id { get; internal set; }
    public Guid SecurityId { get; internal set; }
    public DateTime Posted { get; internal set; }
    public TradeType Type { get; internal set; }
    public decimal Quantity { get; internal set; }
    public decimal Cost { get; set; }
    public decimal Commission { get; set; }

    public override string ToString()
    {
        return $"{Posted}: {Type.Humanize()} {Quantity} {security} @ {Cost:c2} ${-Commission:c2}";
    }

    public int CompareTo(object? obj)
    {
        if (obj == null)
        {
            return 1;
        }

        if (obj is not Trade other)
        {
            throw new ArgumentException(message: null, nameof(obj));
        }

        return CompareTo(other);
    }

    public int CompareTo(Trade? other)
    {
        if (other is null)
        {
            return 1;
        }

        int result = Posted.CompareTo(other.Posted); 

        if (result != 0)
        {
            return result;
        }

        if (security != null)
        {
            result = security.CompareTo(other.security);

            if (result != 0)
            {
                return result;
            }
        }

        result = other.Type.CompareTo(Type);

        if (result != 0)
        {
            return result;
        }

        result = other.Quantity.CompareTo(Quantity);

        if (result != 0)
        {
            return result;
        }

        return Id.CompareTo(other.Id);
    }

    public override bool Equals(object? obj)
    {
        if (obj == null)
        {
            return false;
        }

        if (ReferenceEquals(obj, this))
        {
            return true;
        }

        return obj is Trade other && Equals(other);
    }

    public bool Equals(Trade? other)
    {
        if (other is null)
        {
            return false;
        }

        return other.Id == Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public Trade Clone()
    {
        return new Trade(Guid.Empty, SecurityId, Posted, Type, Quantity)
        {
            Cost = Cost,
            Commission = Commission
        };
    }

    object ICloneable.Clone()
    {
        return Clone();
    }

    public static bool operator ==(Trade? left, Trade? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    public static bool operator !=(Trade? left, Trade? right)
    {
        return !(left == right);
    }

    public static bool operator <(Trade? left, Trade? right)
    {
        return left is null ? right is not null : left.CompareTo(right) < 0;
    }

    public static bool operator <=(Trade? left, Trade? right)
    {
        return left is null || left.CompareTo(right) <= 0;
    }

    public static bool operator >(Trade? left, Trade? right)
    {
        return left is not null && left.CompareTo(right) > 0;
    }

    public static bool operator >=(Trade? left, Trade? right)
    {
        return left is null ? right is null : left.CompareTo(right) >= 0;
    }
}
