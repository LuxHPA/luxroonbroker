// SPDX-FileCopyrightText: 2026 Arthur Soares
// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later AND MIT

using LuxHPA.RoonBroker.Api;
using System.Collections;

namespace LuxHPA.RoonBroker.Protocol;

/// <summary>
/// An argument of a method call
/// </summary>
/// <param name="Encoding">The property encoding of the argument</param>
/// <param name="Value">The value</param>
/// <param name="TypeName">The type of the argument in the signature, which names the elements of a list</param>
internal sealed record ArgumentValue(PropertyType Encoding, object? Value, string TypeName);

/// <summary>
/// Converts catalog types at the boundary; the graph itself keeps references, and the proxies are created on reading
/// </summary>
internal static class ValueCodec
{
    #region Constants

    /// <summary>
    /// The prefix of the name of a list type in a signature
    /// </summary>
    private const string ListPrefix = "System.Collections.Generic.IList<";

    #endregion

    #region Internal methods

    /// <summary>
    /// Converts a decoded value to a catalog type
    /// </summary>
    /// <param name="session">The session the referenced objects belong to</param>
    /// <param name="type">The catalog type: an enum, bytes, a date, a read-only list, a catalog object or a scalar</param>
    /// <param name="value">The decoded value</param>
    /// <returns>The converted value, null for a null value</returns>
    /// <exception cref="InvalidDataException">The value does not match the type</exception>
    internal static object? ConvertValue(RoonSession? session, Type type, object? value)
    {
        if (value == null)
            return null;
        type = Nullable.GetUnderlyingType(type) ?? type;
        if (type.IsEnum)
            return Enum.ToObject(type, value);
        if (type == typeof(byte[]))
            return ((byte[])value).ToArray();
        if (type == typeof(NullDate))
            return NullDate.Decode((byte[])value);
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReadOnlyList<>))
        {
            Type element = type.GetGenericArguments()[0];
            object?[] items;
            if (value is ObjectReference reference)
                items = (object?[])session!.GetState(reference.Id).Value.Fields["$items"]!;
            else if (value is ObjectValue inline)
                items = (object?[])inline.Fields["$items"]!;
            else if (value is byte[] body)
            {
                // A list member the Core declares length-prefixed, as IList<string> members of its objects, arrives
                // as its contents: the count, then one value per element in the encoding of the element type
                items = session!.DecodeList(body, ListElementEncoding(element));
            }
            else
                items = (object?[])value;
            Array output = Array.CreateInstance(element, items.Length);
            for (int i = 0; i < items.Length; i++)
                output.SetValue(ConvertValue(session, element, items[i]), i);
            return output;
        }
        if (typeof(RoonObject).IsAssignableFrom(type))
            return CatalogFactory.Create(type, session!, value);
        if (!type.IsInstanceOfType(value))
            throw new InvalidDataException("Decoded value does not match the catalog type");
        return value;
    }

    /// <summary>
    /// Encodes the arguments of a call, one after the other
    /// </summary>
    /// <param name="session">The session that defines the outbound types</param>
    /// <param name="arguments">The arguments</param>
    /// <param name="cancellationToken">Cancels the definition of outbound types</param>
    /// <returns>The encoded arguments</returns>
    internal static async Task<byte[]> ArgumentsAsync(RoonSession session, ArgumentValue[] arguments, CancellationToken cancellationToken)
    {
        WireWriter writer = new WireWriter();
        foreach (ArgumentValue argument in arguments)
            writer.Bytes(await EncodeAsync(session, argument.Encoding, argument.Value, argument.TypeName, cancellationToken));
        return writer.ToArray();
    }

    /// <summary>
    /// Encodes one value of a property encoding
    /// </summary>
    /// <param name="session">The session that defines the outbound types</param>
    /// <param name="type">The encoding</param>
    /// <param name="value">The value</param>
    /// <param name="typeName">The type of the value in the signature</param>
    /// <param name="cancellationToken">Cancels the definition of outbound types</param>
    /// <returns>The encoded value</returns>
    /// <exception cref="ArgumentException">The value does not fit the encoding</exception>
    internal static async Task<byte[]> EncodeAsync(RoonSession session, PropertyType type, object? value, string typeName, CancellationToken cancellationToken)
    {
        WireWriter writer = new WireWriter();
        if (type >= PropertyType.NullableInt && type <= PropertyType.NullableEnum)
        {
            if (type == PropertyType.NullableBool)
            {
                if (value == null)
                    writer.Byte(2);
                else if ((bool)value)
                    writer.Byte(1);
                else
                    writer.Byte(0);
                return writer.ToArray();
            }
            if (type == PropertyType.NullableSooid)
                return writer.ByteArray((byte[]?)value).ToArray();
            writer.Boolean(value != null);
            if (value != null)
                writer.Bytes(await EncodeAsync(session, type - 10, value, typeName.TrimEnd('?'), cancellationToken));
            return writer.ToArray();
        }
        switch (type)
        {
            case PropertyType.Int:
            case PropertyType.Enum: writer.Int32(System.Convert.ToInt32(value)); break;
            case PropertyType.Long: writer.Int64((long)value!); break;
            case PropertyType.Bool: writer.Boolean((bool)value!); break;
            case PropertyType.Guid: writer.Guid((Guid)value!); break;
            case PropertyType.Sooid:
            case PropertyType.ByteArray: writer.ByteArray((byte[]?)value); break;
            case PropertyType.Double: writer.Double((double)value!); break;
            case PropertyType.Float: writer.Single((float)value!); break;
            case PropertyType.Char: writer.Int32((char)value!); break;
            case PropertyType.DateTime: writer.Int64(((DateTime)value!).ToBinary()); break;
            case PropertyType.String: writer.String((string?)value); break;
            case PropertyType.Message:
                writer.Int32(((byte[]?)value)?.Length ?? 0);
                if (value is byte[] message)
                    writer.Bytes(message);
                break;
            case PropertyType.LengthPrefixed:
                if (value is not IEnumerable collection || value is string)
                    throw new ArgumentException("A length-prefixed collection is required");
                int open = typeName.IndexOf('<');
                string element = typeName.Substring(open + 1, typeName.Length - open - 2);
                // A list of lists nests length-prefixed elements
                PropertyType elementEncoding = element.StartsWith(ListPrefix, StringComparison.Ordinal)
                    ? PropertyType.LengthPrefixed
                    : ObjectGraph.ElementEncoding(element);
                byte[] list = await EncodeElementsAsync(session, collection, elementEncoding, element, cancellationToken);
                writer.Int32(list.Length).Bytes(list);
                break;
            case PropertyType.Object:
                writer.Bytes(await EncodeObjectAsync(session, value, typeName, cancellationToken));
                break;
            default: throw new ArgumentException("Unsupported argument encoding");
        }
        return writer.ToArray();
    }

    /// <summary>
    /// The ids of the objects a decoded value references, through its inline values and lists
    /// </summary>
    /// <param name="value">The decoded value</param>
    /// <returns>The referenced ids, with repetitions</returns>
    internal static IEnumerable<ulong> References(object? value)
    {
        if (value is ObjectReference reference)
            yield return reference.Id;
        else if (value is ObjectValue inline)
        {
            foreach (object? field in inline.Fields.Values)
            {
                foreach (ulong id in References(field))
                    yield return id;
            }
        }
        else if (value is object?[] items)
        {
            foreach (object? item in items)
            {
                foreach (ulong id in References(item))
                    yield return id;
            }
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Encodes an object argument: null, a catalog value by value, an object of the session by reference, or a typed
    /// list by value as a DataList
    /// </summary>
    /// <param name="session">The session that defines the outbound types</param>
    /// <param name="value">The value</param>
    /// <param name="typeName">The type of the value in the signature</param>
    /// <param name="cancellationToken">Cancels the definition of outbound types</param>
    /// <returns>The encoded value</returns>
    /// <exception cref="ArgumentException">The value has no object form, or belongs to another session</exception>
    private static async Task<byte[]> EncodeObjectAsync(RoonSession session, object? value, string typeName, CancellationToken cancellationToken)
    {
        WireWriter writer = new WireWriter();
        if (value == null)
            return writer.UInt64(0).ToArray();
        if (value is RoonStruct structure && structure.Reference == null)
        {
            uint id = await session.DefineTypeAsync(structure.WireName, structure.Schema, cancellationToken);
            WireWriter fields = new WireWriter();
            for (int i = 0; i < structure.Schema.Length; i++)
            {
                TypeMember member = structure.Schema[i];
                string name = member.Name.Substring(member.Name.LastIndexOf("::", StringComparison.Ordinal) + 2);
                // A member set to null is left out like an unset one, so the Core keeps its default
                if (!structure.Values.TryGetValue(name, out object? field) || field == null)
                    continue;
                // A list member is written length-prefixed, counted, then one value per element
                PropertyType encoding = structure.MemberTypes[i].StartsWith(ListPrefix, StringComparison.Ordinal)
                    ? PropertyType.LengthPrefixed
                    : member.Type;
                fields.Int32(i + 1).Bytes(await EncodeAsync(session, encoding, field, structure.MemberTypes[i], cancellationToken));
            }
            byte[] data = fields.Int32(0).ToArray();
            return writer.UInt64(1).UInt32(id).Int32(data.Length).Bytes(data).ToArray();
        }
        if (value is RoonObject proxy && proxy.Reference != null)
        {
            if (!ReferenceEquals(proxy.Session, session))
                throw new ArgumentException("An object cannot cross remoting sessions");
            session.GetState(proxy.Reference.Id);
            return writer.UInt64(proxy.Reference.Id).ToArray();
        }
        if (value is IEnumerable list && value is not string && value is not byte[])
        {
            int open = typeName.IndexOf('<');
            string element = typeName.Substring(open + 1, typeName.Length - open - 2);
            uint id = await session.DefineTypeAsync("Sooloos.Broker.Api.DataList<" + element + ">", [], cancellationToken);
            byte[] data = await EncodeElementsAsync(session, list, ObjectGraph.ElementEncoding(element), element, cancellationToken);
            return writer.UInt64(1).UInt32(id).Int32(data.Length).Bytes(data).ToArray();
        }
        throw new ArgumentException("An object reference, catalog value or typed list is required");
    }

    /// <summary>
    /// Encodes the elements of a list: the count, then one value per element
    /// </summary>
    /// <param name="session">The session that defines the outbound types</param>
    /// <param name="collection">The elements</param>
    /// <param name="encoding">The encoding of the elements</param>
    /// <param name="element">The type of the elements in the signature</param>
    /// <param name="cancellationToken">Cancels the definition of outbound types</param>
    /// <returns>The encoded elements</returns>
    private static async Task<byte[]> EncodeElementsAsync(RoonSession session, IEnumerable collection, PropertyType encoding, string element,
        CancellationToken cancellationToken)
    {
        object?[] items = collection.Cast<object?>().ToArray();
        WireWriter body = new WireWriter().Int32(items.Length);
        foreach (object? item in items)
            body.Bytes(await EncodeAsync(session, encoding, item, element, cancellationToken));
        return body.ToArray();
    }

    /// <summary>
    /// The encoding of the elements of a list member that arrives length-prefixed, by the .NET type of the elements
    /// </summary>
    /// <param name="element">The element type of the catalog list</param>
    /// <returns>The encoding</returns>
    /// <exception cref="InvalidDataException">The element type has no list encoding</exception>
    private static PropertyType ListElementEncoding(Type element)
    {
        if (element == typeof(string))
            return PropertyType.String;
        if (element == typeof(int) || element.IsEnum)
            return PropertyType.Int;
        if (element == typeof(long))
            return PropertyType.Long;
        if (element == typeof(bool))
            return PropertyType.Bool;
        if (element == typeof(double))
            return PropertyType.Double;
        if (element == typeof(byte[]))
            return PropertyType.ByteArray;
        if (typeof(RoonObject).IsAssignableFrom(element))
            return PropertyType.Object;
        throw new InvalidDataException("Unsupported list element type");
    }

    #endregion
}
