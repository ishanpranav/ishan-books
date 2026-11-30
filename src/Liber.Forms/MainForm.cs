// MainForm.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Liber.AlphaVantage;
using Liber.CompanyWriters;
using Liber.Forms.Accounts;
using Liber.Forms.AccountViews;
using Liber.Forms.Companies;
using Liber.Forms.CompanyWriters;
using Liber.Forms.Documents;
using Liber.Forms.Filters;
using Liber.Forms.Forms;
using Liber.Forms.Help;
using Liber.Forms.Lines;
using Liber.Forms.Properties;
using Liber.Forms.Reports;
using Liber.Forms.Reports.Gdi;
using Liber.Forms.Saving;
using Liber.Forms.Securities;
using Liber.Forms.TaskItems;
using Liber.Forms.Transactions;
using Liber.Forms.Writers;
using Liber.Sqlite;
using Liber.Sqlite.SqliteSerializers;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace Liber.Forms;

internal partial class MainForm : Form, IDocumentEditor<Company>
{
    private const int LiberFilterIndex = 1;
    private const int JsonFilterIndex = 2;
    private const int SqliteFilterIndex = 3;
    private const int CsvFilterIndex = 4;
    private const int XmlFilterIndex = 5;
    private const int IifFilterIndex = 6;
    private const int GnuCashFilterIndex = 7;
    private const int PdfFilterIndex = 8;

    private static readonly SqliteCompanySerializer s_sqliteSerializer = new SqliteCompanySerializer();

    private readonly JsonCompanyWriter _jsonWriter = new JsonCompanyWriter(SerializationOptions.Json);
    private readonly XmlReportWriter _xmlWriter = new XmlReportWriter();

    private ReportEngine _engine;
    private Company _company;
    private DocumentModel<Company> _document;
    private AlphaVantageClient? _client;

    public MainForm()
    {
        InitializeComponent();
        SystemFeatures.Initialize(this);
        SetValue(new Company());

        Text = SystemFeatures.ApplicationName;
        _factory.Parent = this;
        _document = new DocumentModel<Company>(this, nameof(Settings.Default.CompanyRecentPaths), new Dictionary<string, IEnumerable<string>>()
        {
            { Resources.LiberExtension, new string[] { "izbk" } },
            { Resources.JsonExtension, new string[] { "json" } },
            { Resources.SqliteExtension, new string[] { "db", "sqlite", "sqlite3", "db3", "s3db", "sl3" } },
            { Resources.CsvExtension, new string[] { "csv" } },
            { Resources.XmlExtension, new string[] { "xml" } },
            { Resources.IifExtension, new string[] { "iif" } },
            { Resources.GnuCashExtension, new string[] { "gnucash" } },
            { Resources.PdfExtension, new string[] { "pdf" } }
        });
    }

    public MainForm(string path) : this()
    {
        _document.RecentPathManager.Add(path);
    }

    ToolStripMenuItem IDocumentEditor<Company>.RecentPathsToolStripMenuItem
    {
        get
        {
            return recentPathsToolStripMenuItem;
        }
    }

    ToolStripSeparator IDocumentEditor<Company>.RecentPathsToolStripSeparator
    {
        get
        {
            return recentPathsToolStripSeparator;
        }
    }

    Company IDocumentEditor<Company>.Value
    {
        get
        {
            return _company;
        }
    }

    string IDocumentEditor<Company>.DocumentName
    {
        get
        {
            return _company.DisplayName;
        }
    }

    public event EventHandler? Loaded;

    [MemberNotNull(nameof(_engine))]
    [MemberNotNull(nameof(_company))]
    public void SetValue(Company value)
    {
        _engine = new ReportEngine(value);
        value.AccountRemoved += (_, e) => _factory.Kill(e.Id);

        foreach (Form child in MdiChildren)
        {
            child.Close();
        }

        _factory.KillAll();

        _company = value;
    }

    private AlphaVantageClient GetAlphaVantageClient()
    {
        if (_client == null)
        {
            _client = new AlphaVantageClient(Program.HttpClient);
        }

        return _client;
    }

    private async void OnLoad(object sender, EventArgs e)
    {
        aboutToolStripMenuItem.Text = string.Format(aboutToolStripMenuItem.Text ?? "{0}", SystemFeatures.ApplicationName);
        exportCompanyJsonToolStripMenuItem.Tag = new CompanyWriter(JsonFilterIndex, _jsonWriter);
        exportCompanyXmlToolStripMenuItem.Tag = new CompanyWriter(XmlFilterIndex, _xmlWriter);
        exportAccountsToolStripMenuItem.Tag = new CompanyWriter(CsvFilterIndex, new GnuCashAccountWriter());
        exportTransactionsToolStripMenuItem.Tag = new CompanyWriter(CsvFilterIndex, new GnuCashTransactionWriter());
        exportAccountsIifToolStripMenuItem.Tag = new CompanyWriter(IifFilterIndex, new IifAccountWriter());

        InitializeReportEngine();

        if (!_document.RecentPathManager.Empty)
        {
            await ImportAsync(_document.RecentPathManager.Paths.First());

            _factory.RegisterEmbedded(Guid.NewGuid(), new ReportsForm(_engine, ReportsFormStyle.None));
        }

        Loaded?.Invoke(sender: this, EventArgs.Empty);
    }

    private void InitializeReportEngine()
    {
        if (_engine.Prototypes.Count == 0)
        {
            reportsToolStripMenuItem1.Visible = false;
        }

        Dictionary<string, ToolStripMenuItem> groups = new Dictionary<string, ToolStripMenuItem>();
        Dictionary<(int SortOrder, string Key), List<string>> pending = new Dictionary<(int, string), List<string>>();

        foreach (KeyValuePair<string, IReportView> view in _engine.Prototypes
            .OrderBy(x => x.Value.SortOrder)
            .ThenBy(x => x.Value.GenericTitle))
        {
            string genericTitle = view.Value.GenericTitle;
            string baseTitle;
            int open = genericTitle.IndexOf('(');
            int close = genericTitle.LastIndexOf(')');

            if (open >= 0 && close > open)
            {
                baseTitle = genericTitle.Substring(0, open).TrimEnd();
            }
            else
            {
                baseTitle = genericTitle;
            }

            int type = view.Value.SortOrder;

            if (!pending.TryGetValue((type, baseTitle), out List<string>? items))
            {
                items = new List<string>();
                pending[(type, baseTitle)] = items;
            }

            items.Add(view.Key);
        }

        List<IGrouping<int, KeyValuePair<(int, string), List<string>>>> typeGroups = pending
            .GroupBy(x => x.Key.SortOrder)
            .OrderBy(x => x.Key)
            .ToList();

        for (int i = 0; i < typeGroups.Count; i++)
        {
            ToolStripMenuItem grandparent = i == 1
                ? reportsToolStripMenuItem1
                : otherReportsToolStripMenuItem;

            int j = 0;

            foreach (KeyValuePair<(int, string Key), List<string>> group in typeGroups[i])
            {
                if (group.Value.Count == 1)
                {
                    string name = group.Value[0];
                    IReportView prototype = _engine.Prototypes[name];
                    ToolStripMenuItem item = new ToolStripMenuItem(prototype.GenericTitle)
                    {
                        Tag = name,
                        Image = ReportImageListManager.ImageList.Images[ReportImageListManager.GetImageIndex(prototype)]
                    };

                    item.Click += OnReportToolStripMenuItemClick;

                    grandparent.DropDownItems.Insert(j, item);

                    j++;

                    continue;
                }

                ToolStripMenuItem parent = new ToolStripMenuItem(group.Key.Key);

                grandparent.DropDownItems.Insert(j, parent);

                j++;

                foreach (string name in group.Value.OrderBy(x => _engine.Prototypes[x].GenericTitle))
                {
                    IReportView prototype = _engine.Prototypes[name];
                    ToolStripMenuItem child = new ToolStripMenuItem(prototype.Properties.Title)
                    {
                        Tag = name,
                        Image = ReportImageListManager.ImageList.Images[ReportImageListManager.GetImageIndex(prototype)]
                    };

                    child.Click += OnReportToolStripMenuItemClick;
                    parent.DropDownItems.Add(child);
                }
            }

            if (i == 1)
            {
                grandparent.DropDownItems.Insert(j, new ToolStripSeparator());

                j++;
            }
        }
    }

    private void OnReportToolStripMenuItemClick(object? sender, EventArgs e)
    {
        string name = ((ToolStripMenuItem)sender!).Tag!.ToString()!;
        Guid key = Guid.NewGuid();
        IReportView view = _engine.Prototypes[name].Clone();

        ReportsForm form = new ReportsForm(_engine, ReportsFormStyle.Extended)
        {
            Text = view.GenericTitle
        };

        form.Load += (sender, e) =>
        {
            form.InitializeReport(view);
        };

        _factory.Kill(key);
        _factory.Register(key, form);
    }

    private void OnNewBinderToolStripMenuItemClick(object sender, EventArgs e)
    {
        BinderForm form = new BinderForm(_engine, Array.Empty<IReportView>());

        _factory.Register(Guid.NewGuid(), form);
    }

    private async void OnNewCompanyToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (await _document.TryCancelAsync())
        {
            return;
        }

        using NewCompanyForm form = new NewCompanyForm();

        if (form.ShowDialog() == DialogResult.OK)
        {
            SetValue(form.Company);

            _document.Path = null;
        }
    }

    private void OnNewPortfolioToolStripMenuItemClick(object sender, EventArgs e)
    {
        PortfolioForm form = new PortfolioForm(new Portfolio(), GetAlphaVantageClient());

        _factory.Register(Guid.NewGuid(), form);
    }

    private async void OnOpenCompanyToolStripMenuItemClick(object sender, EventArgs e)
    {
        await _document.OpenAsync();
    }

    private async void OnOpenPortfolioToolStripMenuItemClick(object sender, EventArgs e)
    {
        PortfolioForm form = new PortfolioForm(new Portfolio(), GetAlphaVantageClient());

        if (await form.Document.OpenAsync(force: true))
        {
            _factory.Register(Guid.NewGuid(), form);
        }
        else
        {
            form.Close();
        }
    }

    private async void OnOpenBinderToolStripMenuItemClick(object sender, EventArgs e)
    {
        BinderForm form = new BinderForm(_engine, Array.Empty<IReportView>());

        if (await form.Document.OpenAsync(force: true))
        {
            _factory.Register(Guid.NewGuid(), form);
        }
        else
        {
            form.Close();
        }
    }

    private async Task ImportGnuCashSqliteCompanyAsync(string path)
    {
        ImportRule[]? rules = JsonSerializer.Deserialize<ImportRule[]>(Settings.Default.ImportRules, SerializationOptions.Json);

        SetValue(await GnuCashSqliteReader.DeserializeAsync(path, rules ?? Enumerable.Empty<ImportRule>()));
    }

    public Task<bool> ImportAsync(string path)
    {
        return Program.AbortRetryIgnoreAsync(async () =>
        {
            bool canSave = true;

            switch (GetFilterIndex(Path.GetExtension(path)))
            {
                case JsonFilterIndex:
                    await _document.ImportJsonAsync(path);
                    break;

                case GnuCashFilterIndex:
                    await ImportGnuCashSqliteCompanyAsync(path);

                    canSave = false;
                    break;

                default:
                    await _document.ImportSqliteAsync(path, s_sqliteSerializer);
                    break;
            }

            _document.RecentPathManager.Add(path);

            _document.Path = canSave ? path : null;
        });
    }

    private async void OnSaveAsToolStripMenuItemClick(object sender, EventArgs e)
    {
        await _document.SaveAsAsync();
    }

    private async Task ExportCompanyAsync(string path, Company company, ICompanyWriter writer)
    {
        await using FileStream output = File.Create(path);

        await writer.WriteAsync(output, company);

        _document.Path = path;
    }

    private async Task ExportSqliteCompanyAsync(string path, Company company, IProgress progress)
    {
        await SqliteCompanySerializer.SerializeAsync(path, company, progress);

        _document.Path = path;
    }

    public async Task ExportAsync(string path, Company company)
    {
        SavingForm form = new SavingForm();
        SavingProgress progress = new SavingProgress(form, company);

        form.Show();

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            form.Progress = 0;

            string extension = Path.GetExtension(path);

            switch (GetFilterIndex(extension))
            {
                case SqliteFilterIndex:
                case LiberFilterIndex:
                    await ExportSqliteCompanyAsync(path, company, progress);
                    break;

                case JsonFilterIndex:
                    await ExportCompanyAsync(path, company, _jsonWriter);
                    break;

                case XmlFilterIndex:
                    await ExportCompanyAsync(path, company, _xmlWriter);
                    break;

                default:
                    FormattedStrings.ShowNotSupportedMessage(extension);
                    break;
            }

            _document.RecentPathManager.Add(path);
        });

        form.Close();
    }

    private async void OnSaveToolStripMenuItemClick(object sender, EventArgs e)
    {
        await _document.SaveAsync();
    }

    private void OnEditToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new EditCompanyForm(_company));
    }

    private void OnAccountsToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new AccountsForm(_company, _factory, _engine));
    }

    private void OnNewAccountToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new NewAccountForm(_company));
    }

    private void OnFindToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.Register(Guid.NewGuid(), new FindForm(_company, _factory));
    }

    private void OnReconcileAccountToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (_company.Accounts.Count > 0)
        {
            AccountHelpers.BeginReconcile(
                _company,
                _factory,
                _company.Accounts.MaxBy(x => x.Reconciled)!.Id);
        }
    }

    private void OnUnreconcileToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (_company.Accounts.Count < 1)
        {
            return;
        }

        Account? account = _company.Accounts.MaxBy(x => x.Reconciled);

        if (account == null || account.Reconciled == null)
        {
            FormattedStrings.ShowUnreconcileMessage();

            return;
        }

        if (FormattedStrings.ShowUnreconcileMessage(account) == DialogResult.OK)
        {
            _company.Unreconcile(account);
        }
    }

    private void OnRemoveAccountToolStripMenuItemClick(object sender, EventArgs e)
    {
        using AccountDialog form = new AccountDialog(new EditableAccountView(_company), validator: null);

        if (form.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        if (!_company.RemoveAccount(form.Value.Id))
        {
            FormattedStrings.ShowDeleteAccountMessage();
        }
    }

    private void OnCultureToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new CultureForm());
    }

    private void OnImportSettingsToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new ImportRulesForm());
    }

    private async void OnCombinePdfDocumentsToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!_document.TryGetOpenPaths(PdfFilterIndex, out string[]? inputPaths) ||
            !_document.TryGetSavePath(PdfFilterIndex, out string? outputPath))
        {
            return;
        }

        SavingForm form = new SavingForm();

        form.Show();

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            form.Progress = 0;
            form.MaxProgress = 0;

            using PdfDocument document = new PdfDocument();

            PdfOutlineCollection outline = document.Outlines;
            int i = 0;

            foreach (string inputPath in inputPaths)
            {
                using PdfDocument inputPdfDocument = PdfReader.Open(inputPath, PdfDocumentOpenMode.Import);

                form.MaxProgress += inputPdfDocument.PageCount;
                document.Version = Math.Max(document.Version, inputPdfDocument.Version);

                int j = i;

                foreach (PdfPage page in inputPdfDocument.Pages)
                {
                    document.AddPage(page);

                    i++;
                    form.Progress++;
                }

                string chapterTitle = Path.GetFileNameWithoutExtension(inputPath);
                const string delimiter = " - ";
                int index = chapterTitle.IndexOf(delimiter);

                if (index >= 0)
                {
                    chapterTitle = chapterTitle.Substring(index + delimiter.Length);
                }

                outline.Add(chapterTitle, document.Pages[j], opened: true);
            }

            document.Save(outputPath);
            Process.Start(new ProcessStartInfo()
            {
                FileName = outputPath,
                UseShellExecute = true
            });
        });

        form.Close();
    }

    private async void OnImportAccountsToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!_document.TryGetOpenPath(CsvFilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream input = File.OpenRead(path);

            IReadOnlyCollection<GnuCashAccount> accounts = await CsvSerializer.DeserializeAsync<GnuCashAccount>(input);

            _factory.Register(Guid.NewGuid(), new ImportAccountsForm(_company, _factory, _engine, accounts, _document.RecentPathManager));
        });
    }

    private async void OnImportTransactionsToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!_document.TryGetOpenPath(CsvFilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream input = File.OpenRead(path);

            IReadOnlyCollection<GnuCashLine> lines = await CsvSerializer.DeserializeAsync<GnuCashLine>(input);

            _factory.Register(Guid.NewGuid(), new ImportTransactionsForm(_company, lines));
        });
    }

    private async void OnImportYahooFinanceTradesToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!_document.TryGetOpenPath(CsvFilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream input = File.OpenRead(path);

            IReadOnlyCollection<YahooFinanceTrade> trades = await CsvSerializer.DeserializeAsync<YahooFinanceTrade>(input);
            Portfolio portfolio = new Portfolio();
            ImportYahooFinanceTradesForm importForm = new ImportYahooFinanceTradesForm(portfolio, trades);

            if (importForm.ShowDialog() == DialogResult.OK)
            {
                PortfolioForm form = new PortfolioForm(portfolio, GetAlphaVantageClient());

                _factory.Register(Guid.NewGuid(), form);
            }
        });
    }

    private async void OnImportCharlesSchwabTradesToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!_document.TryGetOpenPath(CsvFilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream input = File.OpenRead(path);

            IReadOnlyCollection<CharlesSchwabTrade> trades = await CsvSerializer.DeserializeAsync<CharlesSchwabTrade>(input);
            Portfolio portfolio = new Portfolio();
            ImportCharlesSchwabTradesForm importForm = new ImportCharlesSchwabTradesForm(portfolio, trades);

            if (importForm.ShowDialog() == DialogResult.OK)
            {
                PortfolioForm form = new PortfolioForm(portfolio, GetAlphaVantageClient());

                _factory.Register(Guid.NewGuid(), form);
            }
        });
    }

    private async void OnExportToolStripMenuItemClick(object sender, EventArgs e)
    {
        CompanyWriter writer = (CompanyWriter)((ToolStripMenuItem)sender).Tag!;

        if (!_document.TryGetSavePath(writer.FilterIndex, out string? path))
        {
            return;
        }

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            await using FileStream output = File.Create(path);

            await writer.Value.WriteAsync(output, _company);
        });
    }

    private void OnCheckToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!_engine.Find(ReportEngine.CheckReport, out IReportView? view, out GdiCheckReport? report))
        {
            return;
        }

        using CheckDialog checkForm = new CheckDialog(new CheckView(_company));

        if (checkForm.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        report.Check = checkForm.Value;

        Guid key = Guid.NewGuid();
        ReportsForm form = new ReportsForm(_engine, ReportsFormStyle.Extended)
        {
            Text = checkToolStripMenuItem.Text
        };

        form.Load += (sender, e) => form.InitializeReport(view);

        _factory.Kill(key);
        _factory.Register(key, form);
    }

    private void OnReportsToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.Register(Guid.NewGuid(), new ReportsForm(_engine, ReportsFormStyle.Extended));
    }

    private void OnTransactionToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new TransactionForm(_company));
    }

    private void OnTaskItemsToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new TaskItemsForm(_company, _factory));
    }

    private void OnAccountTransactionsToolStripMenuItemClick(object sender, EventArgs e)
    {
        using AccountDialog accountDialog = new AccountDialog(new EditableAccountView(_company), x => !x.ReadOnly);

        if (accountDialog.ShowDialog() != DialogResult.OK || accountDialog.Value.Value == null)
        {
            return;
        }

        AccountHelpers.BeginTransactions(_company, _factory, accountDialog.Value.Value);
    }

    private void OnCloseAllToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _factory.KillAll();
    }

    private void OnFormsToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new FormsForm(_factory));
    }

    private async void OnAnonymizeToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (!_document.TryGetSavePath(LiberFilterIndex, out string? path))
        {
            return;
        }

        Company clone = _company.Clone();
        Anonymizer anonymizer = new Anonymizer(clone);

        anonymizer.Anonymize();

        await ExportAsync(path, clone);
    }

    private void OnAlphaVantageToolStripMenuItemClick(object sender, EventArgs e)
    {
        AlphaVantageClient client = GetAlphaVantageClient();

        _factory.AutoRegister(() => new AlphaVantageForm(client));
    }

    private void OnFactoryInvalidated(object sender, EventArgs e)
    {
        formsToolStripSeparator.Visible = false;
        formsToolStripMenuItem1.Visible = false;

        formsToolStripMenuItem1.DropDownItems.Clear();

        int i = 1;

        foreach (KeyValuePair<Guid, Form> entry in _factory.Forms)
        {
            if (entry.Value == _factory.Embedded)
            {
                continue;
            }

            ToolStripItem item = recentPathsToolStripMenuItem.DropDownItems.Add($"{i} - {entry.Value.Text}");

            item.Click += async (_, _) =>
            {
                _factory.TryActivate(entry.Key);
            };
            entry.Value.TextChanged += async (_, _) =>
            {
                item.Text = $"{i} - {entry.Value.Text}";
            };

            formsToolStripMenuItem1.DropDownItems.Add(item);

            i++;
        }

        if (formsToolStripMenuItem1.DropDownItems.Count > 0)
        {
            formsToolStripSeparator.Visible = true;
            formsToolStripMenuItem1.Visible = true;
        }
    }

    private void OnContentsToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new UriForm(FormattedStrings.AboutUri));
    }

    private void OnIndexToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new UriForm(FormattedStrings.AboutUri));
    }

    private void OnSearchToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new UriForm(FormattedStrings.AboutUri));
    }

    private void OnAboutToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new AboutBox(_factory));
    }

    private void OnSplashScreenToolStripMenuItemClick(object sender, EventArgs e)
    {
        _factory.AutoRegister(() => new SplashScreen());
    }

    private void OnExitToolStripMenuItemClick(object sender, EventArgs e)
    {
        Close();
    }

    private static int GetFilterIndex(string extension)
    {
        switch (extension.ToUpperInvariant())
        {
            case ".IZBK": return LiberFilterIndex;

            case ".SQLITE":
            case ".SQLITE3":
            case ".DB":
            case ".DB3":
            case ".S3DB":
            case ".SL3":
                return SqliteFilterIndex;

            case ".JSON": return JsonFilterIndex;
            case ".XML": return XmlFilterIndex;
            case ".GNUCASH": return GnuCashFilterIndex;
            case ".CSV": return CsvFilterIndex;
            case ".IIF": return IifFilterIndex;
        }

        return 0;
    }
}
