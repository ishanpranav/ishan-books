// Wrapped.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Liber.Forms.Reports.Html;

// Serialize with JsonNamingPolicy.CamelCase as the PropertyNamingPolicy. Leave
// DictionaryKeyPolicy unset so that category names such as "COGS" are preserved.
// A null value means "unavailable"; zero is a real value.

/// <summary>
/// Represents the data for the "Accounting Wrapped" report.
/// </summary>
public class Wrapped
{
    private enum Kind { Other, Income, OtherIncome, Expense }

    private sealed record Entry(Transaction Transaction, Account Account, decimal Balance);

    // ASSUMPTION: adjust these member names to match AccountType. This is the only
    // place that names income and expense types.
    private static Kind Classify(AccountType type) => type switch
    {
        AccountType.Income => Kind.Income,
        AccountType.Cost or AccountType.Expense => Kind.Expense,
        _ => Kind.Other
    };

    /// <summary>Calculates the report for an inclusive date range.</summary>
    /// <remarks>Debits are positive balances and credits are negative.</remarks>
    public Wrapped(Company company, DateTime started, DateTime posted, Periodicity periodicity)
    {
        started = started.Date;
        posted = posted.Date;

        if (posted < started)
        {
            throw new ArgumentException("The range must not end before it starts.", nameof(posted));
        }

        CompanyName = company.DisplayName;
        Started = started;
        Posted = posted;
        Periodicity = periodicity.ToString();

        if (CultureInfo.CurrentCulture.Name.Length > 0)
        {
            Locale = CultureInfo.CurrentCulture.Name;
        }

        CultureInfo culture = CultureInfo.GetCultureInfo(Locale);
        Label = $"{started.ToString("d", culture)} - {posted.ToString("d", culture)}";

        // Earlier ranges have the same length. Ranges made of whole months step by
        // months, so that a year is compared with a year even across leap days.
        DateTime next = posted.AddDays(1);
        int months = started.Day == 1 && next.Day == 1 ? (next.Year - started.Year) * 12 + next.Month - started.Month : 0;
        int length = (next - started).Days;
        DateTime RangeStart(int index) => months > 0 ? started.AddMonths(index * months) : started.AddDays((double)index * length);

        // 0 is this range, -1 the one before it, and so on.
        int RangeOf(DateTime date)
        {
            int index = 0;

            while (date.Date < RangeStart(index))
            {
                index--;
            }

            return index;
        }

        List<Entry> all = company.Transactions
            .Where(x => x.Posted.Date <= posted)
            .SelectMany(x => x.Lines.Select(y => new Entry(x, company.GetAccount(y.AccountId), y.Balance)))
            .ToList();
        List<Entry> current = all.Where(x => x.Transaction.Posted.Date >= started).ToList();
        List<Entry> prior = all.Where(x => RangeOf(x.Transaction.Posted) == -1).ToList();

        List<DateTime> starts = GetPeriodStarts(started, posted, periodicity);
        ILookup<int, Entry> byPeriod = current.ToLookup(x => GetPeriodIndex(starts, x.Transaction.Posted));

        // The previous range is divided the same way, for period-by-period comparison.
        List<DateTime> priorStarts = GetPeriodStarts(RangeStart(-1), started.AddDays(-1), periodicity);
        ILookup<int, Entry> byPriorPeriod = prior.ToLookup(x => GetPeriodIndex(priorStarts, x.Transaction.Posted));

        string PeriodLabel(DateTime date) => periodicity switch
        {
            Html.Periodicity.Daily => date.ToString(started.Year == posted.Year ? "MMM d" : "MMM d, yyyy", culture),
            Html.Periodicity.Weekly => "Week of " + date.ToString("MMM d", culture),
            Html.Periodicity.Biweekly => "Two weeks from " + date.ToString("MMM d", culture),
            Html.Periodicity.Monthly => date.ToString(started.Year == posted.Year ? "MMMM" : "MMM yyyy", culture),
            _ => date.Day == 1 && date.Month == 1 ? date.ToString("yyyy", culture) : "Year from " + date.ToString("MMM yyyy", culture)
        };

        // An OtherIncomeExpense account is income for a range if its net balance for
        // that range is a credit, and an expense otherwise.
        HashSet<(Guid, int)> otherIncomeAccounts = all
            .Where(x => x.Account.Type == AccountType.OtherIncomeExpense)
            .GroupBy(x => (x.Account.Id, RangeOf(x.Transaction.Posted)))
            .Where(x => x.Sum(y => y.Balance) < 0)
            .Select(x => x.Key)
            .ToHashSet();

        bool IsOtherIncome(Entry x) => otherIncomeAccounts.Contains((x.Account.Id, RangeOf(x.Transaction.Posted)));
        bool IsOtherExpense(Entry x) => x.Account.Type == AccountType.OtherIncomeExpense && !IsOtherIncome(x);
        bool IsIncome(Entry x) => Classify(x.Account.Type) == Kind.Income || IsOtherIncome(x);
        bool IsExpense(Entry x) => Classify(x.Account.Type) == Kind.Expense || IsOtherExpense(x);

        // Revenue means operating income only, matching the monthly figures.
        static bool IsRevenue(Entry x) => Classify(x.Account.Type) == Kind.Income;
        static decimal Revenue(IEnumerable<Entry> x) => -x.Where(IsRevenue).Sum(y => y.Balance);
        decimal OtherIncome(IEnumerable<Entry> x) => -x.Where(IsOtherIncome).Sum(y => y.Balance);
        decimal Expense(IEnumerable<Entry> x) => x.Where(IsExpense).Sum(y => y.Balance);
        static decimal Cash(IEnumerable<Entry> x) => x.Where(y => y.Account.Type == AccountType.Bank).Sum(y => y.Balance);
        static Dictionary<string, decimal> ByAccount(IEnumerable<Entry> x, int sign) => x
            .GroupBy(y => y.Account.Name)
            .ToDictionary(y => y.Key, y => sign * y.Sum(z => z.Balance));

        // Profit and loss.
        Periods = starts.Select((date, i) =>
        {
            List<Entry> entries = byPeriod[i].ToList();
            decimal Total(AccountType type) => entries.Where(x => x.Account.Type == type).Sum(x => x.Balance);

            return new WrappedPeriod
            {
                Label = PeriodLabel(date),
                Revenue = -Total(AccountType.Income),
                Cogs = Total(AccountType.Cost),
                OperatingExpenses = Total(AccountType.Expense),
                OtherIncome = OtherIncome(entries),
                OtherExpenses = entries.Where(IsOtherExpense).Sum(x => x.Balance)
            };
        }).ToList();

        ExpenseCategories = ByAccount(current.Where(IsExpense), 1);
        PriorPeriods = Enumerable.Range(0, starts.Count)
            .Select(i => byPriorPeriod[i].Any() ? Revenue(byPriorPeriod[i]) : (decimal?)null)
            .ToList();

        if (prior.Count > 0)
        {
            Prior = new WrappedPrior
            {
                Revenue = Revenue(prior),
                Expenses = Expense(prior),
                NetProfit = Revenue(prior) + OtherIncome(prior) - Expense(prior),
                ExpenseCategories = ByAccount(prior.Where(IsExpense), 1)
            };
        }

        History = all
            .GroupBy(x => RangeOf(x.Transaction.Posted))
            .Where(x => x.Key < 0)
            .OrderBy(x => x.Key)
            .Select(x => new WrappedHistory { Started = RangeStart(x.Key), Revenue = Revenue(x) })
            .ToList();

        // A name is a customer if it appears on more income lines than expense
        // lines, and a vendor if the reverse. Ties are settled by amount.
        List<Customer> customers = new List<Customer>();
        List<Vendor> vendors = new List<Vendor>();

        foreach (IGrouping<string?, Entry> party in all.Where(x => x.Transaction.Name != null).GroupBy(x => x.Transaction.Name))
        {
            int score = party.Count(IsIncome) - party.Count(IsExpense);

            if (score > 0 || (score == 0 && Revenue(party) > Expense(party)))
            {
                List<Entry> sales = party.Where(IsRevenue).ToList();

                if (sales.Count > 0)
                {
                    customers.Add(new Customer(
                        party.Key!,
                        sales.Min(x => x.Transaction.Posted.Date),
                        sales.Any(x => x.Transaction.Posted.Date >= started),
                        sales.Any(x => RangeOf(x.Transaction.Posted) == -1),
                        Revenue(sales.Where(x => x.Transaction.Posted.Date >= started)),
                        Revenue(sales.Where(x => RangeOf(x.Transaction.Posted) == -1))));
                }
            }
            else if (party.Any(IsExpense))
            {
                // Cash basis: money that left bank accounts on this name's transactions.
                List<decimal> payments = party
                    .Where(x => x.Transaction.Posted.Date >= started)
                    .GroupBy(x => x.Transaction.Id)
                    .Select(x => -Cash(x))
                    .Where(x => x > 0)
                    .ToList();

                if (payments.Count > 0)
                {
                    vendors.Add(new Vendor(party.Key!, party.Min(x => x.Transaction.Posted.Date), payments.Sum(), payments.Count));
                }
            }
        }

        List<Customer> active = customers.Where(x => x.Active).ToList();

        Customers = active.Select((x, i) => new WrappedCustomer
        {
            Id = i + 1,
            Name = x.Name,
            Revenue = x.Revenue,
            PriorRevenue = x.WasActive ? x.PriorRevenue : null,
            FirstDate = x.FirstDate
        }).ToList();

        Customer? longest = active.OrderBy(x => x.FirstDate).FirstOrDefault();

        CustomerStats = new WrappedCustomerStats
        {
            Active = active.Count,
            New = active.Count(x => x.FirstDate >= started),
            Returning = active.Count(x => x.FirstDate < started),
            RetainedPrior = active.Count(x => x.WasActive),
            PriorActive = customers.Count(x => x.WasActive),
            ReturningRevenue = active.Where(x => x.FirstDate < started).Sum(x => x.Revenue),
            LongestYears = longest == null ? null : GetYears(longest.FirstDate, posted),
            LongestRelationshipName = longest?.Name
        };

        Vendors = vendors.Select(x => new WrappedVendor { Name = x.Name, Paid = x.Paid, Years = GetYears(x.FirstDate, posted), Payments = x.Payments }).ToList();
        VendorStats = new WrappedVendorStats
        {
            PaidCount = vendors.Count,
            NewCount = vendors.Count(x => x.FirstDate >= started),
            PaymentCount = vendors.Sum(x => x.Payments),
            TotalPaid = vendors.Sum(x => x.Paid)
        };

        // Cash: each transaction's net effect on bank accounts, so transfers cancel.
        var moves = current
            .GroupBy(x => x.Transaction.Id)
            .Select(x => (Period: GetPeriodIndex(starts, x.First().Transaction.Posted), Amount: Cash(x)))
            .ToList();
        decimal endingCash = Cash(all);

        CashFlow = new WrappedCashFlow
        {
            Inflows = moves.Where(x => x.Amount > 0).Sum(x => x.Amount),
            Outflows = -moves.Where(x => x.Amount < 0).Sum(x => x.Amount),
            EndingCash = endingCash,
            BeginningCash = endingCash - Cash(current),
            PeriodNet = Enumerable.Range(0, starts.Count).Select(i => (decimal?)moves.Where(x => x.Period == i).Sum(x => x.Amount)).ToList(),
            LargestInflow = moves.Where(x => x.Amount > 0).Max(x => (decimal?)x.Amount),
            LargestOutflow = -moves.Where(x => x.Amount < 0).Min(x => (decimal?)x.Amount),
            RunwayMonths = Expense(current) > 0 ? Math.Round(endingCash / (Expense(current) / (length / 30.4375m)), 1) : null
        };

        // Balance sheet.
        static bool IsEquity(Entry x) => x.Account.Type == AccountType.Equity || x.Account.Type.IsTemporary();
        decimal assets = all.Where(x => x.Account.Type.IsAsset()).Sum(x => x.Balance);

        Balance = new WrappedBalance
        {
            Assets = assets,
            Liabilities = -all.Where(x => !x.Account.Type.IsAsset() && !IsEquity(x)).Sum(x => x.Balance),
            Equity = -all.Where(IsEquity).Sum(x => x.Balance),
            PriorEquity = prior.Count == 0 ? null : -all.Where(x => x.Transaction.Posted.Date < started && IsEquity(x)).Sum(x => x.Balance)
        };

        // Activity.
        List<Transaction> transactions = current.Select(x => x.Transaction).Distinct().ToList();
        var days = transactions.GroupBy(x => x.Posted.Date).OrderByDescending(x => x.Count()).FirstOrDefault();
        List<int?> counts = Enumerable.Range(0, starts.Count).Select(i => (int?)transactions.Count(x => GetPeriodIndex(starts, x.Posted) == i)).ToList();

        Activity = new WrappedActivity
        {
            Transactions = transactions.Count,
            Checks = company.GetChecks().Count(x => x.Transaction.Posted.Date >= started && x.Transaction.Posted.Date <= posted),
            BankDeposits = current.Count(x => x.Account.Type == AccountType.Bank && x.Balance > 0),
            Reconciliations = company.Transactions
                .SelectMany(x => x.Lines)
                .Where(x => x.Reconciled?.Date >= started && x.Reconciled?.Date <= posted)
                .Select(x => (x.AccountId, x.Reconciled))
                .Distinct()
                .Count(),
            BankAccounts = company.Accounts.Count(x => x.Type == AccountType.Bank),
            BusiestDay = days?.Key.ToString("MMMM d", culture),
            BusiestPeriod = transactions.Count == 0 ? null : PeriodLabel(starts[counts.IndexOf(counts.Max())]),
            MostCommonCategory = current.Where(IsExpense).GroupBy(x => x.Account.Name).OrderByDescending(x => x.Count()).FirstOrDefault()?.Key,
            PeriodCounts = counts
        };

        // Events.
        var sales2 = current
            .Where(IsRevenue)
            .GroupBy(x => x.Transaction.Id)
            .Select(x => (Date: x.First().Transaction.Posted.Date, Amount: Revenue(x)))
            .Where(x => x.Amount > 0)
            .OrderBy(x => x.Date)
            .ToList();
        var bestDay = sales2.GroupBy(x => x.Date).Select(x => (Date: x.Key, Amount: x.Sum(y => y.Amount))).OrderByDescending(x => x.Amount).FirstOrDefault();
        string? milestone = null;
        decimal running = 0;

        foreach (var sale in sales2)
        {
            running += sale.Amount;

            if (running >= 1_000_000)
            {
                milestone = sale.Date.ToString("MMMM d", culture);

                break;
            }
        }

        HashSet<string> earlier = all.Where(x => IsRevenue(x) && x.Transaction.Posted.Date < started).Select(x => x.Account.Name).ToHashSet();

        Events = new WrappedEvents
        {
            HighestRevenueDay = sales2.Count == 0 ? null : bestDay.Date.ToString("MMMM d", culture),
            HighestRevenueDayAmount = sales2.Count == 0 ? null : bestDay.Amount,
            HighestSale = sales2.Max(x => (decimal?)x.Amount),
            AverageSale = sales2.Count == 0 ? null : sales2.Average(x => x.Amount),
            MillionMilestone = milestone,
            RevenueByService = ByAccount(current.Where(IsRevenue), -1),
            NewRevenueStreams = prior.Count == 0 ? null : current.Where(IsRevenue).Select(x => x.Account.Name).Distinct().Count(x => !earlier.Contains(x)),
            BestWeekday = sales2.Count == 0 ? null : culture.DateTimeFormat.GetDayName(sales2.GroupBy(x => x.Date.DayOfWeek).OrderByDescending(x => x.Sum(y => y.Amount)).First().Key),
            LargestExpense = current.Where(IsExpense).Max(x => (decimal?)x.Balance)
        };

        // Streaks within the year.
        static int Longest(IEnumerable<bool> values)
        {
            int best = 0;
            int run = 0;

            foreach (bool value in values)
            {
                run = value ? run + 1 : 0;
                best = Math.Max(best, run);
            }

            return best;
        }

        Extras = new WrappedExtras
        {
            LongestRevenueGrowthStreak = Longest(Periods.Skip(1).Zip(Periods, (next, last) => next.Revenue > last.Revenue)),
            ConsecutiveProfitablePeriods = Longest(Periods.Select(x => x.Revenue + x.OtherIncome - x.Cogs - x.OperatingExpenses - x.OtherExpenses > 0))
        };
    }

    private sealed record Customer(string Name, DateTime FirstDate, bool Active, bool WasActive, decimal Revenue, decimal PriorRevenue);

    private sealed record Vendor(string Name, DateTime FirstDate, decimal Paid, int Payments);

    private static List<DateTime> GetPeriodStarts(DateTime started, DateTime posted, Periodicity periodicity)
    {
        List<DateTime> results = new List<DateTime>();
        int i = 0;

        // Offsets are measured from the start to avoid drifting at month ends.
        for (DateTime date = started; date <= posted; i++)
        {
            results.Add(date);

            date = periodicity switch
            {
                Html.Periodicity.Daily => started.AddDays(i + 1),
                Html.Periodicity.Weekly => started.AddDays(7 * (i + 1)),
                Html.Periodicity.Biweekly => started.AddDays(14 * (i + 1)),
                Html.Periodicity.Monthly => started.AddMonths(i + 1),
                Html.Periodicity.Annually => started.AddYears(i + 1),
                _ => throw new ArgumentOutOfRangeException(nameof(periodicity))
            };
        }

        return results;
    }

    private static int GetPeriodIndex(List<DateTime> starts, DateTime date)
    {
        int index = starts.BinarySearch(date.Date);

        return index >= 0 ? index : ~index - 1;
    }

    private static int GetYears(DateTime started, DateTime posted)
    {
        int result = posted.Year - started.Year;

        return started.AddYears(result) > posted ? result - 1 : result;
    }

    public string? CompanyName { get; set; }
    public DateTime Started { get; set; }
    public DateTime Posted { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Periodicity { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public string Locale { get; set; } = "en-US";
    public string SoftwareName { get; set; } = SystemFeatures.ApplicationName;

    public IReadOnlyList<WrappedPeriod> Periods { get; set; } = Array.Empty<WrappedPeriod>();
    public WrappedPrior Prior { get; set; } = new WrappedPrior();
    public IReadOnlyList<decimal?> PriorPeriods { get; set; } = Array.Empty<decimal?>();
    public IReadOnlyList<WrappedHistory> History { get; set; } = Array.Empty<WrappedHistory>();
    public IReadOnlyList<WrappedCustomer> Customers { get; set; } = Array.Empty<WrappedCustomer>();
    public WrappedCustomerStats CustomerStats { get; set; } = new WrappedCustomerStats();
    public IReadOnlyDictionary<string, decimal> ExpenseCategories { get; set; } = new Dictionary<string, decimal>();
    public IReadOnlyList<WrappedVendor> Vendors { get; set; } = Array.Empty<WrappedVendor>();
    public WrappedVendorStats VendorStats { get; set; } = new WrappedVendorStats();
    public WrappedCashFlow CashFlow { get; set; } = new WrappedCashFlow();
    public WrappedActivity Activity { get; set; } = new WrappedActivity();
    public WrappedBalance Balance { get; set; } = new WrappedBalance();
    public WrappedEvents Events { get; set; } = new WrappedEvents();
    public WrappedExtras Extras { get; set; } = new WrappedExtras();
}

public class WrappedPeriod
{
    public string? Label { get; set; }
    public decimal? Revenue { get; set; }
    public decimal? Cogs { get; set; }
    public decimal? OperatingExpenses { get; set; }
    public decimal? OtherIncome { get; set; }
    public decimal? OtherExpenses { get; set; }
}

public class WrappedPrior
{
    public decimal? Revenue { get; set; }
    public decimal? Expenses { get; set; }
    public decimal? NetProfit { get; set; }
    public int? Customers { get; set; }
    public IReadOnlyDictionary<string, decimal> ExpenseCategories { get; set; } = new Dictionary<string, decimal>();
}

public class WrappedHistory
{
    public DateTime Started { get; set; }
    public decimal? Revenue { get; set; }
}

public class WrappedCustomer
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal? Revenue { get; set; }
    public decimal? PriorRevenue { get; set; }
    public DateTime? FirstDate { get; set; }
}

public class WrappedCustomerStats
{
    public int? Active { get; set; }
    public int? New { get; set; }
    public int? Returning { get; set; }
    public int? RetainedPrior { get; set; }
    public int? PriorActive { get; set; }
    public decimal? ReturningRevenue { get; set; }
    public int? LongestYears { get; set; }
    public string? LongestRelationshipName { get; set; }
}

public class WrappedVendor
{
    public string? Name { get; set; }
    public decimal? Paid { get; set; }
    public int? Years { get; set; }
    public int? Payments { get; set; }
}

public class WrappedVendorStats
{
    public int? PaidCount { get; set; }
    public int? NewCount { get; set; }
    public int? PaymentCount { get; set; }
    public decimal? TotalPaid { get; set; }
}

public class WrappedCashFlow
{
    public decimal? Inflows { get; set; }
    public decimal? Outflows { get; set; }
    public decimal? Operating { get; set; }
    public decimal? EndingCash { get; set; }
    public decimal? BeginningCash { get; set; }
    public IReadOnlyList<decimal?> PeriodNet { get; set; } = Array.Empty<decimal?>();
    public decimal? LargestInflow { get; set; }
    public decimal? LargestOutflow { get; set; }
    public decimal? RunwayMonths { get; set; }
}

public class WrappedActivity
{
    public int? Transactions { get; set; }
    public int? JournalEntries { get; set; }
    public int? Bills { get; set; }
    public int? Checks { get; set; }
    public int? ElectronicPayments { get; set; }
    public int? BankDeposits { get; set; }
    public int? Reconciliations { get; set; }
    public int? Receipts { get; set; }
    public int? PurchaseOrders { get; set; }
    public int? BankAccounts { get; set; }
    public int? Categorized { get; set; }
    public string? BusiestDay { get; set; }
    public string? BusiestPeriod { get; set; }
    public decimal? ElectronicPaymentPercent { get; set; }
    public string? MostCommonCategory { get; set; }
    public IReadOnlyList<int?> PeriodCounts { get; set; } = Array.Empty<int?>();
}

public class WrappedBalance
{
    public decimal? Assets { get; set; }
    public decimal? Liabilities { get; set; }
    public decimal? Equity { get; set; }
    public decimal? CurAssets { get; set; }
    public decimal? CurLiabilities { get; set; }
    public decimal? PriorEquity { get; set; }
    public decimal? Debt { get; set; }
    public decimal? DebtPaid { get; set; }
    public decimal? FixedAssetsPurchased { get; set; }
    public decimal? RetainedEarningsGrowth { get; set; }
}

public class WrappedEvents
{
    public string? HighestRevenueDay { get; set; }
    public decimal? HighestRevenueDayAmount { get; set; }
    public decimal? HighestSale { get; set; }
    public decimal? AverageSale { get; set; }
    public string? MillionMilestone { get; set; }
    public IReadOnlyDictionary<string, decimal> RevenueByService { get; set; } = new Dictionary<string, decimal>();
    public int? NewRevenueStreams { get; set; }
    public string? BestWeekday { get; set; }
    public string? MostPopularPaymentMethod { get; set; }
    public decimal? LargestExpense { get; set; }
}

public class WrappedExtras
{
    public decimal? ExpenseReduction { get; set; }
    public string? ExpenseReductionBasis { get; set; }
    public int? LongestRevenueGrowthStreak { get; set; }
    public int? ConsecutiveProfitablePeriods { get; set; }
}
