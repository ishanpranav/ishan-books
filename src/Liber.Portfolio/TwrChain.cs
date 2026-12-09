// TwrChain.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

namespace Liber;

internal sealed class TwrChain
{
    private double _growth = 1;
    private bool _hasReturn;
    private decimal _dividend;

    public decimal StartValue { get; private set; }
    public bool IsValid { get; private set; } = true;

    public double Value
    {
        get
        {
            return IsValid && _hasReturn ? _growth - 1 : 0;
        }
    }

    public void AddDividend(decimal amount)
    {
        _dividend += amount;
    }

    public void Invalidate()
    {
        IsValid = false;
    }

    public void Close(decimal endValue)
    {
        if (StartValue > 0)
        {
            _growth *= (double)((endValue + _dividend) / StartValue);
            _hasReturn = true;
        }

        _dividend = 0;
    }

    public void Restart(decimal startValue)
    {
        StartValue = startValue;
        _dividend = 0;
    }
}
