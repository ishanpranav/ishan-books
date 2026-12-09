// Xirr.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

namespace Liber.Financial;

public sealed class Xirr
{
    private static Xirr? s_xirr;

    public static Xirr Default
    {
        get
        {
            if (s_xirr == null)
            {
                s_xirr = new Xirr();
            }

            return s_xirr;
        }
    }

    public double MinX { get; set; } = -20;
    public double MaxX { get; set; } = 20;
    public double ScanStep { get; set; } = 0.25;
    public double Tolerance { get; set; } = 1e-13;
    public int MaxIterations { get; set; } = 100;

    public bool TryCalculate(
        IEnumerable<(DateTime Date, double Amount)> flows,
        out double rate,
        double guess = 0.1)
    {
        rate = 0;

        if (guess <= -1 || double.IsNaN(guess) || double.IsInfinity(guess))
        {
            return false;
        }

        List<(DateTime Date, double Amount)> flowList = flows
            .Where(x => x.Amount != 0)
            .ToList();

        if (!flowList.Any(x => x.Amount > 0) || !flowList.Any(x => x.Amount < 0))
        {
            return false;
        }

        DateTime start = flowList.Min(x => x.Date).Date;
        double[] amounts = new double[flowList.Count];
        double[] years = new double[flowList.Count];

        for (int i = 0; i < flowList.Count; i++)
        {
            amounts[i] = flowList[i].Amount;
            years[i] = (flowList[i].Date.Date - start).Days / 365.0;
        }

        double x0 = Math.Log(1 + guess);

        if (TryNewton(amounts, years, x0, out double x) || TryScan(amounts, years, x0, out x))
        {
            rate = Math.Exp(x) - 1;

            return true;
        }

        return false;
    }

    private static (double Value, double Derivative) Evaluate(double[] amounts, double[] years, double x)
    {
        double value = 0;
        double derivative = 0;

        for (int i = 0; i < amounts.Length; i++)
        {
            double term = amounts[i] * Math.Exp(-x * years[i]);

            value += term;
            derivative -= years[i] * term;
        }

        return (value, derivative);
    }

    private bool TryNewton(double[] amounts, double[] years, double x, out double result)
    {
        result = 0;

        for (int i = 0; i < MaxIterations; i++)
        {
            (double value, double derivative) = Evaluate(amounts, years, x);

            if (!double.IsFinite(value) || !double.IsFinite(derivative) || derivative == 0)
            {
                return false;
            }

            double next = x - value / derivative;

            if (next < MinX || next > MaxX || double.IsNaN(next))
            {
                return false;
            }

            if (Math.Abs(next - x) < Tolerance)
            {
                result = next;

                return true;
            }

            x = next;
        }

        return false;
    }

    private bool TryScan(double[] amounts, double[] years, double x0, out double result)
    {
        result = 0;

        bool found = false;
        double left = MinX;
        double leftValue = Evaluate(amounts, years, left).Value;

        while (left < MaxX)
        {
            double right = Math.Min(left + ScanStep, MaxX);
            double rightValue = Evaluate(amounts, years, right).Value;

            if (double.IsFinite(leftValue) && double.IsFinite(rightValue) && leftValue * rightValue <= 0)
            {
                double root = Bisect(amounts, years, left, right, leftValue);

                if (!found || Math.Abs(root - x0) < Math.Abs(result - x0))
                {
                    result = root;
                    found = true;
                }
            }

            left = right;
            leftValue = rightValue;
        }

        return found;
    }

    private double Bisect(double[] amounts, double[] years, double low, double high, double lowValue)
    {
        for (int i = 0; i < 200 && high - low > Tolerance; i++)
        {
            double middle = (low + high) / 2;
            double middleValue = Evaluate(amounts, years, middle).Value;

            if (middleValue * lowValue <= 0)
            {
                high = middle;
            }
            else
            {
                low = middle;
                lowValue = middleValue;
            }
        }

        return (low + high) / 2;
    }
}
