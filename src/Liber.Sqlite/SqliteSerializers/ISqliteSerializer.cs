// ISqliteSerializer.cs
// Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
// Licensed under the MIT License.

using System.Threading.Tasks;

namespace Liber.Sqlite.SqliteSerializers;

public interface ISqliteSerializer<T>
{
    Task<T> DeserializeAsync(string path, string password);
}
