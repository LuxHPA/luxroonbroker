// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Text.Json;
using System.Text.Json.Nodes;

namespace LuxHPA.RoonBroker.Raat;

/// <summary>
/// Reads the fields of the requests of the Core
/// </summary>
internal static class JsonFields
{
    #region Internal methods

    /// <summary>
    /// Reads a text field
    /// </summary>
    /// <param name="fields">The request</param>
    /// <param name="name">The name of the field</param>
    /// <returns>The text, null when the field is missing or is not a text</returns>
    internal static string? Text(this JsonObject fields, string name) =>
        fields[name] is JsonValue value && value.GetValueKind() == JsonValueKind.String ? value.GetValue<string>() : null;

    #endregion
}
