// DocumentModel.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Liber.Forms.Properties;
using Liber.Forms.RecentPaths;
using Liber.Sqlite;
using Liber.Sqlite.SqliteSerializers;

namespace Liber.Forms.Document;

internal sealed class DocumentModel<T>
{
    private const int DefaultFilterIndex = 2;

    private readonly IDocumentEditor<T> _editor;

    private bool _pendingClose;
    private int _openFilterOffset;
    private OpenFileDialog _openFileDialog = new OpenFileDialog()
    {
        RestoreDirectory = true
    };
    private SaveFileDialog _saveFileDialog = new SaveFileDialog()
    {
        RestoreDirectory = true
    };

    public DocumentModel(IDocumentEditor<T> editor, string recentPathPropertyName, IReadOnlyDictionary<string, IEnumerable<string>> filters)
    {
        editor.DragDrop += OnEditorDragDrop;
        editor.DragOver += OnEditorDragOver;
        editor.FormClosing += OnEditorFormClosing;
        _editor = editor;
        RecentPathManager = new RecentPathManager(recentPathPropertyName);

        InitializeFilters(filters);
        InitializeRecentPaths();
    }

    public string? Path { get; set; }
    public RecentPathManager RecentPathManager { get; }

    private void OnEditorDragOver(object? sender, DragEventArgs e)
    {
        if (e.Data is not null && e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effect = DragDropEffects.Copy;
        }
        else
        {
            e.Effect = DragDropEffects.None;
        }
    }

    private async void OnEditorDragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data == null || e.Data.GetData(DataFormats.FileDrop) is not string[] paths || paths.Length == 0)
        {
            return;
        }

        if (await TryCancelAsync())
        {
            return;
        }

        await _editor.ImportAsync(paths[0]);
    }

    private async void OnEditorFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_pendingClose)
        {
            return;
        }

        e.Cancel = true;

        if (await TryCancelAsync())
        {
            return;
        }

        _pendingClose = true;

        _editor.Close();
    }

    private void InitializeFilters(IReadOnlyDictionary<string, IEnumerable<string>> filters)
    {
        StringBuilder saveBuilder = new StringBuilder();

        foreach (KeyValuePair<string, IEnumerable<string>> filter in filters)
        {
            IEnumerable<string> extensions = filter.Value.Select(x => "*." + x);

            saveBuilder
                .Append(filter.Key)
                .Append(" (")
                .AppendJoin(';', extensions)
                .Append(")|")
                .AppendJoin(';', extensions)
                .Append('|');
        }

        if (saveBuilder.Length > 0)
        {
            saveBuilder.Remove(saveBuilder.Length - 1, length: 1);
        }

        _saveFileDialog.Filter = saveBuilder.ToString();

        IEnumerable<string> allExtensions = filters
            .SelectMany(x => x.Value)
            .Select(x => "*." + x);

        StringBuilder openBuilder = new StringBuilder();

        openBuilder
            .Append(Resources.AllExtensions)
            .Append(" (*.*)|*.*|");

        if (filters.Count > 1)
        {
            openBuilder
                .Append(Resources.AllSupportedExtensions)
                .Append(" (")
                .AppendJoin(';', allExtensions)
                .Append(")|")
                .AppendJoin(';', allExtensions)
                .Append('|');

            _openFilterOffset = 2;
        }
        else
        {
            _openFilterOffset = 1;
        }

        openBuilder.Append(saveBuilder);

        string defaultExtension = filters
            .SelectMany(x => x.Value)
            .FirstOrDefault() ?? string.Empty;

        _openFileDialog.DefaultExt = defaultExtension;
        _saveFileDialog.DefaultExt = defaultExtension;
        _openFileDialog.Filter = openBuilder.ToString();
        _openFileDialog.FilterIndex = _openFilterOffset + 1;
        _saveFileDialog.FilterIndex = 1;
    }

    private void InitializeRecentPaths()
    {
        _editor.RecentPathsToolStripMenuItem.Visible = false;
        _editor.RecentPathsToolStripSeparator.Visible = false;

        if (RecentPathManager.Empty)
        {
            return;
        }

        _editor.RecentPathsToolStripMenuItem.DropDownItems.Clear();

        int i = 1;

        foreach (string path in RecentPathManager.Paths)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            ToolStripItem item = _editor.RecentPathsToolStripMenuItem.DropDownItems.Add($"{i} - {path}");

            item.Click += async (_, _) => await _editor.ImportAsync(path);
            i++;

            string? directoryName = System.IO.Path.GetDirectoryName(path);

            if (directoryName != null)
            {
                FileDialogCustomPlace customPlace = new FileDialogCustomPlace(directoryName);

                _openFileDialog.CustomPlaces.Add(customPlace);
                _saveFileDialog.CustomPlaces.Add(customPlace);
            }
        }

        _editor.RecentPathsToolStripMenuItem.Visible = true;
        _editor.RecentPathsToolStripSeparator.Visible = true;

        //try
        //{
        //    JumpList list = JumpList.CreateJumpListForIndividualWindow(TaskbarManager.Instance.ApplicationId, Handle);
        //    JumpListCustomCategory companiesCategory = new JumpListCustomCategory(Resources.CompaniesJumpListCustomCategory);

        //    foreach (string path in _recentPathManager.Paths)
        //    {
        //        if (!File.Exists(path))
        //        {
        //            continue;
        //        }

        //        JumpListLink link = new JumpListLink(path, Path.GetFileName(path))
        //        {
        //            Arguments = "-1"
        //        };

        //        companiesCategory.AddJumpListItems(link);
        //    }

        //    list.AddCustomCategories(companiesCategory);
        //    list.Refresh();
        //}
        //catch (UnauthorizedAccessException) { }
        //catch (ObjectDisposedException) { }}
    }

    public async Task<bool> TryCancelAsync()
    {
        string? documentName = _editor.DocumentName;

        if (string.IsNullOrWhiteSpace(documentName))
        {
            documentName = System.IO.Path.GetFileNameWithoutExtension(Path);

            if (string.IsNullOrWhiteSpace(documentName))
            {
                documentName = Path ?? string.Empty;
            }
        }

        switch (FormattedStrings.ShowCancelMessage(documentName))
        {
            case DialogResult.No:
                return false;

            case DialogResult.Cancel:
                return true;
        }

        return !await SaveAsync();
    }

    public async Task<bool> OpenAsync(bool force = false)
    {
        if ((!force && await TryCancelAsync()) || !TryGetOpenPath(DefaultFilterIndex, out string? path))
        {
            return false;
        }

        return await _editor.ImportAsync(path);
    }

    public async Task<bool> SaveAsync()
    {
        if (Path == null)
        {
            return await SaveAsAsync();
        }

        await _editor.ExportAsync(Path, _editor.Value);

        return true;
    }

    public async Task<bool> SaveAsAsync()
    {
        if (!TryGetSavePath(DefaultFilterIndex, out string? path))
        {
            return false;
        }

        await _editor.ExportAsync(path, _editor.Value);

        return true;
    }

    public bool TryGetOpenPath(int filterIndex, [NotNullWhen(true)] out string? result)
    {
        _openFileDialog.FilterIndex = filterIndex + _openFilterOffset;

        if (_openFileDialog.ShowDialog() != DialogResult.OK)
        {
            result = null;

            return false;
        }

        result = _openFileDialog.FileName;

        return true;
    }

    public bool TryGetOpenPaths(int filterIndex, [MaybeNullWhen(false)] out string[] result)
    {
        _openFileDialog.FilterIndex = filterIndex + _openFilterOffset;
        _openFileDialog.Multiselect = true;

        try
        {
            if (_openFileDialog.ShowDialog() != DialogResult.OK)
            {
                result = null;

                return false;
            }

            result = _openFileDialog.FileNames;

            Array.Sort(result);

            return true;
        }
        finally
        {
            _openFileDialog.Multiselect = false;
        }
    }

    public bool TryGetSavePath(int filterIndex, [MaybeNullWhen(false)] out string result)
    {
        _saveFileDialog.FilterIndex = filterIndex;
        _saveFileDialog.FileName = _editor.DocumentName;

        if (_saveFileDialog.ShowDialog() != DialogResult.OK)
        {
            result = null;

            return false;
        }

        result = _saveFileDialog.FileName;

        return true;
    }

    public async Task ImportJsonAsync(string path)
    {
        await using FileStream input = File.OpenRead(path);

        T? value = await JsonSerializer.DeserializeAsync<T>(input, SerializationOptions.Json);

        if (value == null)
        {
            throw new JsonException();
        }

        _editor.SetValue(value);
    }

    public async Task ImportSqliteAsync(string path, ISqliteSerializer<T> serializer)
    {
        if (await SqliteUtilities.CheckPasswordAsync(path, string.Empty))
        {
            _editor.SetValue(await serializer.DeserializeAsync(path, string.Empty));

            return;
        }

        DialogResult result;
        string password;

        do
        {
            using PasswordForm form = new PasswordForm();

            if (form.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            password = form.Password;

            if (await SqliteUtilities.CheckPasswordAsync(path, password))
            {
                break;
            }

            result = MessageBox.Show(
                Resources.IncorrectPasswordError,
                Resources.ExceptionCaption,
                MessageBoxButtons.AbortRetryIgnore,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Abort)
            {
                return;
            }
        }
        while (result == DialogResult.Retry);

        _editor.SetValue(await serializer.DeserializeAsync(path, password));
    }
}
