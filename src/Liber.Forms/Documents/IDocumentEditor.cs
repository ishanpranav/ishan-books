// IDocumentEditor.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System.Threading.Tasks;
using System.Windows.Forms;

namespace Liber.Forms.Documents;

internal interface IDocumentEditor<T>
{
    T Value { get; }
    string DocumentName { get; }
    ToolStripMenuItem RecentPathsToolStripMenuItem { get; }
    ToolStripSeparator RecentPathsToolStripSeparator { get; }

    event DragEventHandler DragDrop;
    event DragEventHandler DragOver;
    event FormClosingEventHandler FormClosing;

    void SetValue(T value);
    Task<bool> ImportAsync(string path);
    Task ExportAsync(string path, T value);
    void Close();
}
