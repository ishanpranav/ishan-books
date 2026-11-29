// PortfolioForm.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Liber.AlphaVantage;
using Liber.AlphaVantage.AlphaVantageResponses;
using Liber.Forms.Document;
using Liber.Forms.Properties;
using Liber.Forms.Saving;
using Liber.Sqlite;
using Liber.Sqlite.SqliteSerializers;

namespace Liber.Forms.Securities;

internal partial class PortfolioForm : Form, IDocumentEditor<Portfolio>
{
    private const int SqliteFilterIndex = 1;
    private const int JsonFilterIndex = 2;
    private const int CsvFilterIndex = 3;
    private const int AssumedSize = 100;

    private static readonly SqlitePortfolioSerializer s_sqliteSerializer = new SqlitePortfolioSerializer();

    private readonly AlphaVantageClient _client;

    private Portfolio _portfolio;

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
        costColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        quantityColumn.DefaultCellStyle.Format = "0.0000";
        commissionColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        closeColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        adjustedCloseColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        valueColumn.DefaultCellStyle.Format = DecimalExtensions.Format;
        _portfolio = value;
        _client = client;
        Document = new DocumentModel<Portfolio>(this, nameof(Settings.Default.PortfolioRecentPaths), new Dictionary<string, IEnumerable<string>>()
        {
            { Resources.JsonExtension, new string[] { "json" } },
            { Resources.SqliteExtension, new string[] { "db", "sqlite", "sqlite3", "db3", "s3db", "sl3" } },
            { Resources.CsvExtension, new string[] { "csv" } }
        });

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

    public void SetValue(Portfolio value)
    {
        if (_portfolio != null)
        {
            _portfolio.NameChanged -= OnPortfolioNameChanged;
        }

        _portfolio = value;
        nameToolStripTextBox.Text = _portfolio.DisplayName;
        _portfolio.NameChanged += OnPortfolioNameChanged;
    }

    private void OnLoad(object sender, EventArgs e)
    {
        foreach (Security security in _portfolio.Securities)
        {
            securityDataGridView.Rows.Add(
                security.Symbol,
                security.Name ?? string.Empty,
                security.Color);

            foreach (Trade trade in security.Trades)
            {
                tradeDataGridView.Rows.Add(
                    security.Symbol,
                    trade.Posted,
                    trade.Type,
                    trade.Cost,
                    trade.Quantity,
                    trade.Commission);
            }

            foreach (Price price in security.Prices)
            {
                priceDataGridView.Rows.Add(
                    security.Symbol,
                    price.Timestamp, price.Close, price.AdjustedClose ?? 0);
            }

            foreach (Dividend dividend in security.Dividends)
            {
                dividendDataGridView.Rows.Add(
                    security.Symbol,
                    dividend.Timestamp, dividend.Paid, dividend.Value);
            }
        }

        securityDataGridView.AutoResizeColumns();
        tradeDataGridView.AutoResizeColumns();
        priceDataGridView.AutoResizeColumns();
        dividendDataGridView.AutoResizeColumns();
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
        if (!await Document.TryCancelAsync())
        {
            return;
        }

        SetValue(new Portfolio());

        Document.Path = null;
    }

    private async void OnOpenToolStripMenuItemClick(object sender, EventArgs e)
    {
        await Document.OpenAsync();
    }

    private async void OnSaveToolStripMenuItemClick(object sender, EventArgs e)
    {
        await Document.SaveAsync();
    }

    private async void OnSaveAsToolStripMenuItemClick(object sender, EventArgs e)
    {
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
    }

    private void CommitChanges()
    {
        //StringComparer stringComparer = StringComparer.InvariantCultureIgnoreCase;

        //foreach (DataGridViewRow row in securityDataGridView.Rows)
        //{
        //    if (row.IsNewRow)
        //    {
        //        continue;
        //    }

        //    string symbol = (string)row.Cells[securitySymbolColumn.Index].Value!;

        //    if (!trades.TryGetValue(symbol, out List<Trade>? securityTrades))
        //    {
        //        securityTrades = new List<Trade>();
        //    }

        //    _portfolio.AddSecurity(new Security(Guid.Empty, symbol, securityTrades, securityPrices, securityDividends)
        //    {
        //        Name = (string)row.Cells[nameColumn.Index].Value!,
        //        Color = (Color)row.Cells[colorColumn.Index].Value!
        //    });
        //}

        //foreach (DataGridViewRow row in tradeDataGridView.Rows)
        //{
        //    if (row.IsNewRow)
        //    {
        //        continue;
        //    }

        //    string symbol = (string)row.Cells[tradeSymbolColumn.Index].Value!;

        //    if (!_portfolio.TryGetSecurity(symbol, out Security? security))
        //    {

        //        if (!prices.TryGetValue(symbol, out List<Price>? securityPrices))
        //        {
        //            securityPrices = new List<Price>();
        //        }

        //        if (!dividends.TryGetValue(symbol, out List<Dividend>? securityDividends))
        //        {
        //            securityDividends = new List<Dividend>();
        //        }
        //        security = new Security(Guid.Empty, symbol, )
        //        {

        //        };

        //        _portfolio.AddSecurity();
        //    }

        //    values.Add(new Trade(
        //        (DateTime)row.Cells[postedColumn.Index].Value!,
        //        security.Id,
        //        (TradeType)row.Cells[typeColumn.Index].Value!,
        //        (decimal)row.Cells[quantityColumn.Index].Value!)
        //    {
        //        Cost = (decimal)row.Cells[costColumn.Index].Value!,
        //        Commission = (decimal)row.Cells[commissionColumn.Index].Value!
        //    });
        //}

        //Dictionary<string, List<Price>> prices = new Dictionary<string, List<Price>>(stringComparer);

        //foreach (DataGridViewRow row in priceDataGridView.Rows)
        //{
        //    if (row.IsNewRow)
        //    {
        //        continue;
        //    }

        //    string symbol = (string)row.Cells[priceSymbolColumn.Index].Value!;

        //    if (!prices.TryGetValue(symbol, out List<Price>? values))
        //    {
        //        values = new List<Price>();
        //        prices[symbol] = values;
        //    }

        //    values.Add(new Price((DateTime)row.Cells[priceTimestampColumn.Index].Value!)
        //    {
        //        Close = (decimal)row.Cells[closeColumn.Index].Value!,
        //        AdjustedClose = (decimal)row.Cells[adjustedCloseColumn.Index].Value!
        //    });
        //}

        //Dictionary<string, List<Dividend>> dividends = new Dictionary<string, List<Dividend>>(stringComparer);

        //foreach (DataGridViewRow row in dividendDataGridView.Rows)
        //{
        //    if (row.IsNewRow)
        //    {
        //        continue;
        //    }

        //    string symbol = (string)row.Cells[dividendSymbolColumn.Index].Value!;

        //    if (!dividends.TryGetValue(symbol, out List<Dividend>? values))
        //    {
        //        values = new List<Dividend>();
        //        dividends[symbol] = values;
        //    }

        //    values.Add(new Dividend(
        //        (DateTime)row.Cells[dividendTimestampColumn.Index].Value!,
        //        (DateTime)row.Cells[dividendPaidColumn.Index].Value!)
        //    {
        //        Value = (decimal)row.Cells[valueColumn.Index].Value!
        //    });
        //}
    }

    private void SetRefreshButtonsEnabled(bool value)
    {
        refreshPricesToolStripMenuItem.Enabled = value;
        refreshDividendsToolStripMenuItem.Enabled = value;
    }

    private async void OnPriceRefreshButtonClick(object sender, EventArgs e)
    {
        SetRefreshButtonsEnabled(false);

        SavingForm form = new SavingForm()
        {
            MaxProgress = AssumedSize * securityDataGridView.Rows.Count
        };

        form.Show();

        try
        {
            await Program.AbortRetryIgnoreAsync(async () =>
            {
                form.Progress = 0;

                for (int i = 0; i < securityDataGridView.Rows.Count; i++)
                {
                    if (securityDataGridView.Rows[i].IsNewRow)
                    {
                        continue;
                    }

                    string symbol = (string)securityDataGridView[securitySymbolColumn.Index, i].Value!;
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
                        priceDataGridView.Rows.Add(
                            symbol,
                            point.Timestamp, point.Close, point.AdjustedClose);
                    }

                    form.Progress += Math.Min(timeSeries.Count, AssumedSize);

                    form.Refresh();
                    priceDataGridView.Refresh();

                    await Task.Yield();

                    if (i < securityDataGridView.Rows.Count - 1)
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

        SavingForm form = new SavingForm()
        {
            MaxProgress = AssumedSize * securityDataGridView.Rows.Count
        };

        form.Show();

        try
        {
            await Program.AbortRetryIgnoreAsync(async () =>
            {
                form.Progress = 0;

                for (int i = 0; i < securityDataGridView.Rows.Count; i++)
                {
                    if (securityDataGridView.Rows[i].IsNewRow)
                    {
                        continue;
                    }

                    string symbol = (string)securityDataGridView[securitySymbolColumn.Index, i].Value!;
                    IReadOnlyList<AlphaVantageDividendResponse> series = await _client.GetDividendsAsync(
                        Settings.Default.AlphaVantageApiKey,
                        symbol);

                    foreach (AlphaVantageDividendResponse point in series)
                    {
                        DateOnly exDividendDate = point.ExDividendDate;
                        DateOnly paymentDate = point.PaymentDate ?? point.ExDividendDate;

                        dividendDataGridView.Rows.Add(
                            symbol,
                            new DateTime(exDividendDate.Year, exDividendDate.Month, exDividendDate.Day),
                            new DateTime(paymentDate.Year, paymentDate.Month, paymentDate.Day),
                            point.Amount);
                    }

                    form.Progress += Math.Min(series.Count, AssumedSize);

                    form.Refresh();
                    priceDataGridView.Refresh();

                    await Task.Yield();

                    if (i < securityDataGridView.Rows.Count - 1)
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
