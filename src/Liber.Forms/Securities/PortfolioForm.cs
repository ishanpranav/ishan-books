// PortfolioForm.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Liber.AlphaVantage;
using Liber.AlphaVantage.AlphaVantageResponses;
using Liber.BasisMethods;
using Liber.Forms.Documents;
using Liber.Forms.Properties;
using Liber.Forms.Reports.Html;
using Liber.Forms.Saving;
using Liber.Positions;
using Liber.Sqlite;
using Liber.Sqlite.SqliteSerializers;

namespace Liber.Forms.Securities;

// TODO: clean up code and replace strings with resources where appropriate

internal partial class PortfolioForm : Form, IDocumentEditor<Portfolio>
{
    private const int SqliteFilterIndex = 1;
    private const int JsonFilterIndex = 2;
    private const int CsvFilterIndex = 3;
    private const int AssumedSize = 100;

    private static readonly SqlitePortfolioSerializer s_sqliteSerializer = new SqlitePortfolioSerializer();

    private readonly AlphaVantageClient _client;

    private HtmlPortfolioReport? _report;
    private Portfolio _portfolio;

    private bool _securitiesLoaded;
    private bool _tradesLoaded;
    private bool _pricesLoaded;
    private bool _dividendsLoaded;

    public PortfolioForm(Portfolio value, AlphaVantageClient client)
    {
        InitializeComponent();
        SystemFeatures.Initialize(this);

        typeColumn.ValueType = typeof(TradeType);
        typeColumn.DataSource = Enum.GetValues<TradeType>();
        costColumn.ValueType = typeof(decimal);
        quantityColumn.ValueType = typeof(decimal);
        commissionColumn.ValueType = typeof(decimal);
        closeColumn.ValueType = typeof(decimal);
        adjustedCloseColumn.ValueType = typeof(decimal);
        valueColumn.ValueType = typeof(decimal);
        postedColumn.ValueType = typeof(DateTime);
        priceTimestampColumn.ValueType = typeof(DateTime);
        dividendTimestampColumn.ValueType = typeof(DateTime);
        dividendPaidColumn.ValueType = typeof(DateTime);
        costColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        quantityColumn.DefaultCellStyle.Format = "0.0000";
        commissionColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        closeColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        adjustedCloseColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        valueColumn.DefaultCellStyle.Format = DecimalExtensions.Format;

        foreach (DataGridViewEx grid in new DataGridViewEx[] { securityDataGridView, tradeDataGridView, priceDataGridView, dividendDataGridView })
        {
            grid.AllowUserToAddRows = true;
            grid.AllowUserToDeleteRows = true;
        }

        SetValue(value);

        _client = client;
        Document = new DocumentModel<Portfolio>(this, nameof(Settings.Default.PortfolioRecentPaths), new Dictionary<string, IEnumerable<string>>()
        {
            { Resources.JsonExtension, new string[] { "json" } },
            { Resources.SqliteExtension, new string[] { "db", "sqlite", "sqlite3", "db3", "s3db", "sl3" } },
            { Resources.CsvExtension, new string[] { "csv" } }
        });

        _tabControl.SelectedIndexChanged += OnTabControlSelectedIndexChanged;

        // TODO: custom data grid view columns for enums: replace enum columns with drop downs
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public SecuritiesFormTabPage TabPage
    {
        get
        {
            return (SecuritiesFormTabPage)_tabControl.SelectedIndex;
        }
        set
        {
            _tabControl.SelectedIndex = (int)value;
        }
    }

    public DocumentModel<Portfolio> Document { get; }

    public Portfolio Value
    {
        get
        {
            return _portfolio;
        }
    }

    ToolStripMenuItem IDocumentEditor<Portfolio>.RecentPathsToolStripMenuItem
    {
        get
        {
            return recentPathsToolStripMenuItem;
        }
    }

    ToolStripSeparator IDocumentEditor<Portfolio>.RecentPathsToolStripSeparator
    {
        get
        {
            return recentPathsToolStripSeparator;
        }
    }

    string IDocumentEditor<Portfolio>.DocumentName
    {
        get
        {
            return _portfolio.DisplayName;
        }
    }

    [MemberNotNull(nameof(_portfolio))]
    public void SetValue(Portfolio value)
    {
        if (_portfolio != null)
        {
            _portfolio.NameChanged -= OnPortfolioNameChanged;
        }

        _portfolio = value;
        _report = new HtmlPortfolioReport(value);
        nameToolStripTextBox.Text = value.DisplayName;
        value.NameChanged += OnPortfolioNameChanged;

        InitializePortfolio();
    }

    private async void OnLoad(object sender, EventArgs e)
    {
        await _webView.InitializeWebViewAsync();

        InitializePortfolio();
        InitializeDashboard();
    }

    private void InitializeDashboard()
    {
        try
        {
            _webView.CoreWebView2.RemoveHostObjectFromScript("report");
        }
        catch (COMException) { }

        _webView.CoreWebView2.AddHostObjectToScript("report", _report);
        _webView.CoreWebView2.Navigate(Path.GetFullPath(Path.Combine("pages", Path.ChangeExtension("portfolio-dashboard", "htm"))));
    }

    private void InitializePortfolio()
    {
        securityDataGridView.Rows.Clear();
        tradeDataGridView.Rows.Clear();
        priceDataGridView.Rows.Clear();
        dividendDataGridView.Rows.Clear();

        _securitiesLoaded = false;
        _tradesLoaded = false;
        _pricesLoaded = false;
        _dividendsLoaded = false;

        LoadVisibleGrids();
    }

    private void OnTabControlSelectedIndexChanged(object? sender, EventArgs e)
    {
        LoadVisibleGrids();
    }

    private static bool IsOnTab(Control control, TabPage? page)
    {
        for (Control? current = control; current != null; current = current.Parent)
        {
            if (current == page)
            {
                return true;
            }
        }

        return false;
    }

    private void LoadVisibleGrids()
    {
        TabPage? page = _tabControl.SelectedTab;

        if (IsOnTab(securityDataGridView, page))
        {
            LoadSecurities();
        }

        if (IsOnTab(tradeDataGridView, page))
        {
            LoadTrades();
        }

        if (IsOnTab(priceDataGridView, page))
        {
            LoadPrices();
        }

        if (IsOnTab(dividendDataGridView, page))
        {
            LoadDividends();
        }
    }

    private static DataGridViewRow CreateRow(DataGridView grid, params object?[] values)
    {
        DataGridViewRow row = new DataGridViewRow();

        row.CreateCells(grid, values!);

        return row;
    }

    private static void FillGrid(DataGridView grid, List<DataGridViewRow> rows)
    {
        grid.SuspendLayout();

        try
        {
            grid.Rows.AddRange(rows.ToArray());
            grid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        }
        finally
        {
            grid.ResumeLayout();
        }
    }

    private void LoadSecurities()
    {
        if (_securitiesLoaded)
        {
            return;
        }

        _securitiesLoaded = true;

        List<DataGridViewRow> rows = new List<DataGridViewRow>();

        foreach (Security security in _portfolio.Securities)
        {
            DataGridViewRow row = CreateRow(
                securityDataGridView,
                security.Symbol,
                security.Name ?? string.Empty,
                security.Color);

            row.Tag = security.Id;

            rows.Add(row);
        }

        FillGrid(securityDataGridView, rows);
    }

    private void LoadTrades()
    {
        if (_tradesLoaded)
        {
            return;
        }

        _tradesLoaded = true;

        List<DataGridViewRow> rows = new List<DataGridViewRow>();

        foreach (Security security in _portfolio.Securities)
        {
            foreach (Trade trade in security.Trades)
            {
                rows.Add(CreateRow(
                    tradeDataGridView,
                    security.Symbol,
                    trade.Posted,
                    trade.Type,
                    trade.Quantity,
                    trade.Cost,
                    trade.Commission));
            }
        }

        FillGrid(tradeDataGridView, rows);
    }

    private void LoadPrices()
    {
        if (_pricesLoaded)
        {
            return;
        }

        _pricesLoaded = true;

        List<DataGridViewRow> rows = new List<DataGridViewRow>();

        foreach (Security security in _portfolio.Securities)
        {
            foreach (Price price in security.Prices)
            {
                rows.Add(CreateRow(
                    priceDataGridView,
                    security.Symbol,
                    price.Timestamp,
                    price.Close,
                    price.AdjustedClose ?? 0));
            }
        }

        FillGrid(priceDataGridView, rows);
    }

    private void LoadDividends()
    {
        if (_dividendsLoaded)
        {
            return;
        }

        _dividendsLoaded = true;

        List<DataGridViewRow> rows = new List<DataGridViewRow>();

        foreach (Security security in _portfolio.Securities)
        {
            foreach (Dividend dividend in security.Dividends)
            {
                rows.Add(CreateRow(
                    dividendDataGridView,
                    security.Symbol,
                    dividend.Timestamp,
                    dividend.Paid,
                    dividend.Value));
            }
        }

        FillGrid(dividendDataGridView, rows);
    }

    private sealed record SecurityEntry(Guid Id, string Symbol, string? Name, Color Color);
    private sealed record TradeEntry(string Symbol, DateTime Posted, TradeType Type, decimal Cost, decimal Quantity, decimal Commission);
    private sealed record PriceEntry(string Symbol, DateTime Timestamp, decimal Close, decimal? AdjustedClose);
    private sealed record DividendEntry(string Symbol, DateTime Timestamp, DateTime Paid, decimal Value);

    private bool CommitChanges()
    {
        securityDataGridView.EndEdit();
        tradeDataGridView.EndEdit();
        priceDataGridView.EndEdit();
        dividendDataGridView.EndEdit();

        List<SecurityEntry>? securities = null;
        List<TradeEntry>? trades = null;
        List<PriceEntry>? prices = null;
        List<DividendEntry>? dividends = null;

        try
        {
            HashSet<string> symbols = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase);

            if (_securitiesLoaded)
            {
                securities = ReadRows(securityDataGridView, "Securities", row =>
                {
                    string symbol = ReadText(row, securitySymbolColumn);

                    if (symbol.Length == 0)
                    {
                        throw new FormatException("A symbol is required.");
                    }

                    string name = ReadText(row, nameColumn);

                    return new SecurityEntry(
                        row.Tag is Guid id ? id : Guid.Empty,
                        symbol,
                        name.Length == 0 ? null : name,
                        ReadColor(row, colorColumn));
                });

                foreach (SecurityEntry entry in securities)
                {
                    if (!symbols.Add(entry.Symbol))
                    {
                        throw new FormatException($"Securities: the symbol '{entry.Symbol}' appears more than once.");
                    }
                }
            }
            else
            {
                foreach (Security security in _portfolio.Securities)
                {
                    symbols.Add(security.Symbol);
                }
            }

            string RequireSymbol(DataGridViewRow row, DataGridViewColumn column)
            {
                string symbol = ReadText(row, column);

                if (!symbols.Contains(symbol))
                {
                    throw new FormatException($"There is no security '{symbol}'. Add it on the Securities tab first.");
                }

                return symbol;
            }

            if (_tradesLoaded)
            {
                trades = ReadRows(tradeDataGridView, "Trades", row => new TradeEntry(
                    RequireSymbol(row, tradeSymbolColumn),
                    ReadDate(row, postedColumn),
                    ReadEnum<TradeType>(row, typeColumn),
                    ReadDecimal(row, costColumn),
                    ReadDecimal(row, quantityColumn),
                    ReadDecimal(row, commissionColumn)));
            }

            if (_pricesLoaded)
            {
                prices = ReadRows(priceDataGridView, "Prices", row =>
                {
                    decimal adjustedClose = ReadDecimal(row, adjustedCloseColumn);

                    return new PriceEntry(
                        RequireSymbol(row, priceSymbolColumn),
                        ReadDate(row, priceTimestampColumn),
                        ReadDecimal(row, closeColumn),
                        adjustedClose == 0 ? null : adjustedClose);
                });
            }

            if (_dividendsLoaded)
            {
                dividends = ReadRows(dividendDataGridView, "Dividends", row => new DividendEntry(
                    RequireSymbol(row, dividendSymbolColumn),
                    ReadDate(row, dividendTimestampColumn),
                    ReadDate(row, dividendPaidColumn),
                    ReadDecimal(row, valueColumn)));
            }
        }
        catch (FormatException ex)
        {
            MessageBox.Show(ex.Message, Resources.ExceptionCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return false;
        }

        if (securities == null && trades == null && prices == null && dividends == null)
        {
            return true;
        }

        try
        {
            Apply(securities, trades, prices, dividends);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, Resources.ExceptionCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return false;
        }

        InitializeDashboard();

        return true;
    }

    private void Apply(
        List<SecurityEntry>? securities,
        List<TradeEntry>? trades,
        List<PriceEntry>? prices,
        List<DividendEntry>? dividends)
    {
        if (trades != null)
        {
            foreach (Trade trade in _portfolio.Trades.ToList())
            {
                _portfolio.RemoveTrade(trade.Id);
            }
        }

        if (securities != null)
        {
            HashSet<Guid> kept = securities
                .Where(x => x.Id != Guid.Empty)
                .Select(x => x.Id)
                .ToHashSet();

            foreach (Security security in _portfolio.Securities.ToList())
            {
                if (kept.Contains(security.Id))
                {
                    continue;
                }

                foreach (Trade trade in _portfolio.Trades.Where(x => x.SecurityId == security.Id).ToList())
                {
                    _portfolio.RemoveTrade(trade.Id);
                }

                _portfolio.RemoveSecurity(security.Id);
            }

            List<SecurityEntry> renamed = securities
                .Where(x => x.Id != Guid.Empty && _portfolio.GetSecurity(x.Id).Symbol != x.Symbol)
                .ToList();

            foreach (SecurityEntry entry in renamed)
            {
                _portfolio.UpdateSecurity(entry.Id, "~" + entry.Id.ToString("N"));
            }

            foreach (SecurityEntry entry in renamed)
            {
                _portfolio.UpdateSecurity(entry.Id, entry.Symbol);
            }

            foreach (SecurityEntry entry in securities)
            {
                if (entry.Id == Guid.Empty)
                {
                    _portfolio.AddSecurity(new Security(entry.Symbol)
                    {
                        Name = entry.Name,
                        Color = entry.Color
                    });
                }
                else
                {
                    Security security = _portfolio.GetSecurity(entry.Id);

                    security.Name = entry.Name;
                    security.Color = entry.Color;
                }
            }
        }

        if (prices != null || dividends != null)
        {
            foreach (Security security in _portfolio.Securities)
            {
                if (prices != null)
                {
                    security.Prices.Clear();
                }

                if (dividends != null)
                {
                    security.Dividends.Clear();
                }
            }
        }

        if (prices != null)
        {
            foreach (PriceEntry entry in prices)
            {
                _portfolio.TryGetSecurity(entry.Symbol, out Security? security);

                security!.Prices.Add(new Price(entry.Timestamp)
                {
                    Close = entry.Close,
                    AdjustedClose = entry.AdjustedClose
                });
            }
        }

        if (dividends != null)
        {
            foreach (DividendEntry entry in dividends)
            {
                _portfolio.TryGetSecurity(entry.Symbol, out Security? security);

                security!.Dividends.Add(new Dividend(entry.Timestamp, entry.Paid)
                {
                    Value = entry.Value
                });
            }
        }

        if (trades != null)
        {
            foreach (TradeEntry entry in trades)
            {
                _portfolio.TryGetSecurity(entry.Symbol, out Security? security);
                _portfolio.AddTrade(new Trade(Guid.Empty, security!.Id, entry.Posted, entry.Type, entry.Quantity)
                {
                    Cost = entry.Cost,
                    Commission = entry.Commission
                });
            }
        }

        if (securities != null)
        {
            foreach (DataGridViewRow row in securityDataGridView.Rows)
            {
                if (!row.IsNewRow && _portfolio.TryGetSecurity(ReadText(row, securitySymbolColumn), out Security? security))
                {
                    row.Tag = security.Id;
                }
            }
        }
    }

    private static List<T> ReadRows<T>(DataGridView grid, string name, Func<DataGridViewRow, T> read)
    {
        List<T> result = new List<T>();

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            try
            {
                result.Add(read(row));
            }
            catch (Exception ex) when (ex is FormatException or OverflowException or InvalidCastException or ArgumentException)
            {
                throw new FormatException($"{name}, row {row.Index + 1}: {ex.Message}");
            }
        }

        return result;
    }

    private static string ReadText(DataGridViewRow row, DataGridViewColumn column)
    {
        return Convert.ToString(row.Cells[column.Index].Value, CultureInfo.CurrentCulture)?.Trim() ?? string.Empty;
    }

    private static decimal ReadDecimal(DataGridViewRow row, DataGridViewColumn column)
    {
        object? value = row.Cells[column.Index].Value;

        if (value == null || value == DBNull.Value)
        {
            return 0;
        }

        if (value is decimal numeric)
        {
            return numeric;
        }

        if (value is string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }

            return decimal.Parse(
                text,
                NumberStyles.Number | NumberStyles.AllowCurrencySymbol,
                CultureInfo.CurrentCulture);
        }

        return Convert.ToDecimal(value, CultureInfo.CurrentCulture);
    }

    private static DateTime ReadDate(DataGridViewRow row, DataGridViewColumn column)
    {
        object? value = row.Cells[column.Index].Value;

        if (value is DateTime date)
        {
            return date;
        }

        if (value is string text && !string.IsNullOrWhiteSpace(text))
        {
            return DateTime.Parse(text, CultureInfo.CurrentCulture);
        }

        throw new FormatException($"'{column.HeaderText}' needs a valid date.");
    }

    private static TEnum ReadEnum<TEnum>(DataGridViewRow row, DataGridViewColumn column) where TEnum : struct, Enum
    {
        object? value = row.Cells[column.Index].Value;

        if (value is TEnum result)
        {
            return result;
        }

        if (value is string text && Enum.TryParse(text, ignoreCase: true, out TEnum parsed))
        {
            return parsed;
        }

        throw new FormatException($"'{column.HeaderText}' needs a value from the list.");
    }

    private static Color ReadColor(DataGridViewRow row, DataGridViewColumn column)
    {
        object? value = row.Cells[column.Index].Value;

        if (value is Color color)
        {
            return color;
        }

        if (value is string text && !string.IsNullOrWhiteSpace(text))
        {
            try
            {
                return ColorTranslator.FromHtml(text.Trim());
            }
            catch (Exception)
            {
                throw new FormatException("Enter a color name or a hex value such as #4A90D9.");
            }
        }

        return Colors.BlueBell;
    }

    private void OnPortfolioNameChanged(object? sender, EventArgs e)
    {
        nameToolStripTextBox.Text = _portfolio.DisplayName;
    }

    private void OnNameToolStripTextBoxTextChanged(object sender, EventArgs e)
    {
        string? name = nameToolStripTextBox.Text;

        if (string.IsNullOrWhiteSpace(nameToolStripTextBox.Text))
        {
            name = null;
        }

        if (_portfolio.Name != name)
        {
            _portfolio.Name = name;
        }
    }

    private async void OnNewToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!CommitChanges() || !await Document.TryCancelAsync())
        {
            return;
        }

        SetValue(new Portfolio());

        Document.Path = null;

        InitializePortfolio();
        InitializeDashboard();
    }

    private async void OnOpenToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!CommitChanges())
        {
            return;
        }

        await Document.OpenAsync();

        InitializePortfolio();
        InitializeDashboard();
    }

    private async void OnImportYahooFinanceTradesToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!CommitChanges())
        {
            return;
        }

        if (!Document.TryGetOpenPath(CsvFilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream input = File.OpenRead(path);

            IReadOnlyCollection<YahooFinanceTrade> trades = await CsvSerializer.DeserializeAsync<YahooFinanceTrade>(input);
            ImportYahooFinanceTradesForm form = new ImportYahooFinanceTradesForm(_portfolio, trades);

            if (form.ShowDialog() == DialogResult.OK)
            {
                InitializePortfolio();
                InitializeDashboard();
            }
        });
    }

    private async void OnImportCharlesSchwabTradesToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!CommitChanges())
        {
            return;
        }

        if (!Document.TryGetOpenPath(CsvFilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream input = File.OpenRead(path);

            IReadOnlyCollection<CharlesSchwabTrade> trades = await CsvSerializer.DeserializeAsync<CharlesSchwabTrade>(input);
            ImportCharlesSchwabTradesForm form = new ImportCharlesSchwabTradesForm(_portfolio, trades);

            if (form.ShowDialog() == DialogResult.OK)
            {
                InitializePortfolio();
                InitializeDashboard();
            }
        });
    }

    private async void OnExportYahooFinanceTradesToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!Document.TryGetSavePath(CsvFilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream output = File.Create(path);

            await CsvSerializer.SerializeAsync(output, _portfolio.Trades.Select(x => new YahooFinanceTrade()
            {
                Commission = (double)x.Commission,
                Cost = (double)x.Cost,
                Posted = x.Posted,
                Quantity = (double)x.Quantity,
                Symbol = _portfolio.GetSecurity(x.SecurityId).Symbol,
                Type = x.Type
            }));
        });
    }

    private async void OnExportFlowsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (!Document.TryGetSavePath(CsvFilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream output = File.Create(path);

            PortfolioPosition? position = _portfolio.GetPosition(DateTime.Today, () => new FifoBasisMethod());

            if (position == null)
            {
                return;   
            }
            
            await CsvSerializer.SerializeAsync(output, position.Components
                .SelectMany(component => component.Flows.Select(flow => new FlowView()
                {
                    Date = flow.Date,
                    Symbol = component.ToString(),
                    Amount = flow.Amount,
                }))
                .OrderBy(x => x.Date)
                .ThenBy(x => x.Symbol));
        });
    }

    private async void OnSaveToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!CommitChanges())
        {
            return;
        }

        await Document.SaveAsync();
    }

    private async void OnSaveAsToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!CommitChanges())
        {
            return;
        }

        await Document.SaveAsAsync();
    }

    public Task<bool> ImportAsync(string path)
    {
        return Program.AbortRetryIgnoreAsync(async () =>
        {
            switch (GetFilterIndex(Path.GetExtension(path)))
            {
                case JsonFilterIndex:
                    await Document.ImportJsonAsync(path);
                    break;

                default:
                    await Document.ImportSqliteAsync(path, s_sqliteSerializer);
                    break;
            }

            Document.RecentPathManager.Add(path);

            Document.Path = path;
        });
    }

    public async Task ExportAsync(string path, Portfolio value)
    {
        if (!CommitChanges())
        {
            return;
        }

        SavingForm form = new SavingForm();
        SavingProgress progress = new SavingProgress(form, _portfolio);

        form.Show();

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            form.Progress = 0;

            string extension = Path.GetExtension(path);

            switch (GetFilterIndex(extension))
            {
                case SqliteFilterIndex:
                    await ExportSqlitePortfolioAsync(path, _portfolio, progress);
                    break;

                case JsonFilterIndex:
                    await ExportJsonPortfolioAsync(path, _portfolio);
                    break;

                default:
                    FormattedStrings.ShowNotSupportedMessage(extension);
                    break;
            }

            Document.RecentPathManager.Add(path);
        });

        form.Close();
    }

    private async Task ExportJsonPortfolioAsync(string path, Portfolio portfolio)
    {
        await using FileStream output = File.Create(path);

        await JsonSerializer.SerializeAsync(output, portfolio, SerializationOptions.Json);

        Document.Path = path;
    }

    private async Task ExportSqlitePortfolioAsync(string path, Portfolio portfolio, IProgress progress)
    {
        await SqlitePortfolioSerializer.SerializeAsync(path, portfolio, progress);

        Document.Path = path;
    }

    private void OnDataGridViewDataError(object sender, DataGridViewDataErrorEventArgs e)
    {
        if (e.Exception != null)
        {
            MessageBox.Show(e.Exception.Message, Resources.ExceptionCaption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        e.ThrowException = false;
    }

    private void SetRefreshButtonsEnabled(bool value)
    {
        refreshPricesToolStripMenuItem.Enabled = value;
        refreshDividendsToolStripMenuItem.Enabled = value;
    }

    private List<string> GetSymbols()
    {
        if (!_securitiesLoaded)
        {
            return _portfolio.Securities.Select(x => x.Symbol).ToList();
        }

        return securityDataGridView.Rows
            .Cast<DataGridViewRow>()
            .Where(x => !x.IsNewRow)
            .Select(x => ReadText(x, securitySymbolColumn))
            .Where(x => x.Length > 0)
            .ToList();
    }

    private static Dictionary<(string, DateTime), DataGridViewRow> IndexRows(
        DataGridView grid,
        DataGridViewColumn symbolColumn,
        DataGridViewColumn dateColumn)
    {
        Dictionary<(string, DateTime), DataGridViewRow> result = new Dictionary<(string, DateTime), DataGridViewRow>();

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (!row.IsNewRow && row.Cells[dateColumn.Index].Value is DateTime date)
            {
                result[(ReadText(row, symbolColumn).ToUpperInvariant(), date.Date)] = row;
            }
        }

        return result;
    }

    private void OnDashboardToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!CommitChanges())
        {
            InitializeDashboard();
        }
    }

    private async void OnPriceRefreshButtonClick(object sender, EventArgs e)
    {
        SetRefreshButtonsEnabled(false);
        LoadPrices();

        List<string> symbols = GetSymbols();
        SavingForm form = new SavingForm()
        {
            MaxProgress = AssumedSize * symbols.Count
        };

        form.Show();

        try
        {
            await Program.AbortRetryIgnoreAsync(async () =>
            {
                form.Progress = 0;

                Dictionary<(string, DateTime), DataGridViewRow> existing = IndexRows(priceDataGridView, priceSymbolColumn, priceTimestampColumn);

                for (int i = 0; i < symbols.Count; i++)
                {
                    string symbol = symbols[i];
                    IReadOnlyList<AlphaVantageAdjustedTimeSeriesResponse> timeSeries = await _client.GetTimeSeriesAsync(
                        Settings.Default.AlphaVantageApiKey,
                        AlphaVantageAdjustedTimeSeries.Monthly,
                        new AlphaVantageTimeSeriesRequest()
                        {
                            OutputSize = AlphaVantageOutputSize.Compact,
                            Symbol = symbol
                        });

                    foreach (AlphaVantageAdjustedTimeSeriesResponse point in timeSeries)
                    {
                        var key = (symbol.ToUpperInvariant(), point.Timestamp.Date);

                        if (existing.TryGetValue(key, out DataGridViewRow? row))
                        {
                            row.Cells[closeColumn.Index].Value = point.Close;
                            row.Cells[adjustedCloseColumn.Index].Value = point.AdjustedClose;
                        }
                        else
                        {
                            int index = priceDataGridView.Rows.Add(symbol, point.Timestamp, point.Close, point.AdjustedClose);

                            existing[key] = priceDataGridView.Rows[index];
                        }
                    }

                    form.Progress += Math.Min(timeSeries.Count, AssumedSize);

                    form.Refresh();
                    priceDataGridView.Refresh();

                    await Task.Yield();

                    if (i < symbols.Count - 1)
                    {
                        await Task.Delay(millisecondsDelay: 1000);
                    }
                }
            });
        }
        finally
        {
            form.Close();
            SetRefreshButtonsEnabled(true);
        }
    }

    private async void OnDividendRefreshButtonClick(object sender, EventArgs e)
    {
        SetRefreshButtonsEnabled(false);

        LoadDividends();

        List<string> symbols = GetSymbols();
        SavingForm form = new SavingForm()
        {
            MaxProgress = AssumedSize * symbols.Count
        };

        form.Show();

        try
        {
            await Program.AbortRetryIgnoreAsync(async () =>
            {
                form.Progress = 0;

                Dictionary<(string, DateTime), DataGridViewRow> existing = IndexRows(dividendDataGridView, dividendSymbolColumn, dividendTimestampColumn);

                for (int i = 0; i < symbols.Count; i++)
                {
                    string symbol = symbols[i];
                    IReadOnlyList<AlphaVantageDividendResponse> series = await _client.GetDividendsAsync(
                        Settings.Default.AlphaVantageApiKey,
                        symbol);

                    foreach (AlphaVantageDividendResponse point in series)
                    {
                        DateTime exDividendDate = point.ExDividendDate.ToDateTime(TimeOnly.MinValue);
                        DateTime paymentDate = (point.PaymentDate ?? point.ExDividendDate).ToDateTime(TimeOnly.MinValue);
                        var key = (symbol.ToUpperInvariant(), exDividendDate.Date);

                        if (existing.TryGetValue(key, out DataGridViewRow? row))
                        {
                            row.Cells[dividendPaidColumn.Index].Value = paymentDate;
                            row.Cells[valueColumn.Index].Value = point.Amount;
                        }
                        else
                        {
                            int index = dividendDataGridView.Rows.Add(symbol, exDividendDate, paymentDate, point.Amount);

                            existing[key] = dividendDataGridView.Rows[index];
                        }
                    }

                    form.Progress += Math.Min(series.Count, AssumedSize);

                    form.Refresh();
                    dividendDataGridView.Refresh();

                    await Task.Yield();

                    if (i < symbols.Count - 1)
                    {
                        await Task.Delay(millisecondsDelay: 1000);
                    }
                }
            });
        }
        finally
        {
            form.Close();
            SetRefreshButtonsEnabled(true);
        }
    }

    private static int GetFilterIndex(string extension)
    {
        switch (extension.ToUpperInvariant())
        {
            case ".SQLITE":
            case ".SQLITE3":
            case ".DB":
            case ".DB3":
            case ".S3DB":
            case ".SL3":
                return SqliteFilterIndex;

            case ".JSON": return JsonFilterIndex;
            case ".CSV": return CsvFilterIndex;
        }

        return 0;
    }
}
