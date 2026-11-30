// BinderForm.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Liber.Forms.Accounts;
using Liber.Forms.Documents;
using Liber.Forms.Properties;
using Liber.Forms.Saving;

namespace Liber.Forms.Reports;

internal partial class BinderForm : Form, IDocumentEditor<IEnumerable<IReport>>
{
    private const int JsonFilterIndex = 1;
    private const int PdfFilterIndex = 2;

    private readonly ReportEngine _engine;
    private readonly ReportWebView _webView = new ReportWebView();

    public BinderForm(ReportEngine engine, IEnumerable<IReportView> views)
    {
        InitializeComponent();
        SystemFeatures.Initialize(this);
        Design.ApplyStyles(_contextMenu);
        Design.ApplyStyles(_customReportContextMenu);
        _listView.Initialize(engine);
        _customReportListView.Initialize(engine, views);

        _engine = engine;
        Document = new DocumentModel<IEnumerable<IReport>>(this, nameof(Settings.Default.BinderRecentPaths), new Dictionary<string, IEnumerable<string>>()
        {
            { Resources.JsonExtension, new string[] { "json" } },
            { Resources.PdfExtension, new string[] { "pdf" } }
        });
    }

    public DocumentModel<IEnumerable<IReport>> Document { get; }

    public IEnumerable<IReportView> Views
    {
        get
        {
            foreach (ListViewItem item in _customReportListView.Items)
            {
                yield return (IReportView)item.Tag!;
            }
        }
    }

    public IEnumerable<IReport> Value
    {
        get
        {
            return Views.Select(x => x.Properties);
        }
    }

    ToolStripMenuItem IDocumentEditor<IEnumerable<IReport>>.RecentPathsToolStripMenuItem
    {
        get
        {
            return recentPathsToolStripMenuItem;
        }
    }

    ToolStripSeparator IDocumentEditor<IEnumerable<IReport>>.RecentPathsToolStripSeparator
    {
        get
        {
            return recentPathsToolStripSeparator;
        }
    }

    string IDocumentEditor<IEnumerable<IReport>>.DocumentName
    {
        get
        {
            return string.Empty;
        }
    }

    public void SetValue(IEnumerable<IReport> value)
    {
        _customReportListView.BeginUpdate();
        _customReportListView.Items.Clear();

        try
        {
            foreach (IReport report in value)
            {
                _customReportListView.InsertReport(
                    _customReportListView.Items.Count,
                    _engine,
                    Guid.NewGuid().ToString(),
                    report.CreateView(_engine.Company));
            }

            _customReportListView.AutoResizeColumns();
        }
        finally
        {
            _customReportListView.EndUpdate();
        }
    }

    private async void OnLoad(object sender, EventArgs e)
    {
        await _webView.InitializeWebViewAsync();

        if (_customReportListView.Items.Count == 0 && !Document.RecentPathManager.Empty)
        {
            await ImportAsync(Document.RecentPathManager.Paths.First());
        }
    }

    public Task<bool> ImportAsync(string path)
    {
        return Program.AbortRetryIgnoreAsync(async () =>
        {
            await Document.ImportJsonAsync(path);

            Document.Path = path;

            Document.RecentPathManager.Add(path);
        });
    }

    private void OnAddToolStripMenuItemClick(object sender, EventArgs e)
    {
        foreach (ListViewItem selectedItem in _listView.SelectedItems)
        {
            IReportView view = ((IReportView)selectedItem.Tag!).Clone();

            _customReportListView.InsertReport(
                _customReportListView.Items.Count,
                _engine,
                Guid.NewGuid().ToString(),
                view);
            _customReportListView.AutoResizeColumns();
        }
    }

    private void OnEditToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (_customReportListView.SelectedItems.Count != 1)
        {
            return;
        }

        IReportView view = (IReportView)_customReportListView.SelectedItems[0].Tag!;
        ReportsForm form = new ReportsForm(_engine, ReportsFormStyle.ConfigurationOnly)
        {
            WindowState = FormWindowState.Normal
        };

        if (view.Properties is IntervalView report)
        {
            report.Accounts = new AccountsView(_engine.Company);
        }

        form.InitializeReport(view);
        form.ShowDialog();

        _customReportListView.SelectedItems[0].Text = view.Properties.Title;
    }

    private void OnRenameToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (_customReportListView.SelectedItems.Count == 1)
        {
            _customReportListView.SelectedItems[0].BeginEdit();
        }
    }

    private void OnDuplicateToolStripMenuItemClick(object sender, EventArgs e)
    {
        foreach (ListViewItem item in _customReportListView.SelectedItems)
        {
            IReportView view = ((IReportView)item.Tag!).Clone();

            _customReportListView.InsertReport(
                item.Index + 1,
                _engine,
                Guid.NewGuid().ToString(),
                view);
        }
    }

    private void OnRemoveToolStripMenuItemClick(object sender, EventArgs e)
    {
        foreach (ListViewItem item in _customReportListView.SelectedItems)
        {
            item.Remove();
        }
    }

    private void OnMoveUpToolStripMenuItemClick(object sender, EventArgs e)
    {
        ListViewItem[] selectedItems = new ListViewItem[_customReportListView.SelectedItems.Count];

        _customReportListView.SelectedItems.CopyTo(selectedItems, index: 0);
        Array.Sort(selectedItems, (left, right) => left.Index - right.Index);

        foreach (ListViewItem item in selectedItems)
        {
            int index = item.Index;

            if (index == 0)
            {
                continue;
            }

            _customReportListView.Items.RemoveAt(index);
            _customReportListView.Items.Insert(index - 1, item);
        }
    }

    private void OnMoveDownButtonClick(object sender, EventArgs e)
    {
        ListViewItem[] selectedItems = new ListViewItem[_customReportListView.SelectedItems.Count];

        _customReportListView.SelectedItems.CopyTo(selectedItems, index: 0);
        Array.Sort(selectedItems, (left, right) => right.Index - left.Index);

        int lastIndex = _customReportListView.Items.Count - 1;

        foreach (ListViewItem item in selectedItems)
        {
            int index = item.Index;

            if (index == lastIndex)
            {
                continue;
            }

            _customReportListView.Items.RemoveAt(index);
            _customReportListView.Items.Insert(index + 1, item);
        }
    }

    private void OnSelectAllToolStripMenuItemClick(object sender, EventArgs e)
    {
        _listView.SelectAll();
    }

    private void OnCustomReportSelectAllToolStripMenuItemClick(object sender, EventArgs e)
    {
        _customReportListView.SelectAll();
    }

    private void OnCustomReportListViewAfterLabelEdit(object sender, LabelEditEventArgs e)
    {
        if (e.Label != null)
        {
            IReportView view = (IReportView)_customReportListView.Items[e.Item].Tag!;

            view.Properties.Title = e.Label;
        }
    }

    private async void OnNewToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (await Document.TryCancelAsync())
        {
            return;
        }

        _customReportListView.Items.Clear();

        Document.Path = null;
    }

    public async Task ExportAsync(string path, IEnumerable<IReport> reports)
    {
        SavingForm form = new SavingForm();

        form.Show();

        await Program.AbortRetryIgnoreAsync(async () =>
        {
            form.Progress = 0;

            string extension = Path.GetExtension(path);

            switch (GetFilterIndex(extension))
            {
                case JsonFilterIndex:
                    {
                        await using FileStream output = File.Create(path);

                        await JsonSerializer.SerializeAsync(output, reports, SerializationOptions.Json);

                        Document.Path = path;
                    }
                    break;

                case PdfFilterIndex:
                    {
                        Print(path);
                    }
                    break;

                default:
                    FormattedStrings.ShowNotSupportedMessage(extension);
                    break;
            }

            Document.RecentPathManager.Add(path);
        });

        form.Close();
    }

    private async void OnOpenToolStripMenuItemClick(object sender, EventArgs e)
    {
        await Document.OpenAsync();
    }

    private async void OnSaveAsToolStripMenuItemClick(object sender, EventArgs e)
    {
        await Document.SaveAsAsync();
    }

    private async void OnSaveToolStripMenuItemClick(object sender, EventArgs e)
    {
        await Document.SaveAsync();
    }

    private void OnPrintToolStripMenuItemClick(object sender, EventArgs e)
    {
        if (Document.TryGetSavePath(PdfFilterIndex, out string? path))
        {
            Print(path);
        }
    }

    private void Print(string path)
    {
        Queue<IReportView> queue = new Queue<IReportView>(Views);
        SavingForm savingForm = new SavingForm()
        {
            MaxProgress = queue.Count
        };

        savingForm.Show();

        _webView.PrintQueue(path, queue, () =>
        {
            savingForm.Progress++;
        }, () =>
        {
            savingForm.Close();
            Process.Start(new ProcessStartInfo()
            {
                FileName = path,
                UseShellExecute = true
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (ListViewItem item in _listView.Items)
            {
                if (item.Tag is IDisposable disposable)
                {
                    disposable.Dispose();

                    item.Tag = null;
                }
            }

            foreach (ListViewItem item in _customReportListView.Items)
            {
                if (item.Tag is IDisposable disposable)
                {
                    disposable.Dispose();

                    item.Tag = null;
                }
            }

            if (components != null)
            {
                components.Dispose();

                components = null;
            }
        }

        base.Dispose(disposing);
    }

    private static int GetFilterIndex(string extension)
    {
        switch (extension.ToUpperInvariant())
        {
            case ".JSON": return JsonFilterIndex;
            case ".PDF": return PdfFilterIndex;
        }

        return 0;
    }
}
