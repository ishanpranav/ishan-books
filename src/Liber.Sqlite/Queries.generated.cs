// Queries.generated.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

namespace Liber.Sqlite;

internal static class Queries
{
    public const string CheckPassword = " SELECT \"name\" FROM \"sqlite_master\" WHERE \"type\" = 'table' ; ";

    public const string CreateCompany = " PRAGMA foreign_keys = OFF; DROP TABLE IF EXISTS \"Company\"; DROP TABLE IF EXISTS \"Account\"; DROP TABLE IF EXISTS \"Transaction\"; DROP TABLE IF EXISTS \"Line\"; PRAGMA foreign_keys = ON; CREATE TABLE \"Company\" ( \"Id\" INTEGER NOT NULL UNIQUE, \"Name\" TEXT, \"NextAccountNumber\" INTEGER NOT NULL, \"NextTransactionNumber\" INTEGER NOT NULL, \"Type\" INTEGER NOT NULL, \"Color\" INTEGER, \"EquityAccount\" TEXT NOT NULL, \"OtherEquityAccount\" TEXT NOT NULL, \"FiscalYearStarted\" TEXT NOT NULL, \"FiscalYearPosted\" TEXT NOT NULL, \"ReportingPeriod\" INTEGER NOT NULL, \"CustomStarted\" TEXT, \"CustomPosted\" TEXT, PRIMARY KEY(\"Id\" AUTOINCREMENT) ); CREATE TABLE \"Account\" ( \"Id\" TEXT NOT NULL UNIQUE, \"ParentId\" TEXT, \"Number\" INTEGER DEFAULT 0, \"Name\" TEXT NOT NULL UNIQUE, \"Type\" INTEGER NOT NULL DEFAULT 0, \"Placeholder\" INTEGER NOT NULL DEFAULT 0, \"Description\" TEXT, \"Memo\" TEXT, \"Color\" INTEGER, \"TaxType\" TEXT, \"Inactive\" INTEGER NOT NULL DEFAULT 0, \"CashFlow\" INTEGER NOT NULL DEFAULT 0, PRIMARY KEY(\"Id\"), FOREIGN KEY(\"ParentId\") REFERENCES \"Account\"(\"Id\") ); CREATE TABLE \"Transaction\" ( \"Id\" TEXT NOT NULL UNIQUE, \"Posted\" TEXT NOT NULL, \"Number\" INTEGER DEFAULT 0, \"Name\" TEXT, \"Memo\" TEXT, PRIMARY KEY(\"Id\") ); CREATE TABLE \"Line\" ( \"Id\" INTEGER NOT NULL UNIQUE, \"TransactionId\" TEXT NOT NULL, \"AccountId\" TEXT NOT NULL, \"Balance\" INTEGER NOT NULL, \"Description\" TEXT, \"Reconciled\" TEXT, FOREIGN KEY(\"TransactionId\") REFERENCES \"Transaction\"(\"Id\"), FOREIGN KEY(\"AccountId\") REFERENCES \"Account\"(\"Id\"), PRIMARY KEY(\"Id\" AUTOINCREMENT) ); INSERT INTO \"main\".\"Company\" ( \"Name\", \"NextAccountNumber\", \"NextTransactionNumber\", \"Type\", \"Color\", \"EquityAccount\", \"OtherEquityAccount\", \"FiscalYearStarted\", \"FiscalYearPosted\", \"ReportingPeriod\", \"CustomStarted\", \"CustomPosted\" ) VALUES ( @name, @nextAccountNumber, @nextTransactionNumber, @type, @color, @equityAccount, @otherEquityAccount, @fiscalYearStarted, @fiscalYearPosted, @reportingPeriod, @customStarted, @customPosted ); ";

    public const string CreatePortfolio = " PRAGMA foreign_keys = OFF; DROP TABLE IF EXISTS \"Portfolio\"; DROP TABLE IF EXISTS \"Security\"; DROP TABLE IF EXISTS \"Trade\"; DROP TABLE IF EXISTS \"Price\"; DROP TABLE IF EXISTS \"Dividend\"; DROP TABLE IF EXISTS \"Split\"; PRAGMA foreign_keys = ON; CREATE TABLE IF NOT EXISTS \"Portfolio\" ( \"Id\" INTEGER NOT NULL UNIQUE, \"Name\" TEXT, \"Color\" INTEGER, PRIMARY KEY(\"Id\" AUTOINCREMENT) ); CREATE TABLE IF NOT EXISTS \"Security\" ( \"Id\" TEXT NOT NULL UNIQUE, \"Symbol\" TEXT NOT NULL UNIQUE, \"Name\" TEXT, \"Color\" INTEGER, PRIMARY KEY(\"Id\") ); CREATE TABLE IF NOT EXISTS \"Trade\" ( \"Id\" TEXT NOT NULL UNIQUE, \"SecurityId\" TEXT NOT NULL, \"Posted\" TEXT NOT NULL, \"Type\" INTEGER NOT NULL, \"Quantity\" INTEGER NOT NULL, \"Cost\" INTEGER NOT NULL, \"Commission\" INTEGER NOT NULL, PRIMARY KEY(\"Id\") FOREIGN KEY(\"SecurityId\") REFERENCES \"Security\"(\"Id\") ); CREATE TABLE IF NOT EXISTS \"Price\" ( \"SecurityId\" TEXT NOT NULL, \"Timestamp\" TEXT NOT NULL, \"Close\" INTEGER NOT NULL, \"AdjustedClose\" INTEGER, PRIMARY KEY(\"SecurityId\", \"Timestamp\"), FOREIGN KEY(\"SecurityId\") REFERENCES \"Security\"(\"Id\") ); CREATE TABLE IF NOT EXISTS \"Dividend\" ( \"SecurityId\" TEXT NOT NULL, \"Timestamp\" TEXT NOT NULL, \"Paid\" TEXT NOT NULL, \"Value\" INTEGER NOT NULL, PRIMARY KEY(\"SecurityId\", \"Timestamp\"), FOREIGN KEY(\"SecurityId\") REFERENCES \"Security\"(\"Id\") ); CREATE TABLE IF NOT EXISTS \"Split\" ( \"SecurityId\" TEXT NOT NULL, \"Timestamp\" TEXT NOT NULL, \"Factor\" REAL NOT NULL, PRIMARY KEY(\"SecurityId\", \"Timestamp\"), FOREIGN KEY(\"SecurityId\") REFERENCES \"Security\"(\"Id\") ); INSERT INTO \"main\".\"Portfolio\" ( \"Name\", \"Color\" ) VALUES ( @name, @color ); ";

    public const string DisableForeignKeys = " PRAGMA foreign_keys = OFF; ";

    public const string EnableForeignKeys = " PRAGMA foreign_keys = ON; ";

    public const string GnuCashSelectAccounts = " SELECT account.\"guid\" \"Id\", COALESCE(account.parent_guid, '00000000-0000-0000-0000-000000000000') \"ParentId\", COALESCE(NULLIF(account.code, ''), 0) \"Number\", account.\"name\" \"Name\", account.account_type \"Type\", account.placeholder \"Placeholder\", account.\"description\" \"Description\", MIN(CASE WHEN slot.\"name\" = 'notes' THEN slot.string_val END) \"Memo\", MIN(CASE WHEN slot.\"name\" = 'color' THEN slot.string_val END) \"Color\", MIN(CASE WHEN slot.\"name\" = 'tax-related' THEN CASE WHEN slot.string_val = 'true' THEN 1 ELSE 0 END END) \"TaxRelated\", account.\"hidden\" \"Inactive\", NULL \"CashFlow\", MIN(CASE WHEN slot.\"name\" = 'reconcile-info/last-date' THEN slot.int64_val END) \"Reconciled\" FROM accounts account LEFT JOIN slots slot ON account.\"guid\" = slot.obj_guid WHERE account.account_type <> 'ROOT' GROUP BY account.\"guid\"; ";

    public const string GnuCashSelectCompany = " SELECT (SELECT slot.string_val FROM slots slot WHERE slot.\"name\" = 'options/Business/Company Name' LIMIT 1) \"Name\", (SELECT slot.string_val FROM slots slot WHERE slot.\"name\" = 'tax_US/type' LIMIT 1) \"Type\", (SELECT account.\"guid\" FROM accounts account WHERE account.account_type = 'ROOT' LIMIT 1) \"EmptyParentId\"; ";

    public const string GnuCashSelectLines = " SELECT tx_guid \"TransactionId\", account_guid \"AccountId\", (CAST(value_num AS REAL) / value_denom) \"Balance\", memo \"Description\", (CASE WHEN reconcile_state = 'y' THEN reconcile_date END) \"Reconciled\" FROM splits; ";

    public const string GnuCashSelectTransactions = " SELECT \"transaction\".\"guid\" \"Id\", \"transaction\".post_date \"Posted\", COALESCE(NULLIF(\"transaction\".num, ''), 0) \"Number\", \"transaction\".\"description\" \"Name\", MIN(CASE WHEN slot.\"name\" = 'notes' THEN slot.string_val END) \"Memo\" FROM transactions \"transaction\" LEFT JOIN slots slot ON \"transaction\".\"guid\" = slot.obj_guid GROUP BY \"transaction\".\"guid\"; ";

    public const string InsertAccount = " INSERT INTO \"main\".\"Account\" ( \"Id\", \"ParentId\", \"Number\", \"Name\", \"Type\", \"Placeholder\", \"Description\", \"Memo\", \"Color\", \"TaxType\", \"Inactive\", \"CashFlow\" ) VALUES ( @id, @parentId, @number, @name, @type, @placeholder, @description, @memo, @color, @taxType, @inactive, @cashFlow ); ";

    public const string InsertDividend = " INSERT INTO \"main\".\"Dividend\" ( \"SecurityId\", \"Timestamp\", \"Paid\", \"Value\" ) VALUES ( @securityId, @timestamp, @paid, @value ); ";

    public const string InsertLine = " INSERT INTO \"main\".\"Line\" ( \"TransactionId\", \"AccountId\", \"Balance\", \"Description\", \"Reconciled\" ) VALUES ( @transactionId, @accountId, @balance, @description, @reconciled ); ";

    public const string InsertPrice = " INSERT INTO \"main\".\"Price\" ( \"SecurityId\", \"Timestamp\", \"Close\", \"AdjustedClose\" ) VALUES ( @securityId, @timestamp, @close, @adjustedClose ); ";

    public const string InsertSecurity = " INSERT INTO \"main\".\"Security\" ( \"Id\", \"Symbol\", \"Name\", \"Color\" ) VALUES ( @id, @symbol, @name, @color ); ";

    public const string InsertTrade = " INSERT INTO \"main\".\"Trade\" ( \"Id\", \"SecurityId\", \"Posted\", \"Type\", \"Quantity\", \"Cost\", \"Commission\" ) VALUES ( @id, @securityId, @posted, @type, @quantity, @cost, @commission ); ";

    public const string InsertTransaction = " INSERT INTO \"main\".\"Transaction\" ( \"Id\", \"Posted\", \"Number\", \"Name\", \"Memo\" ) VALUES ( @id, @posted, @number, @name, @memo ); ";

    public const string SelectAccounts = " SELECT \"Id\", COALESCE(\"ParentId\", '00000000-0000-0000-0000-000000000000'), COALESCE(\"Number\", 0), \"Name\", \"Type\", \"Placeholder\", \"Description\", \"Memo\", \"Color\", \"TaxType\", \"Inactive\", \"CashFlow\" FROM \"main\".\"Account\"; ";

    public const string SelectCompany = " SELECT \"Name\", \"NextAccountNumber\", \"NextTransactionNumber\", \"Type\", \"Color\", \"EquityAccount\", \"OtherEquityAccount\", \"FiscalYearStarted\", \"FiscalYearPosted\", \"ReportingPeriod\", \"CustomStarted\", \"CustomPosted\" FROM \"main\".\"Company\" LIMIT 1; ";

    public const string SelectDividends = " SELECT \"SecurityId\", \"Timestamp\", \"Paid\", \"Value\" FROM \"main\".\"Dividend\"; ";

    public const string SelectLines = " SELECT \"TransactionId\", \"AccountId\", \"Balance\", \"Description\", \"Reconciled\" FROM \"main\".\"Line\"; ";

    public const string SelectPortfolio = " SELECT \"Name\", \"Color\" FROM \"main\".\"Portfolio\" LIMIT 1; ";

    public const string SelectPrices = " SELECT \"SecurityId\", \"Timestamp\", \"Close\", \"AdjustedClose\" FROM \"main\".\"Price\"; ";

    public const string SelectSecurities = " SELECT \"Id\", \"Symbol\", \"Name\", \"Color\" FROM \"main\".\"Security\"; ";

    public const string SelectTrades = " SELECT \"Id\", \"SecurityId\", \"Posted\", \"Type\", \"Quantity\", \"Cost\", \"Commission\" FROM \"main\".\"Trade\"; ";

    public const string SelectTransactions = " SELECT \"Id\", \"Posted\", COALESCE(\"Number\", 0), \"Name\", \"Memo\" FROM \"main\".\"Transaction\"; ";
}
