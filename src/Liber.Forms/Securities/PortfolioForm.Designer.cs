// SecuritiesForm.Designer.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

namespace Liber.Forms.Securities;

partial class PortfolioForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PortfolioForm));
        securityDataGridView = new System.Windows.Forms.DataGridViewEx();
        securitySymbolColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colorColumn = new System.Windows.Forms.DataGridViewColorColumn();
        _tabControl = new System.Windows.Forms.TabControl();
        dashboardTabPage = new System.Windows.Forms.TabPage();
        _webView = new Liber.Forms.Reports.ReportWebView();
        securityTabPage = new System.Windows.Forms.TabPage();
        tradeTabPage = new System.Windows.Forms.TabPage();
        tradeDataGridView = new System.Windows.Forms.DataGridViewEx();
        tradeSymbolColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        postedColumn = new System.Windows.Forms.CalendarColumn();
        typeColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
        quantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        costColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        commissionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        priceTabPage = new System.Windows.Forms.TabPage();
        priceDataGridView = new System.Windows.Forms.DataGridViewEx();
        priceSymbolColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        priceTimestampColumn = new System.Windows.Forms.CalendarColumn();
        closeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        adjustedCloseColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dividendTabPage = new System.Windows.Forms.TabPage();
        dividendDataGridView = new System.Windows.Forms.DataGridViewEx();
        dividendSymbolColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dividendTimestampColumn = new System.Windows.Forms.CalendarColumn();
        dividendPaidColumn = new System.Windows.Forms.CalendarColumn();
        valueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        splitTabPage = new System.Windows.Forms.TabPage();
        splitDataGridView = new System.Windows.Forms.DataGridViewEx();
        dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        splitTimestampColumn = new System.Windows.Forms.CalendarColumn();
        factorColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        statusStrip1 = new System.Windows.Forms.StatusStrip();
        toolStripDropDownButton2 = new System.Windows.Forms.ToolStripDropDownButton();
        newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        importToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        importYahooFinanceTradesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        importCharlesSchwabTradesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
        saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        exportYahooFinanceTradesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        recentPathsToolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
        recentPathsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
        dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        refreshDividendsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        refreshPricesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        toolStrip1 = new System.Windows.Forms.ToolStrip();
        newToolStripButton = new System.Windows.Forms.ToolStripButton();
        openToolStripButton = new System.Windows.Forms.ToolStripButton();
        saveToolStripButton = new System.Windows.Forms.ToolStripButton();
        saveAsToolStripButton = new System.Windows.Forms.ToolStripButton();
        toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
        nameToolStripTextBox = new System.Windows.Forms.ToolStripTextBox();
        exportFlowsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        ((System.ComponentModel.ISupportInitialize)securityDataGridView).BeginInit();
        _tabControl.SuspendLayout();
        dashboardTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_webView).BeginInit();
        securityTabPage.SuspendLayout();
        tradeTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)tradeDataGridView).BeginInit();
        priceTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)priceDataGridView).BeginInit();
        dividendTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dividendDataGridView).BeginInit();
        splitTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitDataGridView).BeginInit();
        statusStrip1.SuspendLayout();
        toolStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // securityDataGridView
        // 
        securityDataGridView.AllowUserToOrderColumns = true;
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
        securityDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        securityDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(248, 249, 250);
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        securityDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        securityDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        securityDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { securitySymbolColumn, nameColumn, colorColumn });
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        securityDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
        securityDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
        securityDataGridView.GridColor = System.Drawing.Color.FromArgb(33, 37, 41);
        securityDataGridView.Location = new System.Drawing.Point(3, 3);
        securityDataGridView.Name = "securityDataGridView";
        securityDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        securityDataGridView.Size = new System.Drawing.Size(542, 262);
        securityDataGridView.TabIndex = 0;
        securityDataGridView.DataError += OnDataGridViewDataError;
        // 
        // securitySymbolColumn
        // 
        securitySymbolColumn.HeaderText = "Symbol";
        securitySymbolColumn.Name = "securitySymbolColumn";
        // 
        // nameColumn
        // 
        nameColumn.HeaderText = "Name";
        nameColumn.Name = "nameColumn";
        // 
        // colorColumn
        // 
        colorColumn.HeaderText = "Color";
        colorColumn.Name = "colorColumn";
        colorColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        // 
        // _tabControl
        // 
        _tabControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        _tabControl.Controls.Add(dashboardTabPage);
        _tabControl.Controls.Add(securityTabPage);
        _tabControl.Controls.Add(tradeTabPage);
        _tabControl.Controls.Add(priceTabPage);
        _tabControl.Controls.Add(dividendTabPage);
        _tabControl.Controls.Add(splitTabPage);
        _tabControl.Location = new System.Drawing.Point(12, 28);
        _tabControl.Name = "_tabControl";
        _tabControl.SelectedIndex = 0;
        _tabControl.Size = new System.Drawing.Size(556, 296);
        _tabControl.TabIndex = 5;
        // 
        // dashboardTabPage
        // 
        dashboardTabPage.Controls.Add(_webView);
        dashboardTabPage.Location = new System.Drawing.Point(4, 24);
        dashboardTabPage.Name = "dashboardTabPage";
        dashboardTabPage.Padding = new System.Windows.Forms.Padding(3);
        dashboardTabPage.Size = new System.Drawing.Size(548, 268);
        dashboardTabPage.TabIndex = 5;
        dashboardTabPage.Text = "Dashboard";
        dashboardTabPage.UseVisualStyleBackColor = true;
        // 
        // _webView
        // 
        _webView.AllowExternalDrop = true;
        _webView.CreationProperties = null;
        _webView.DefaultBackgroundColor = System.Drawing.Color.White;
        _webView.Dock = System.Windows.Forms.DockStyle.Fill;
        _webView.Location = new System.Drawing.Point(3, 3);
        _webView.Name = "_webView";
        _webView.Size = new System.Drawing.Size(542, 262);
        _webView.TabIndex = 0;
        _webView.ZoomFactor = 1D;
        // 
        // securityTabPage
        // 
        securityTabPage.Controls.Add(securityDataGridView);
        securityTabPage.Location = new System.Drawing.Point(4, 24);
        securityTabPage.Name = "securityTabPage";
        securityTabPage.Padding = new System.Windows.Forms.Padding(3);
        securityTabPage.Size = new System.Drawing.Size(548, 268);
        securityTabPage.TabIndex = 0;
        securityTabPage.Text = "Securities";
        securityTabPage.UseVisualStyleBackColor = true;
        // 
        // tradeTabPage
        // 
        tradeTabPage.Controls.Add(tradeDataGridView);
        tradeTabPage.Location = new System.Drawing.Point(4, 24);
        tradeTabPage.Name = "tradeTabPage";
        tradeTabPage.Padding = new System.Windows.Forms.Padding(3);
        tradeTabPage.Size = new System.Drawing.Size(548, 268);
        tradeTabPage.TabIndex = 1;
        tradeTabPage.Text = "Trades";
        tradeTabPage.UseVisualStyleBackColor = true;
        // 
        // tradeDataGridView
        // 
        tradeDataGridView.AllowUserToOrderColumns = true;
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
        dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
        tradeDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        tradeDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(248, 249, 250);
        dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        tradeDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        tradeDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        tradeDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { tradeSymbolColumn, postedColumn, typeColumn, quantityColumn, costColumn, commissionColumn });
        dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black;
        dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        tradeDataGridView.DefaultCellStyle = dataGridViewCellStyle9;
        tradeDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
        tradeDataGridView.GridColor = System.Drawing.Color.FromArgb(33, 37, 41);
        tradeDataGridView.Location = new System.Drawing.Point(3, 3);
        tradeDataGridView.Name = "tradeDataGridView";
        tradeDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        tradeDataGridView.Size = new System.Drawing.Size(542, 262);
        tradeDataGridView.TabIndex = 1;
        // 
        // tradeSymbolColumn
        // 
        tradeSymbolColumn.HeaderText = "Symbol";
        tradeSymbolColumn.Name = "tradeSymbolColumn";
        // 
        // postedColumn
        // 
        postedColumn.HeaderText = "Date";
        postedColumn.Name = "postedColumn";
        postedColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        // 
        // typeColumn
        // 
        typeColumn.HeaderText = "Type";
        typeColumn.Name = "typeColumn";
        typeColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        typeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        // 
        // quantityColumn
        // 
        dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        quantityColumn.DefaultCellStyle = dataGridViewCellStyle6;
        quantityColumn.HeaderText = "Quantity";
        quantityColumn.Name = "quantityColumn";
        // 
        // costColumn
        // 
        dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        costColumn.DefaultCellStyle = dataGridViewCellStyle7;
        costColumn.HeaderText = "Cost";
        costColumn.Name = "costColumn";
        // 
        // commissionColumn
        // 
        dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        commissionColumn.DefaultCellStyle = dataGridViewCellStyle8;
        commissionColumn.HeaderText = "Commission";
        commissionColumn.Name = "commissionColumn";
        // 
        // priceTabPage
        // 
        priceTabPage.Controls.Add(priceDataGridView);
        priceTabPage.Location = new System.Drawing.Point(4, 24);
        priceTabPage.Name = "priceTabPage";
        priceTabPage.Padding = new System.Windows.Forms.Padding(3);
        priceTabPage.Size = new System.Drawing.Size(548, 268);
        priceTabPage.TabIndex = 2;
        priceTabPage.Text = "Prices";
        priceTabPage.UseVisualStyleBackColor = true;
        // 
        // priceDataGridView
        // 
        priceDataGridView.AllowUserToOrderColumns = true;
        dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
        dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.Black;
        priceDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
        priceDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(248, 249, 250);
        dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        priceDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
        priceDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        priceDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { priceSymbolColumn, priceTimestampColumn, closeColumn, adjustedCloseColumn });
        dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.Black;
        dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        priceDataGridView.DefaultCellStyle = dataGridViewCellStyle12;
        priceDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
        priceDataGridView.GridColor = System.Drawing.Color.FromArgb(33, 37, 41);
        priceDataGridView.Location = new System.Drawing.Point(3, 3);
        priceDataGridView.Name = "priceDataGridView";
        priceDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        priceDataGridView.Size = new System.Drawing.Size(542, 262);
        priceDataGridView.TabIndex = 1;
        // 
        // priceSymbolColumn
        // 
        priceSymbolColumn.HeaderText = "Symbol";
        priceSymbolColumn.Name = "priceSymbolColumn";
        // 
        // priceTimestampColumn
        // 
        priceTimestampColumn.HeaderText = "Date";
        priceTimestampColumn.Name = "priceTimestampColumn";
        priceTimestampColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        priceTimestampColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        // 
        // closeColumn
        // 
        closeColumn.HeaderText = "Close";
        closeColumn.Name = "closeColumn";
        // 
        // adjustedCloseColumn
        // 
        adjustedCloseColumn.HeaderText = "Adjusted Close";
        adjustedCloseColumn.Name = "adjustedCloseColumn";
        // 
        // dividendTabPage
        // 
        dividendTabPage.Controls.Add(dividendDataGridView);
        dividendTabPage.Location = new System.Drawing.Point(4, 24);
        dividendTabPage.Name = "dividendTabPage";
        dividendTabPage.Padding = new System.Windows.Forms.Padding(3);
        dividendTabPage.Size = new System.Drawing.Size(548, 268);
        dividendTabPage.TabIndex = 3;
        dividendTabPage.Text = "Dividends";
        dividendTabPage.UseVisualStyleBackColor = true;
        // 
        // dividendDataGridView
        // 
        dividendDataGridView.AllowUserToOrderColumns = true;
        dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
        dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.Black;
        dividendDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
        dividendDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(248, 249, 250);
        dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dividendDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
        dividendDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dividendDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dividendSymbolColumn, dividendTimestampColumn, dividendPaidColumn, valueColumn });
        dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.Black;
        dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dividendDataGridView.DefaultCellStyle = dataGridViewCellStyle15;
        dividendDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
        dividendDataGridView.GridColor = System.Drawing.Color.FromArgb(33, 37, 41);
        dividendDataGridView.Location = new System.Drawing.Point(3, 3);
        dividendDataGridView.Name = "dividendDataGridView";
        dividendDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dividendDataGridView.Size = new System.Drawing.Size(542, 262);
        dividendDataGridView.TabIndex = 2;
        // 
        // dividendSymbolColumn
        // 
        dividendSymbolColumn.HeaderText = "Symbol";
        dividendSymbolColumn.Name = "dividendSymbolColumn";
        // 
        // dividendTimestampColumn
        // 
        dividendTimestampColumn.HeaderText = "Ex-Date";
        dividendTimestampColumn.Name = "dividendTimestampColumn";
        dividendTimestampColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        // 
        // dividendPaidColumn
        // 
        dividendPaidColumn.HeaderText = "Payment Date";
        dividendPaidColumn.Name = "dividendPaidColumn";
        dividendPaidColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        // 
        // valueColumn
        // 
        valueColumn.HeaderText = "Value";
        valueColumn.Name = "valueColumn";
        // 
        // splitTabPage
        // 
        splitTabPage.Controls.Add(splitDataGridView);
        splitTabPage.Location = new System.Drawing.Point(4, 24);
        splitTabPage.Name = "splitTabPage";
        splitTabPage.Padding = new System.Windows.Forms.Padding(3);
        splitTabPage.Size = new System.Drawing.Size(548, 268);
        splitTabPage.TabIndex = 4;
        splitTabPage.Text = "Splits";
        splitTabPage.UseVisualStyleBackColor = true;
        // 
        // splitDataGridView
        // 
        splitDataGridView.AllowUserToOrderColumns = true;
        dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(242, 242, 242);
        dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.Black;
        splitDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
        splitDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(248, 249, 250);
        dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        splitDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
        splitDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        splitDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn1, splitTimestampColumn, factorColumn });
        dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(224, 220, 228);
        dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.Black;
        dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        splitDataGridView.DefaultCellStyle = dataGridViewCellStyle18;
        splitDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
        splitDataGridView.GridColor = System.Drawing.Color.FromArgb(33, 37, 41);
        splitDataGridView.Location = new System.Drawing.Point(3, 3);
        splitDataGridView.Name = "splitDataGridView";
        splitDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        splitDataGridView.Size = new System.Drawing.Size(542, 262);
        splitDataGridView.TabIndex = 3;
        // 
        // dataGridViewTextBoxColumn1
        // 
        dataGridViewTextBoxColumn1.HeaderText = "Symbol";
        dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
        // 
        // splitTimestampColumn
        // 
        splitTimestampColumn.HeaderText = "Effective Date";
        splitTimestampColumn.Name = "splitTimestampColumn";
        splitTimestampColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        // 
        // factorColumn
        // 
        factorColumn.HeaderText = "Split Factor";
        factorColumn.Name = "factorColumn";
        // 
        // statusStrip1
        // 
        statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripDropDownButton2, toolStripDropDownButton1 });
        statusStrip1.Location = new System.Drawing.Point(0, 327);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new System.Drawing.Size(580, 22);
        statusStrip1.TabIndex = 7;
        statusStrip1.Text = "statusStrip1";
        // 
        // toolStripDropDownButton2
        // 
        toolStripDropDownButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        toolStripDropDownButton2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, importToolStripMenuItem, toolStripSeparator, saveToolStripMenuItem, saveAsToolStripMenuItem, exportToolStripMenuItem, recentPathsToolStripSeparator, recentPathsToolStripMenuItem });
        toolStripDropDownButton2.Image = (System.Drawing.Image)resources.GetObject("toolStripDropDownButton2.Image");
        toolStripDropDownButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
        toolStripDropDownButton2.Name = "toolStripDropDownButton2";
        toolStripDropDownButton2.Size = new System.Drawing.Size(66, 20);
        toolStripDropDownButton2.Text = "&Portfolio";
        // 
        // newToolStripMenuItem
        // 
        newToolStripMenuItem.Image = VisualStudioImageLibrary.AddDocument;
        newToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
        newToolStripMenuItem.Name = "newToolStripMenuItem";
        newToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
        newToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        newToolStripMenuItem.Text = "&New";
        newToolStripMenuItem.Click += OnNewToolStripMenuItemClick;
        // 
        // openToolStripMenuItem
        // 
        openToolStripMenuItem.Image = VisualStudioImageLibrary.OpenFile;
        openToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
        openToolStripMenuItem.Name = "openToolStripMenuItem";
        openToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
        openToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        openToolStripMenuItem.Text = "&Open";
        openToolStripMenuItem.Click += OnOpenToolStripMenuItemClick;
        // 
        // importToolStripMenuItem
        // 
        importToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { importYahooFinanceTradesToolStripMenuItem, importCharlesSchwabTradesToolStripMenuItem });
        importToolStripMenuItem.Name = "importToolStripMenuItem";
        importToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        importToolStripMenuItem.Text = "I&mport";
        // 
        // importYahooFinanceTradesToolStripMenuItem
        // 
        importYahooFinanceTradesToolStripMenuItem.Image = VisualStudioImageLibrary.Import;
        importYahooFinanceTradesToolStripMenuItem.Name = "importYahooFinanceTradesToolStripMenuItem";
        importYahooFinanceTradesToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
        importYahooFinanceTradesToolStripMenuItem.Text = "Yahoo! Finance Portfolio (*.csv)";
        importYahooFinanceTradesToolStripMenuItem.Click += OnImportYahooFinanceTradesToolStripMenuItemClick;
        // 
        // importCharlesSchwabTradesToolStripMenuItem
        // 
        importCharlesSchwabTradesToolStripMenuItem.Image = VisualStudioImageLibrary.Import;
        importCharlesSchwabTradesToolStripMenuItem.Name = "importCharlesSchwabTradesToolStripMenuItem";
        importCharlesSchwabTradesToolStripMenuItem.Size = new System.Drawing.Size(298, 22);
        importCharlesSchwabTradesToolStripMenuItem.Text = "Charles Schwab Transaction History (*.csv)";
        importCharlesSchwabTradesToolStripMenuItem.Click += OnImportCharlesSchwabTradesToolStripMenuItemClick;
        // 
        // toolStripSeparator
        // 
        toolStripSeparator.Name = "toolStripSeparator";
        toolStripSeparator.Size = new System.Drawing.Size(177, 6);
        // 
        // saveToolStripMenuItem
        // 
        saveToolStripMenuItem.Image = VisualStudioImageLibrary.Save;
        saveToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Magenta;
        saveToolStripMenuItem.Name = "saveToolStripMenuItem";
        saveToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
        saveToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        saveToolStripMenuItem.Text = "&Save";
        saveToolStripMenuItem.Click += OnSaveToolStripMenuItemClick;
        // 
        // saveAsToolStripMenuItem
        // 
        saveAsToolStripMenuItem.Image = VisualStudioImageLibrary.SaveAs;
        saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
        saveAsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        saveAsToolStripMenuItem.Text = "Save &As";
        saveAsToolStripMenuItem.Click += OnSaveAsToolStripMenuItemClick;
        // 
        // exportToolStripMenuItem
        // 
        exportToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { exportYahooFinanceTradesToolStripMenuItem, exportFlowsToolStripMenuItem });
        exportToolStripMenuItem.Name = "exportToolStripMenuItem";
        exportToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        exportToolStripMenuItem.Text = "Export";
        // 
        // exportYahooFinanceTradesToolStripMenuItem
        // 
        exportYahooFinanceTradesToolStripMenuItem.Image = VisualStudioImageLibrary.Export;
        exportYahooFinanceTradesToolStripMenuItem.Name = "exportYahooFinanceTradesToolStripMenuItem";
        exportYahooFinanceTradesToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
        exportYahooFinanceTradesToolStripMenuItem.Text = "Yahoo! Finance Portfolio (*.csv)";
        exportYahooFinanceTradesToolStripMenuItem.Click += OnExportYahooFinanceTradesToolStripMenuItemClick;
        // 
        // recentPathsToolStripSeparator
        // 
        recentPathsToolStripSeparator.Name = "recentPathsToolStripSeparator";
        recentPathsToolStripSeparator.Size = new System.Drawing.Size(177, 6);
        // 
        // recentPathsToolStripMenuItem
        // 
        recentPathsToolStripMenuItem.Name = "recentPathsToolStripMenuItem";
        recentPathsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        recentPathsToolStripMenuItem.Text = "Recent Paths";
        recentPathsToolStripMenuItem.Visible = false;
        // 
        // toolStripDropDownButton1
        // 
        toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { dashboardToolStripMenuItem, toolStripSeparator1, refreshDividendsToolStripMenuItem, refreshPricesToolStripMenuItem });
        toolStripDropDownButton1.Image = (System.Drawing.Image)resources.GetObject("toolStripDropDownButton1.Image");
        toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
        toolStripDropDownButton1.Name = "toolStripDropDownButton1";
        toolStripDropDownButton1.Size = new System.Drawing.Size(59, 20);
        toolStripDropDownButton1.Text = "&Refresh";
        // 
        // dashboardToolStripMenuItem
        // 
        dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
        dashboardToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
        dashboardToolStripMenuItem.Text = "Dashboard";
        dashboardToolStripMenuItem.Click += OnDashboardToolStripMenuItemClick;
        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new System.Drawing.Size(128, 6);
        // 
        // refreshDividendsToolStripMenuItem
        // 
        refreshDividendsToolStripMenuItem.Name = "refreshDividendsToolStripMenuItem";
        refreshDividendsToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
        refreshDividendsToolStripMenuItem.Text = "&Dividends";
        refreshDividendsToolStripMenuItem.Click += OnDividendRefreshButtonClick;
        // 
        // refreshPricesToolStripMenuItem
        // 
        refreshPricesToolStripMenuItem.Name = "refreshPricesToolStripMenuItem";
        refreshPricesToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
        refreshPricesToolStripMenuItem.Text = "&Prices";
        refreshPricesToolStripMenuItem.Click += OnPriceRefreshButtonClick;
        // 
        // toolStrip1
        // 
        toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { newToolStripButton, openToolStripButton, saveToolStripButton, saveAsToolStripButton, toolStripSeparator6, nameToolStripTextBox });
        toolStrip1.Location = new System.Drawing.Point(0, 0);
        toolStrip1.Name = "toolStrip1";
        toolStrip1.Size = new System.Drawing.Size(580, 25);
        toolStrip1.TabIndex = 8;
        toolStrip1.Text = "toolStrip1";
        // 
        // newToolStripButton
        // 
        newToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
        newToolStripButton.Image = VisualStudioImageLibrary.AddDocument;
        newToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
        newToolStripButton.Name = "newToolStripButton";
        newToolStripButton.Size = new System.Drawing.Size(23, 22);
        newToolStripButton.Text = "&New";
        newToolStripButton.Click += OnNewToolStripMenuItemClick;
        // 
        // openToolStripButton
        // 
        openToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
        openToolStripButton.Image = VisualStudioImageLibrary.OpenFile;
        openToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
        openToolStripButton.Name = "openToolStripButton";
        openToolStripButton.Size = new System.Drawing.Size(23, 22);
        openToolStripButton.Text = "&Open";
        openToolStripButton.Click += OnOpenToolStripMenuItemClick;
        // 
        // saveToolStripButton
        // 
        saveToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
        saveToolStripButton.Image = VisualStudioImageLibrary.Save;
        saveToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
        saveToolStripButton.Name = "saveToolStripButton";
        saveToolStripButton.Size = new System.Drawing.Size(23, 22);
        saveToolStripButton.Text = "&Save";
        saveToolStripButton.Click += OnSaveToolStripMenuItemClick;
        // 
        // saveAsToolStripButton
        // 
        saveAsToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
        saveAsToolStripButton.Image = VisualStudioImageLibrary.SaveAs;
        saveAsToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
        saveAsToolStripButton.Name = "saveAsToolStripButton";
        saveAsToolStripButton.Size = new System.Drawing.Size(23, 22);
        saveAsToolStripButton.Text = "Save As";
        saveAsToolStripButton.Click += OnSaveAsToolStripMenuItemClick;
        // 
        // toolStripSeparator6
        // 
        toolStripSeparator6.Name = "toolStripSeparator6";
        toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
        // 
        // nameToolStripTextBox
        // 
        nameToolStripTextBox.Name = "nameToolStripTextBox";
        nameToolStripTextBox.Size = new System.Drawing.Size(100, 25);
        nameToolStripTextBox.TextChanged += OnNameToolStripTextBoxTextChanged;
        // 
        // exportFlowsToolStripMenuItem
        // 
        exportFlowsToolStripMenuItem.Image = VisualStudioImageLibrary.Export;
        exportFlowsToolStripMenuItem.Name = "exportFlowsToolStripMenuItem";
        exportFlowsToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
        exportFlowsToolStripMenuItem.Text = "Cash Flows (*.csv)";
        exportFlowsToolStripMenuItem.Click += OnExportFlowsToolStripMenuItem_Click;
        // 
        // PortfolioForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(580, 349);
        Controls.Add(statusStrip1);
        Controls.Add(toolStrip1);
        Controls.Add(_tabControl);
        Name = "PortfolioForm";
        Text = "Portfolio";
        WindowState = System.Windows.Forms.FormWindowState.Maximized;
        Load += OnLoad;
        ((System.ComponentModel.ISupportInitialize)securityDataGridView).EndInit();
        _tabControl.ResumeLayout(false);
        dashboardTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_webView).EndInit();
        securityTabPage.ResumeLayout(false);
        tradeTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)tradeDataGridView).EndInit();
        priceTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)priceDataGridView).EndInit();
        dividendTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dividendDataGridView).EndInit();
        splitTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitDataGridView).EndInit();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        toolStrip1.ResumeLayout(false);
        toolStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridViewEx securityDataGridView;
    private System.Windows.Forms.TabControl _tabControl;
    private System.Windows.Forms.TabPage securityTabPage;
    private System.Windows.Forms.TabPage tradeTabPage;
    private System.Windows.Forms.DataGridViewEx tradeDataGridView;
    private System.Windows.Forms.TabPage priceTabPage;
    private System.Windows.Forms.DataGridViewEx priceDataGridView;
    private System.Windows.Forms.TabPage dividendTabPage;
    private System.Windows.Forms.DataGridViewEx dividendDataGridView;
    private System.Windows.Forms.DataGridViewTextBoxColumn securitySymbolColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
    private System.Windows.Forms.DataGridViewColorColumn colorColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn priceSymbolColumn;
    private System.Windows.Forms.CalendarColumn priceTimestampColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn closeColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn adjustedCloseColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn dividendSymbolColumn;
    private System.Windows.Forms.CalendarColumn dividendTimestampColumn;
    private System.Windows.Forms.CalendarColumn dividendPaidColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn valueColumn;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton2;
    private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
    private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator recentPathsToolStripSeparator;
    private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
    private System.Windows.Forms.ToolStripMenuItem refreshPricesToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem refreshDividendsToolStripMenuItem;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton newToolStripButton;
    private System.Windows.Forms.ToolStripButton openToolStripButton;
    private System.Windows.Forms.ToolStripButton saveToolStripButton;
    private System.Windows.Forms.ToolStripButton saveAsToolStripButton;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
    private System.Windows.Forms.DataGridViewTextBoxColumn tradeSymbolColumn;
    private System.Windows.Forms.CalendarColumn postedColumn;
    private System.Windows.Forms.DataGridViewComboBoxColumn typeColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn quantityColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn costColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn commissionColumn;
    private System.Windows.Forms.ToolStripTextBox nameToolStripTextBox;
    private System.Windows.Forms.ToolStripMenuItem recentPathsToolStripMenuItem;
    private System.Windows.Forms.TabPage splitTabPage;
    private System.Windows.Forms.DataGridViewEx splitDataGridView;
    private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    private System.Windows.Forms.CalendarColumn splitTimestampColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn factorColumn;
    private System.Windows.Forms.TabPage dashboardTabPage;
    private Reports.ReportWebView _webView;
    private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem importToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem importYahooFinanceTradesToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem importCharlesSchwabTradesToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem exportYahooFinanceTradesToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem exportFlowsToolStripMenuItem;
}
