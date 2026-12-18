// SPDX-FileCopyrightText: 2026 Arthur Soares
// SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
// SPDX-License-Identifier: GPL-3.0-or-later AND MIT

using System.Collections.ObjectModel;

namespace LuxHPA.RoonBroker.Protocol;

/// <summary>
/// The 25 property encodings advertised in a remote DEFTYPE frame; each nullable encoding is its plain encoding plus 10
/// </summary>
internal enum PropertyType
{
    Int, Long, Bool, Guid, Sooid, Double, Float, Char, DateTime, Enum,
    NullableInt, NullableLong, NullableBool, NullableGuid, NullableSooid,
    NullableDouble, NullableFloat, NullableChar, NullableDateTime, NullableEnum,
    String, ByteArray, Message, Object, LengthPrefixed,
}

/// <summary>
/// A member of a remote type
/// </summary>
/// <param name="Name">The full name of the member, as <c>type Declaring::Member</c></param>
/// <param name="Type">Its property encoding</param>
internal sealed record TypeMember(string Name, PropertyType Type);

/// <summary>
/// A remote type, as a DEFTYPE frame defines it
/// </summary>
/// <param name="Id">The id of the type in its direction of travel</param>
/// <param name="Name">The full name of the type</param>
/// <param name="Members">The members, in the order of their indexes</param>
internal sealed record TypeDefinition(uint Id, string Name, TypeMember[] Members);

/// <summary>
/// A reference to a remote object of the session
/// </summary>
/// <param name="Id">The id of the object</param>
internal sealed record ObjectReference(ulong Id);

/// <summary>
/// The decoded state of an object or of an inline value
/// </summary>
/// <param name="TypeName">The full name of its type</param>
/// <param name="Fields">The members by full name; lists, dictionaries and queries keep <c>$count</c>, <c>$items</c> and <c>$entries</c></param>
internal sealed record ObjectValue(string TypeName, IReadOnlyDictionary<string, object?> Fields);

/// <summary>
/// A remote object the Core declared or pushed
/// </summary>
/// <param name="Id">The id of the object</param>
/// <param name="TypeId">The id of its remote type</param>
/// <param name="Value">Its state</param>
/// <param name="IsLoaded">Whether its state has arrived</param>
internal sealed record ObjectState(ulong Id, uint TypeId, ObjectValue Value, bool IsLoaded);

/// <summary>
/// A page of a virtual query
/// </summary>
/// <param name="Query">The id of the query</param>
/// <param name="Page">The number of the page</param>
internal sealed record PageKey(ulong Query, int Page);

/// <summary>
/// An inline value whose type definition has not arrived yet
/// </summary>
internal sealed class RemoteTypeNotDefinedException : IOException
{
    /// <summary>
    /// Creates the exception
    /// </summary>
    internal RemoteTypeNotDefinedException() : base("The inline value type has not arrived") { }
}

/// <summary>
/// Decodes pushed state, keeping unknown fields and failing on malformed values.
/// All access is serialized by the owning session.
/// </summary>
internal sealed partial class ObjectGraph
{
    #region Internal methods

    /// <summary>
    /// Applies a pushed frame: a type, an event, an event occurrence or the state of an object
    /// </summary>
    /// <param name="frame">A frame of a change batch</param>
    /// <exception cref="InvalidDataException">The frame is malformed or contradicts the known state</exception>
    internal void Ingest(Frame frame)
    {
        WireReader reader = new WireReader(frame.Body);
        switch (frame.Command)
        {
            case 2:
                this.IngestEvent(ref reader);
                break;
            case 3:
            case 4:
            case 5:
                this.IngestObject(frame.Command, ref reader);
                break;
            case 7:
                this.IngestType(ref reader);
                break;
            case 8:
                uint id = reader.UInt32();
                this.Events[id] = reader.String() ?? throw new InvalidDataException("Missing remote event name");
                reader.Finish();
                break;
        }
    }

    /// <summary>
    /// Reads the members of a value of a remote type; the members it omits keep their defaults
    /// </summary>
    /// <param name="reader">The reader, positioned on the value</param>
    /// <param name="definition">The type of the value</param>
    /// <returns>The decoded value</returns>
    /// <exception cref="InvalidDataException">The value is malformed</exception>
    internal ObjectValue ReadFields(ref WireReader reader, TypeDefinition definition)
    {
        Dictionary<string, object?> fields = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (TypeMember member in definition.Members)
            fields[member.Name] = DefaultValue(member.Type);
        string name = definition.Name;
        if (name.Contains(".DataList<", StringComparison.Ordinal))
            this.ReadDataList(ref reader, name, fields);
        else if (name.Contains(".DataDictionary<", StringComparison.Ordinal))
            this.ReadDataDictionary(ref reader, name, fields);
        else if (name.Contains(".Query<", StringComparison.Ordinal))
            this.ReadQuery(ref reader, fields);
        else
            this.ReadMembers(ref reader, definition, fields);
        return new ObjectValue(name, new ReadOnlyDictionary<string, object?>(fields));
    }

    /// <summary>
    /// Reads one value of a property encoding
    /// </summary>
    /// <param name="reader">The reader, positioned on the value</param>
    /// <param name="type">The encoding</param>
    /// <returns>The value: a scalar, a string, bytes, an <see cref="ObjectReference"/> or an inline <see cref="ObjectValue"/></returns>
    /// <exception cref="InvalidDataException">The value is malformed</exception>
    /// <exception cref="RemoteTypeNotDefinedException">An inline value has a type not defined yet</exception>
    internal object? ReadValue(ref WireReader reader, PropertyType type)
    {
        if (type >= PropertyType.NullableInt && type <= PropertyType.NullableEnum)
        {
            if (type == PropertyType.NullableSooid)
                return reader.ByteArray();
            if (type == PropertyType.NullableBool)
            {
                byte marker = reader.Byte();
                return marker switch { 0 => false, 1 => true, 2 => null, _ => throw new InvalidDataException("Invalid nullable boolean") };
            }
            if (!reader.Boolean())
                return null;
            return this.ReadValue(ref reader, type - 10);
        }
        switch (type)
        {
            case PropertyType.Int:
            case PropertyType.Enum: return reader.Int32();
            case PropertyType.Long: return reader.Int64();
            case PropertyType.Bool: return reader.Boolean();
            case PropertyType.Guid: return reader.Guid();
            case PropertyType.Sooid:
            case PropertyType.ByteArray: return reader.ByteArray();
            case PropertyType.Double: return reader.Double();
            case PropertyType.Float: return reader.Single();
            case PropertyType.Char:
                uint character = reader.UInt32();
                if (character > char.MaxValue)
                    throw new InvalidDataException("Invalid UTF-16 character");
                return (char)character;
            case PropertyType.DateTime: return DateTime.FromBinary(reader.Int64());
            case PropertyType.String: return reader.String();
            case PropertyType.Message:
                int messageLength = reader.Int32();
                if (messageLength == 0)
                    return null;
                return reader.Bytes(messageLength).ToArray();
            case PropertyType.LengthPrefixed: return reader.Bytes(reader.Int32()).ToArray();
            case PropertyType.Object:
                ulong marker = reader.UInt64();
                if (marker == 0)
                    return null;
                if (marker != 1)
                    return new ObjectReference(marker);
                uint typeId = reader.UInt32();
                WireReader nested = new WireReader(reader.Bytes(reader.Int32()));
                if (!this.Types.TryGetValue(typeId, out TypeDefinition? definition))
                    throw new RemoteTypeNotDefinedException();
                ObjectValue value = this.ReadFields(ref nested, definition);
                nested.Finish();
                return value;
            default: throw new InvalidDataException("Unknown remote property encoding");
        }
    }

    /// <summary>
    /// The encoding of the elements of a list or dictionary, by the name of their type
    /// </summary>
    /// <param name="name">The name of the element type</param>
    /// <returns>The encoding; an object for a type that is neither a scalar nor a catalog enum</returns>
    internal static PropertyType ElementEncoding(string name) => name switch
    {
        "int" => PropertyType.Int,
        "long" => PropertyType.Long,
        "bool" => PropertyType.Bool,
        "string" => PropertyType.String,
        "double" => PropertyType.Double,
        "float" => PropertyType.Float,
        "char" => PropertyType.Char,
        "System.Guid" => PropertyType.Guid,
        "System.DateTime" => PropertyType.DateTime,
        "System.Sooid" => PropertyType.Sooid,
        _ => EnumNames.Contains(name) ? PropertyType.Enum : PropertyType.Object,
    };

    #endregion

    #region Private methods

    /// <summary>
    /// Applies a DEFTYPE frame; a type id keeps its first definition
    /// </summary>
    /// <param name="reader">The reader of the body of the frame</param>
    private void IngestType(ref WireReader reader)
    {
        uint id = reader.UInt32();
        string name = reader.String() ?? throw new InvalidDataException("Missing remote type name");
        uint count = reader.UInt32();
        if (count > reader.Remaining / 2)
            throw new InvalidDataException("Invalid remote member count");
        TypeMember[] members = new TypeMember[count];
        for (int i = 0; i < members.Length; i++)
        {
            string memberName = reader.String() ?? throw new InvalidDataException("Missing remote member name");
            uint type = reader.UInt32();
            if (type > 24)
                throw new InvalidDataException("Unknown remote property encoding");
            members[i] = new TypeMember(memberName, (PropertyType)type);
        }
        reader.Finish();
        if (this.Types.TryGetValue(id, out TypeDefinition? existing)
            && (existing.Name != name || !existing.Members.SequenceEqual(members)))
            throw new InvalidDataException("Remote type id was redefined");
        this.Types[id] = new TypeDefinition(id, name, members);
    }

    /// <summary>
    /// Applies an event; only the Page event of a virtual query is kept, as the elements of the page
    /// </summary>
    /// <param name="reader">The reader of the body of the frame</param>
    private void IngestEvent(ref WireReader reader)
    {
        ulong target = reader.UInt64();
        if (!this.Events.TryGetValue(reader.UInt32(), out string? eventName))
            throw new InvalidDataException("Undefined remote event");
        if (!eventName.EndsWith("::Page", StringComparison.Ordinal))
            return;
        // VirtualQuery.Page(query, int page, IList<VirtualQueryElement>): the list is length-prefixed, then counted,
        // then one reference per element
        int page = reader.Int32();
        WireReader list = new WireReader(reader.Bytes(reader.Int32()));
        reader.Finish();
        int count = list.Int32();
        if (count < 0 || count > list.Remaining)
            throw new InvalidDataException("Invalid virtual query page");
        ulong[] elements = new ulong[count];
        for (int i = 0; i < count; i++)
            elements[i] = list.UInt64();
        list.Finish();
        this.Pages[new PageKey(target, page)] = elements;
    }

    /// <summary>
    /// Applies the declaration (command 4) or the complete state (commands 3 and 5) of an object
    /// </summary>
    /// <param name="command">The command of the frame</param>
    /// <param name="reader">The reader of the body of the frame</param>
    private void IngestObject(int command, ref WireReader reader)
    {
        ulong objectId = reader.UInt64();
        uint typeId = reader.UInt32();
        if (objectId < 2 || !this.Types.TryGetValue(typeId, out TypeDefinition? definition))
            throw new InvalidDataException("Invalid object or undefined remote type");
        if (this.Objects.TryGetValue(objectId, out ObjectState? previous) && previous.TypeId != typeId)
            throw new InvalidDataException("Remote object changed type");
        if (command == 4)
        {
            reader.Finish();
            this.Objects.TryAdd(objectId, new ObjectState(objectId, typeId,
                new ObjectValue(definition.Name, ReadOnlyDictionary<string, object?>.Empty), false));
            return;
        }
        ObjectValue decoded = this.ReadFields(ref reader, definition);
        reader.Finish();
        // UPDATEOBJ carries the complete state too: an omitted scalar field has its .NET default
        this.Objects[objectId] = new ObjectState(objectId, typeId, decoded, true);
    }

    /// <summary>
    /// Reads the elements of a DataList into <c>$count</c> and <c>$items</c>
    /// </summary>
    /// <param name="reader">The reader, positioned on the value</param>
    /// <param name="name">The name of the type, <c>DataList&lt;element&gt;</c></param>
    /// <param name="fields">The fields of the value</param>
    private void ReadDataList(ref WireReader reader, string name, Dictionary<string, object?> fields)
    {
        int open = name.IndexOf('<');
        PropertyType encoding = ElementEncoding(name.Substring(open + 1, name.Length - open - 2));
        int count = reader.Int32();
        if (count < 0 || count > reader.Remaining)
            throw new InvalidDataException("Invalid DataList count");
        object?[] items = new object?[count];
        for (int i = 0; i < count; i++)
            items[i] = this.ReadValue(ref reader, encoding);
        fields["$count"] = count;
        fields["$items"] = items;
    }

    /// <summary>
    /// Reads the entries of a DataDictionary into <c>$count</c> and <c>$entries</c>, key and value in turn
    /// </summary>
    /// <param name="reader">The reader, positioned on the value</param>
    /// <param name="name">The name of the type, <c>DataDictionary&lt;key, value&gt;</c></param>
    /// <param name="fields">The fields of the value</param>
    private void ReadDataDictionary(ref WireReader reader, string name, Dictionary<string, object?> fields)
    {
        int open = name.IndexOf('<');
        string[] arguments = name.Substring(open + 1, name.Length - open - 2).Split(", ");
        if (arguments.Length != 2)
            throw new InvalidDataException("Unsupported dictionary type");
        int count = reader.Int32();
        if (count < 0 || count > reader.Remaining / 2)
            throw new InvalidDataException("Invalid DataDictionary count");
        object?[] entries = new object?[count * 2];
        for (int i = 0; i < entries.Length; i += 2)
        {
            entries[i] = this.ReadValue(ref reader, ElementEncoding(arguments[0]));
            entries[i + 1] = this.ReadValue(ref reader, ElementEncoding(arguments[1]));
        }
        fields["$count"] = count;
        fields["$entries"] = entries;
    }

    /// <summary>
    /// Reads a query into <c>$count</c> and <c>$items</c>: its count as property 1, then one object per item
    /// </summary>
    /// <param name="reader">The reader, positioned on the value</param>
    /// <param name="fields">The fields of the value</param>
    private void ReadQuery(ref WireReader reader, Dictionary<string, object?> fields)
    {
        int count = 0;
        uint index;
        while ((index = reader.UInt32()) != 0)
        {
            if (index != 1)
                throw new InvalidDataException("Unknown query property index");
            count = reader.Int32();
        }
        if (count < 0 || count > reader.Remaining)
            throw new InvalidDataException("Invalid query count");
        object?[] items = new object?[count];
        for (int i = 0; i < count; i++)
            items[i] = this.ReadValue(ref reader, PropertyType.Object);
        fields["$count"] = count;
        fields["$items"] = items;
    }

    /// <summary>
    /// Reads the members a value sets, each as its index then its value, up to the index 0
    /// </summary>
    /// <param name="reader">The reader, positioned on the value</param>
    /// <param name="definition">The type of the value</param>
    /// <param name="fields">The fields of the value</param>
    private void ReadMembers(ref WireReader reader, TypeDefinition definition, Dictionary<string, object?> fields)
    {
        bool partialList = definition.Name.StartsWith("Sooloos.Broker.Api.PartialList<", StringComparison.Ordinal);
        uint index;
        while ((index = reader.UInt32()) != 0)
        {
            if (index > definition.Members.Length)
                throw new InvalidDataException("Unknown remote member index");
            TypeMember member = definition.Members[index - 1];
            object? value = this.ReadValue(ref reader, member.Type);
            // The items of a PartialList, the page of a list of a streaming service, are length-prefixed, counted,
            // then one object value per item; they are kept as items so that the objects they reach are retained
            // with the list. The other length-prefixed members stay as their bytes.
            if (partialList && value is byte[] bytes && member.Type == PropertyType.LengthPrefixed
                && member.Name.EndsWith("::Items", StringComparison.Ordinal))
            {
                WireReader list = new WireReader(bytes);
                int count = list.Int32();
                if (count < 0 || count > list.Remaining)
                    throw new InvalidDataException("Invalid PartialList items");
                object?[] items = new object?[count];
                for (int i = 0; i < count; i++)
                    items[i] = this.ReadValue(ref list, PropertyType.Object);
                list.Finish();
                value = items;
            }
            fields[member.Name] = value;
        }
    }

    /// <summary>
    /// The value of a member its value omits: the .NET default of a scalar, null otherwise
    /// </summary>
    /// <param name="type">The encoding of the member</param>
    /// <returns>The default value</returns>
    private static object? DefaultValue(PropertyType type)
    {
        switch (type)
        {
            case PropertyType.Int:
            case PropertyType.Enum:
                return 0;
            case PropertyType.Long:
                return 0L;
            case PropertyType.Bool:
                return false;
            case PropertyType.Guid:
                return Guid.Empty;
            case PropertyType.Sooid:
                return Array.Empty<byte>();
            case PropertyType.Double:
                return 0d;
            case PropertyType.Float:
                return 0f;
            case PropertyType.Char:
                return '\0';
            case PropertyType.DateTime:
                return default(DateTime);
            default:
                return null;
        }
    }

    #endregion

    #region Properties

    /// <summary>
    /// The remote types, by id
    /// </summary>
    internal Dictionary<uint, TypeDefinition> Types { get; } = new Dictionary<uint, TypeDefinition>();

    /// <summary>
    /// The full names of the remote events, by id
    /// </summary>
    internal Dictionary<uint, string> Events { get; } = new Dictionary<uint, string>();

    /// <summary>
    /// The remote objects, by id
    /// </summary>
    internal Dictionary<ulong, ObjectState> Objects { get; } = new Dictionary<ulong, ObjectState>();

    /// <summary>
    /// The element ids of each page a virtual query announced
    /// </summary>
    internal Dictionary<PageKey, ulong[]> Pages { get; } = new Dictionary<PageKey, ulong[]>();

    #endregion
}
