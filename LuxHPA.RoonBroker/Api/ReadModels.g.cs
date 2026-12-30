// Generated once from catalog.authoritative.json and installed Roon API property metadata.
// Only read models are exposed here; remote mutation methods are not generated.
#nullable enable
using LuxHPA.RoonBroker.Protocol;
namespace LuxHPA.RoonBroker.Api;

/// <summary>
/// Album values from the internal broker API.
/// </summary>
public sealed partial class Album : RoonObject
{
    internal Album(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Album";

    /// <summary>AlbumId as supplied by the Core; null before the property is populated.</summary>
    public long? AlbumId => this.Read<long?>("AlbumId");
    /// <summary>Title as supplied by the Core; null before the property is populated.</summary>
    public string? Title => this.Read<string?>("Title");
    /// <summary>PerformedBy as supplied by the Core; null before the property is populated.</summary>
    public string? PerformedBy => this.Read<string?>("PerformedBy");
    /// <summary>Image as supplied by the Core; null before the property is populated.</summary>
    public Image? Image => this.Read<Image?>("Image");
    /// <summary>Genres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? Genres => this.Read<IReadOnlyList<string>?>("Genres");
    /// <summary>Labels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? Labels => this.Read<IReadOnlyList<string>?>("Labels");
    /// <summary>MainPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? MainPerformers => this.Read<IReadOnlyList<PerformerLite>?>("MainPerformers");
    /// <summary>Tracks as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Track>? Tracks => this.Read<IReadOnlyList<Track>?>("Tracks");
    /// <summary>IsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsAvailable => this.Read<bool?>("IsAvailable");
    /// <summary>Images as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Image>? Images => this.Read<IReadOnlyList<Image>?>("Images");
}

/// <summary>
/// AlbumFormat values from the internal broker API.
/// </summary>
public sealed partial class AlbumFormat : RoonObject
{
    internal AlbumFormat(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.AlbumFormat";

    /// <summary>IsMixed as supplied by the Core; null before the property is populated.</summary>
    public bool? IsMixed => this.Read<bool?>("IsMixed");
    /// <summary>IsStreaming as supplied by the Core; null before the property is populated.</summary>
    public bool? IsStreaming => this.Read<bool?>("IsStreaming");
    /// <summary>Format as supplied by the Core; null before the property is populated.</summary>
    public FileFormat? Format => this.Read<FileFormat?>("Format");
    /// <summary>SampleRate as supplied by the Core; null before the property is populated.</summary>
    public int? SampleRate => this.Read<int?>("SampleRate");
    /// <summary>BitsPerSample as supplied by the Core; null before the property is populated.</summary>
    public int? BitsPerSample => this.Read<int?>("BitsPerSample");
    /// <summary>Channels as supplied by the Core; null before the property is populated.</summary>
    public int? Channels => this.Read<int?>("Channels");
    /// <summary>FormatString as supplied by the Core; null before the property is populated.</summary>
    public string? FormatString => this.Read<string?>("FormatString");
}

/// <summary>
/// AlbumLite values from the internal broker API.
/// </summary>
public sealed partial class AlbumLite : RoonObject
{
    internal AlbumLite(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.AlbumLite";

    /// <summary>AlbumId as supplied by the Core; null before the property is populated.</summary>
    public long? AlbumId => this.Read<long?>("AlbumId");
    /// <summary>Title as supplied by the Core; null before the property is populated.</summary>
    public string? Title => this.Read<string?>("Title");
    /// <summary>PerformedBy as supplied by the Core; null before the property is populated.</summary>
    public string? PerformedBy => this.Read<string?>("PerformedBy");
    /// <summary>Image as supplied by the Core; null before the property is populated.</summary>
    public Image? Image => this.Read<Image?>("Image");
    /// <summary>Genres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? Genres => this.Read<IReadOnlyList<string>?>("Genres");
    /// <summary>Labels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? Labels => this.Read<IReadOnlyList<string>?>("Labels");
    /// <summary>MainPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? MainPerformers => this.Read<IReadOnlyList<PerformerLite>?>("MainPerformers");
    /// <summary>IsHidden as supplied by the Core; null before the property is populated.</summary>
    public bool? IsHidden => this.Read<bool?>("IsHidden");
    /// <summary>IsLive as supplied by the Core; null before the property is populated.</summary>
    public bool? IsLive => this.Read<bool?>("IsLive");
    /// <summary>Version as supplied by the Core; null before the property is populated.</summary>
    public string? Version => this.Read<string?>("Version");
    /// <summary>MediaCount as supplied by the Core; null before the property is populated.</summary>
    public int? MediaCount => this.Read<int?>("MediaCount");
    /// <summary>Source as supplied by the Core; null before the property is populated.</summary>
    public MediaSource? Source => this.Read<MediaSource?>("Source");
    /// <summary>Discs as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Disc>? Discs => this.Read<IReadOnlyList<Disc>?>("Discs");
    /// <summary>AlbumFormat as supplied by the Core; null before the property is populated.</summary>
    public AlbumFormat? AlbumFormat => this.Read<AlbumFormat?>("AlbumFormat");
    /// <summary>ReleaseDate as supplied by the Core; null before the property is populated.</summary>
    public NullDate? ReleaseDate => this.Read<NullDate?>("ReleaseDate");
    /// <summary>OriginalReleaseDate as supplied by the Core; null before the property is populated.</summary>
    public NullDate? OriginalReleaseDate => this.Read<NullDate?>("OriginalReleaseDate");
    /// <summary>ImportDate as supplied by the Core; null before the property is populated.</summary>
    public DateTime? ImportDate => this.Read<DateTime?>("ImportDate");
    /// <summary>LoudnessRange as supplied by the Core; null before the property is populated.</summary>
    public double? LoudnessRange => this.Read<double?>("LoudnessRange");
}

/// <summary>
/// AlbumLiteVersions values from the internal broker API.
/// </summary>
public sealed partial class AlbumLiteVersions : RoonObject
{
    internal AlbumLiteVersions(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.AlbumLiteVersions";

    /// <summary>Albums as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<AlbumLite>? Albums => this.Read<IReadOnlyList<AlbumLite>?>("Albums");
}

/// <summary>
/// AlbumQueryCriteria values from the internal broker API.
/// </summary>
public sealed partial class AlbumQueryCriteria : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public AlbumQueryCriteria() { }
    internal AlbumQueryCriteria(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.AlbumQueryCriteria";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.AlbumQueryOrdering Sooloos.Broker.Api.AlbumQueryCriteria::Ordering", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.AlbumQueryCriteria::UiLanguage", (PropertyType)20),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AlbumQueryCriteria::LanguagePreferences", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequiresMissingItems", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumType> Sooloos.Broker.Api.AlbumQueryCriteria::RequireTypes", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumType> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeTypes", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.ImageSize> Sooloos.Broker.Api.AlbumQueryCriteria::RequireMainImageSizes", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.ImageSize> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeMainImageSizes", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.Location> Sooloos.Broker.Api.AlbumQueryCriteria::RequireLocations", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.Location> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeLocations", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.AlbumQueryCriteria::TextFilter", (PropertyType)20),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite> Sooloos.Broker.Api.AlbumQueryCriteria::RequireTags", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeTags", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.AlbumQueryCriteria::LabelsMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AlbumQueryCriteria::RequireLabels", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeLabels", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.AlbumQueryCriteria::GenresMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AlbumQueryCriteria::RequireGenres", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeGenres", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite> Sooloos.Broker.Api.AlbumQueryCriteria::RequireGenreObjects", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeGenreObjects", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.AlbumQueryCriteria::MainPerformersMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::RequireMainPerformers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeMainPerformers", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.AlbumQueryCriteria::PerformersMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::RequirePerformers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludePerformers", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.AlbumQueryCriteria::ProductionMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::RequireProduction", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeProduction", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.AlbumQueryCriteria::ComposersMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::RequireComposers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeComposers", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.AlbumQueryCriteria::ConductorsMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::RequireConductors", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeConductors", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.AlbumQueryCriteria::RequireSampleRates", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeSampleRates", (PropertyType)23),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::MinLossyBitRate", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::MaxLossyBitRate", (PropertyType)10),
        new TypeMember("double? Sooloos.Broker.Api.AlbumQueryCriteria::MinLoudnessRange", (PropertyType)15),
        new TypeMember("double? Sooloos.Broker.Api.AlbumQueryCriteria::MaxLoudnessRange", (PropertyType)15),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.AlbumQueryCriteria::RequireBitsPerSample", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeBitsPerSample", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AlbumQueryCriteria::RequireChannelLayout", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeChannelLayout", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.FileFormat> Sooloos.Broker.Api.AlbumQueryCriteria::RequireFileFormats", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.FileFormat> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeFileFormats", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireMultipleFileFormats", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeMultipleFileFormats", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsFavorite", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsFavorite", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsBanned", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsBanned", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsBannedTrack", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsBannedTrack", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsAvailableTrack", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsAvailableTrack", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsPick", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsPick", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.AlbumQueryCriteria::RequireRatings", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeRatings", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsExportSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsExportSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsDownloadSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsDownloadSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsMQA", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsMQA", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHasMainImage", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeHasMainImage", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsIdentified", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsIdentified", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHasCorruptTracks", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeHasCorruptTracks", (PropertyType)2),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::MinImageCount", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::MaxImageCount", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::MinTrackCount", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::MaxTrackCount", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::MinMediaCount", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::MaxMediaCount", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::RequirePlayedInLastNDays", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::ExcludePlayedInLastNDays", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::RequireImportedInLastNDays", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeImportedInLastNDays", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::RequireInTheMostPlayedN", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeInTheMostPlayedN", (PropertyType)10),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsLive", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsLive", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsCompilation", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsCompilation", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireIsBootleg", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeIsBootleg", (PropertyType)2),
        new TypeMember("Sooloos.NullDate Sooloos.Broker.Api.AlbumQueryCriteria::MinDate", (PropertyType)23),
        new TypeMember("Sooloos.NullDate Sooloos.Broker.Api.AlbumQueryCriteria::MaxDate", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::InvertDateRange", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHasDate", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeHasDate", (PropertyType)2),
        new TypeMember("Sooloos.NullDate Sooloos.Broker.Api.AlbumQueryCriteria::MinImportDate", (PropertyType)23),
        new TypeMember("Sooloos.NullDate Sooloos.Broker.Api.AlbumQueryCriteria::MaxImportDate", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::InvertImportDateRange", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::IncludeHidden", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHidden", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireDuplicates", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHasGenres", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeHasGenres", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireContiguousTracks", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeContiguousTracks", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHasBackCover", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeHasBackCover", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHasAdditionalImages", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeHasAdditionalImages", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHasLinerNotes", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeHasLinerNotes", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::RequireHasPdf", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeHasPdf", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<long> Sooloos.Broker.Api.AlbumQueryCriteria::RequireDownloadedAlbumIds", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<long> Sooloos.Broker.Api.AlbumQueryCriteria::ExcludeDownloadedAlbumIds", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumLite> Sooloos.Broker.Api.AlbumQueryCriteria::SimilarToAlbums", (PropertyType)23),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.AlbumQueryOrdering", "string", "System.Collections.Generic.IList<string>", "bool", "System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumType>", "System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumType>", "System.Collections.Generic.IList<Sooloos.Broker.Api.ImageSize>", "System.Collections.Generic.IList<Sooloos.Broker.Api.ImageSize>", "System.Collections.Generic.IList<Sooloos.Broker.Api.Location>", "System.Collections.Generic.IList<Sooloos.Broker.Api.Location>", "string", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<int>", "System.Collections.Generic.IList<int>", "int?", "int?", "double?", "double?", "System.Collections.Generic.IList<int>", "System.Collections.Generic.IList<int>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<Sooloos.Broker.Api.FileFormat>", "System.Collections.Generic.IList<Sooloos.Broker.Api.FileFormat>", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "System.Collections.Generic.IList<int>", "System.Collections.Generic.IList<int>", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "int?", "int?", "int?", "int?", "int?", "int?", "int?", "int?", "int?", "int?", "int?", "int?", "bool", "bool", "bool", "bool", "bool", "bool", "Sooloos.NullDate", "Sooloos.NullDate", "bool", "bool", "bool", "Sooloos.NullDate", "Sooloos.NullDate", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "System.Collections.Generic.IList<long>", "System.Collections.Generic.IList<long>", "System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumLite>"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public AlbumQueryOrdering? Ordering { get => this.Read<AlbumQueryOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>UiLanguage as supplied by the Core; null before the property is populated.</summary>
    public string? UiLanguage { get => this.Read<string?>("UiLanguage"); init => this.Values["UiLanguage"] = value; }
    /// <summary>LanguagePreferences as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? LanguagePreferences { get => this.Read<IReadOnlyList<string>?>("LanguagePreferences"); init => this.Values["LanguagePreferences"] = value; }
    /// <summary>RequiresMissingItems as supplied by the Core; null before the property is populated.</summary>
    public bool? RequiresMissingItems { get => this.Read<bool?>("RequiresMissingItems"); init => this.Values["RequiresMissingItems"] = value; }
    /// <summary>RequireTypes as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<AlbumType>? RequireTypes { get => this.Read<IReadOnlyList<AlbumType>?>("RequireTypes"); init => this.Values["RequireTypes"] = value; }
    /// <summary>ExcludeTypes as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<AlbumType>? ExcludeTypes { get => this.Read<IReadOnlyList<AlbumType>?>("ExcludeTypes"); init => this.Values["ExcludeTypes"] = value; }
    /// <summary>RequireMainImageSizes as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<ImageSize>? RequireMainImageSizes { get => this.Read<IReadOnlyList<ImageSize>?>("RequireMainImageSizes"); init => this.Values["RequireMainImageSizes"] = value; }
    /// <summary>ExcludeMainImageSizes as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<ImageSize>? ExcludeMainImageSizes { get => this.Read<IReadOnlyList<ImageSize>?>("ExcludeMainImageSizes"); init => this.Values["ExcludeMainImageSizes"] = value; }
    /// <summary>RequireLocations as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? RequireLocations { get => this.Read<IReadOnlyList<RoonObject>?>("RequireLocations"); init => this.Values["RequireLocations"] = value; }
    /// <summary>ExcludeLocations as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? ExcludeLocations { get => this.Read<IReadOnlyList<RoonObject>?>("ExcludeLocations"); init => this.Values["ExcludeLocations"] = value; }
    /// <summary>TextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TextFilter { get => this.Read<string?>("TextFilter"); init => this.Values["TextFilter"] = value; }
    /// <summary>RequireTags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? RequireTags { get => this.Read<IReadOnlyList<RoonObject>?>("RequireTags"); init => this.Values["RequireTags"] = value; }
    /// <summary>ExcludeTags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? ExcludeTags { get => this.Read<IReadOnlyList<RoonObject>?>("ExcludeTags"); init => this.Values["ExcludeTags"] = value; }
    /// <summary>LabelsMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? LabelsMode { get => this.Read<CriteriaMode?>("LabelsMode"); init => this.Values["LabelsMode"] = value; }
    /// <summary>RequireLabels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireLabels { get => this.Read<IReadOnlyList<string>?>("RequireLabels"); init => this.Values["RequireLabels"] = value; }
    /// <summary>ExcludeLabels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeLabels { get => this.Read<IReadOnlyList<string>?>("ExcludeLabels"); init => this.Values["ExcludeLabels"] = value; }
    /// <summary>GenresMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? GenresMode { get => this.Read<CriteriaMode?>("GenresMode"); init => this.Values["GenresMode"] = value; }
    /// <summary>RequireGenres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireGenres { get => this.Read<IReadOnlyList<string>?>("RequireGenres"); init => this.Values["RequireGenres"] = value; }
    /// <summary>ExcludeGenres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeGenres { get => this.Read<IReadOnlyList<string>?>("ExcludeGenres"); init => this.Values["ExcludeGenres"] = value; }
    /// <summary>RequireGenreObjects as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<GenreLite>? RequireGenreObjects { get => this.Read<IReadOnlyList<GenreLite>?>("RequireGenreObjects"); init => this.Values["RequireGenreObjects"] = value; }
    /// <summary>ExcludeGenreObjects as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<GenreLite>? ExcludeGenreObjects { get => this.Read<IReadOnlyList<GenreLite>?>("ExcludeGenreObjects"); init => this.Values["ExcludeGenreObjects"] = value; }
    /// <summary>MainPerformersMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? MainPerformersMode { get => this.Read<CriteriaMode?>("MainPerformersMode"); init => this.Values["MainPerformersMode"] = value; }
    /// <summary>RequireMainPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireMainPerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireMainPerformers"); init => this.Values["RequireMainPerformers"] = value; }
    /// <summary>ExcludeMainPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeMainPerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeMainPerformers"); init => this.Values["ExcludeMainPerformers"] = value; }
    /// <summary>PerformersMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? PerformersMode { get => this.Read<CriteriaMode?>("PerformersMode"); init => this.Values["PerformersMode"] = value; }
    /// <summary>RequirePerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequirePerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("RequirePerformers"); init => this.Values["RequirePerformers"] = value; }
    /// <summary>ExcludePerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludePerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludePerformers"); init => this.Values["ExcludePerformers"] = value; }
    /// <summary>ProductionMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? ProductionMode { get => this.Read<CriteriaMode?>("ProductionMode"); init => this.Values["ProductionMode"] = value; }
    /// <summary>RequireProduction as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireProduction { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireProduction"); init => this.Values["RequireProduction"] = value; }
    /// <summary>ExcludeProduction as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeProduction { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeProduction"); init => this.Values["ExcludeProduction"] = value; }
    /// <summary>ComposersMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? ComposersMode { get => this.Read<CriteriaMode?>("ComposersMode"); init => this.Values["ComposersMode"] = value; }
    /// <summary>RequireComposers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireComposers { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireComposers"); init => this.Values["RequireComposers"] = value; }
    /// <summary>ExcludeComposers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeComposers { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeComposers"); init => this.Values["ExcludeComposers"] = value; }
    /// <summary>ConductorsMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? ConductorsMode { get => this.Read<CriteriaMode?>("ConductorsMode"); init => this.Values["ConductorsMode"] = value; }
    /// <summary>RequireConductors as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireConductors { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireConductors"); init => this.Values["RequireConductors"] = value; }
    /// <summary>ExcludeConductors as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeConductors { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeConductors"); init => this.Values["ExcludeConductors"] = value; }
    /// <summary>RequireSampleRates as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? RequireSampleRates { get => this.Read<IReadOnlyList<int>?>("RequireSampleRates"); init => this.Values["RequireSampleRates"] = value; }
    /// <summary>ExcludeSampleRates as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? ExcludeSampleRates { get => this.Read<IReadOnlyList<int>?>("ExcludeSampleRates"); init => this.Values["ExcludeSampleRates"] = value; }
    /// <summary>MinLossyBitRate as supplied by the Core; null before the property is populated.</summary>
    public int? MinLossyBitRate { get => this.Read<int?>("MinLossyBitRate"); init => this.Values["MinLossyBitRate"] = value; }
    /// <summary>MaxLossyBitRate as supplied by the Core; null before the property is populated.</summary>
    public int? MaxLossyBitRate { get => this.Read<int?>("MaxLossyBitRate"); init => this.Values["MaxLossyBitRate"] = value; }
    /// <summary>MinLoudnessRange as supplied by the Core; null before the property is populated.</summary>
    public double? MinLoudnessRange { get => this.Read<double?>("MinLoudnessRange"); init => this.Values["MinLoudnessRange"] = value; }
    /// <summary>MaxLoudnessRange as supplied by the Core; null before the property is populated.</summary>
    public double? MaxLoudnessRange { get => this.Read<double?>("MaxLoudnessRange"); init => this.Values["MaxLoudnessRange"] = value; }
    /// <summary>RequireBitsPerSample as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? RequireBitsPerSample { get => this.Read<IReadOnlyList<int>?>("RequireBitsPerSample"); init => this.Values["RequireBitsPerSample"] = value; }
    /// <summary>ExcludeBitsPerSample as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? ExcludeBitsPerSample { get => this.Read<IReadOnlyList<int>?>("ExcludeBitsPerSample"); init => this.Values["ExcludeBitsPerSample"] = value; }
    /// <summary>RequireChannelLayout as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireChannelLayout { get => this.Read<IReadOnlyList<string>?>("RequireChannelLayout"); init => this.Values["RequireChannelLayout"] = value; }
    /// <summary>ExcludeChannelLayout as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeChannelLayout { get => this.Read<IReadOnlyList<string>?>("ExcludeChannelLayout"); init => this.Values["ExcludeChannelLayout"] = value; }
    /// <summary>RequireFileFormats as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<FileFormat>? RequireFileFormats { get => this.Read<IReadOnlyList<FileFormat>?>("RequireFileFormats"); init => this.Values["RequireFileFormats"] = value; }
    /// <summary>ExcludeFileFormats as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<FileFormat>? ExcludeFileFormats { get => this.Read<IReadOnlyList<FileFormat>?>("ExcludeFileFormats"); init => this.Values["ExcludeFileFormats"] = value; }
    /// <summary>RequireMultipleFileFormats as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireMultipleFileFormats { get => this.Read<bool?>("RequireMultipleFileFormats"); init => this.Values["RequireMultipleFileFormats"] = value; }
    /// <summary>ExcludeMultipleFileFormats as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeMultipleFileFormats { get => this.Read<bool?>("ExcludeMultipleFileFormats"); init => this.Values["ExcludeMultipleFileFormats"] = value; }
    /// <summary>RequireIsFavorite as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsFavorite { get => this.Read<bool?>("RequireIsFavorite"); init => this.Values["RequireIsFavorite"] = value; }
    /// <summary>ExcludeIsFavorite as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsFavorite { get => this.Read<bool?>("ExcludeIsFavorite"); init => this.Values["ExcludeIsFavorite"] = value; }
    /// <summary>RequireIsBanned as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsBanned { get => this.Read<bool?>("RequireIsBanned"); init => this.Values["RequireIsBanned"] = value; }
    /// <summary>ExcludeIsBanned as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsBanned { get => this.Read<bool?>("ExcludeIsBanned"); init => this.Values["ExcludeIsBanned"] = value; }
    /// <summary>RequireIsBannedTrack as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsBannedTrack { get => this.Read<bool?>("RequireIsBannedTrack"); init => this.Values["RequireIsBannedTrack"] = value; }
    /// <summary>ExcludeIsBannedTrack as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsBannedTrack { get => this.Read<bool?>("ExcludeIsBannedTrack"); init => this.Values["ExcludeIsBannedTrack"] = value; }
    /// <summary>RequireIsAvailableTrack as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsAvailableTrack { get => this.Read<bool?>("RequireIsAvailableTrack"); init => this.Values["RequireIsAvailableTrack"] = value; }
    /// <summary>ExcludeIsAvailableTrack as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsAvailableTrack { get => this.Read<bool?>("ExcludeIsAvailableTrack"); init => this.Values["ExcludeIsAvailableTrack"] = value; }
    /// <summary>RequireIsPick as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsPick { get => this.Read<bool?>("RequireIsPick"); init => this.Values["RequireIsPick"] = value; }
    /// <summary>ExcludeIsPick as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsPick { get => this.Read<bool?>("ExcludeIsPick"); init => this.Values["ExcludeIsPick"] = value; }
    /// <summary>RequireRatings as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? RequireRatings { get => this.Read<IReadOnlyList<int>?>("RequireRatings"); init => this.Values["RequireRatings"] = value; }
    /// <summary>ExcludeRatings as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? ExcludeRatings { get => this.Read<IReadOnlyList<int>?>("ExcludeRatings"); init => this.Values["ExcludeRatings"] = value; }
    /// <summary>RequireIsExportSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsExportSupported { get => this.Read<bool?>("RequireIsExportSupported"); init => this.Values["RequireIsExportSupported"] = value; }
    /// <summary>ExcludeIsExportSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsExportSupported { get => this.Read<bool?>("ExcludeIsExportSupported"); init => this.Values["ExcludeIsExportSupported"] = value; }
    /// <summary>RequireIsDownloadSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsDownloadSupported { get => this.Read<bool?>("RequireIsDownloadSupported"); init => this.Values["RequireIsDownloadSupported"] = value; }
    /// <summary>ExcludeIsDownloadSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsDownloadSupported { get => this.Read<bool?>("ExcludeIsDownloadSupported"); init => this.Values["ExcludeIsDownloadSupported"] = value; }
    /// <summary>RequireIsMQA as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsMQA { get => this.Read<bool?>("RequireIsMQA"); init => this.Values["RequireIsMQA"] = value; }
    /// <summary>ExcludeIsMQA as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsMQA { get => this.Read<bool?>("ExcludeIsMQA"); init => this.Values["ExcludeIsMQA"] = value; }
    /// <summary>RequireHasMainImage as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasMainImage { get => this.Read<bool?>("RequireHasMainImage"); init => this.Values["RequireHasMainImage"] = value; }
    /// <summary>ExcludeHasMainImage as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasMainImage { get => this.Read<bool?>("ExcludeHasMainImage"); init => this.Values["ExcludeHasMainImage"] = value; }
    /// <summary>RequireIsIdentified as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsIdentified { get => this.Read<bool?>("RequireIsIdentified"); init => this.Values["RequireIsIdentified"] = value; }
    /// <summary>ExcludeIsIdentified as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsIdentified { get => this.Read<bool?>("ExcludeIsIdentified"); init => this.Values["ExcludeIsIdentified"] = value; }
    /// <summary>RequireHasCorruptTracks as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasCorruptTracks { get => this.Read<bool?>("RequireHasCorruptTracks"); init => this.Values["RequireHasCorruptTracks"] = value; }
    /// <summary>ExcludeHasCorruptTracks as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasCorruptTracks { get => this.Read<bool?>("ExcludeHasCorruptTracks"); init => this.Values["ExcludeHasCorruptTracks"] = value; }
    /// <summary>MinImageCount as supplied by the Core; null before the property is populated.</summary>
    public int? MinImageCount { get => this.Read<int?>("MinImageCount"); init => this.Values["MinImageCount"] = value; }
    /// <summary>MaxImageCount as supplied by the Core; null before the property is populated.</summary>
    public int? MaxImageCount { get => this.Read<int?>("MaxImageCount"); init => this.Values["MaxImageCount"] = value; }
    /// <summary>MinTrackCount as supplied by the Core; null before the property is populated.</summary>
    public int? MinTrackCount { get => this.Read<int?>("MinTrackCount"); init => this.Values["MinTrackCount"] = value; }
    /// <summary>MaxTrackCount as supplied by the Core; null before the property is populated.</summary>
    public int? MaxTrackCount { get => this.Read<int?>("MaxTrackCount"); init => this.Values["MaxTrackCount"] = value; }
    /// <summary>MinMediaCount as supplied by the Core; null before the property is populated.</summary>
    public int? MinMediaCount { get => this.Read<int?>("MinMediaCount"); init => this.Values["MinMediaCount"] = value; }
    /// <summary>MaxMediaCount as supplied by the Core; null before the property is populated.</summary>
    public int? MaxMediaCount { get => this.Read<int?>("MaxMediaCount"); init => this.Values["MaxMediaCount"] = value; }
    /// <summary>RequirePlayedInLastNDays as supplied by the Core; null before the property is populated.</summary>
    public int? RequirePlayedInLastNDays { get => this.Read<int?>("RequirePlayedInLastNDays"); init => this.Values["RequirePlayedInLastNDays"] = value; }
    /// <summary>ExcludePlayedInLastNDays as supplied by the Core; null before the property is populated.</summary>
    public int? ExcludePlayedInLastNDays { get => this.Read<int?>("ExcludePlayedInLastNDays"); init => this.Values["ExcludePlayedInLastNDays"] = value; }
    /// <summary>RequireImportedInLastNDays as supplied by the Core; null before the property is populated.</summary>
    public int? RequireImportedInLastNDays { get => this.Read<int?>("RequireImportedInLastNDays"); init => this.Values["RequireImportedInLastNDays"] = value; }
    /// <summary>ExcludeImportedInLastNDays as supplied by the Core; null before the property is populated.</summary>
    public int? ExcludeImportedInLastNDays { get => this.Read<int?>("ExcludeImportedInLastNDays"); init => this.Values["ExcludeImportedInLastNDays"] = value; }
    /// <summary>RequireInTheMostPlayedN as supplied by the Core; null before the property is populated.</summary>
    public int? RequireInTheMostPlayedN { get => this.Read<int?>("RequireInTheMostPlayedN"); init => this.Values["RequireInTheMostPlayedN"] = value; }
    /// <summary>ExcludeInTheMostPlayedN as supplied by the Core; null before the property is populated.</summary>
    public int? ExcludeInTheMostPlayedN { get => this.Read<int?>("ExcludeInTheMostPlayedN"); init => this.Values["ExcludeInTheMostPlayedN"] = value; }
    /// <summary>RequireIsLive as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsLive { get => this.Read<bool?>("RequireIsLive"); init => this.Values["RequireIsLive"] = value; }
    /// <summary>ExcludeIsLive as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsLive { get => this.Read<bool?>("ExcludeIsLive"); init => this.Values["ExcludeIsLive"] = value; }
    /// <summary>RequireIsCompilation as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsCompilation { get => this.Read<bool?>("RequireIsCompilation"); init => this.Values["RequireIsCompilation"] = value; }
    /// <summary>ExcludeIsCompilation as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsCompilation { get => this.Read<bool?>("ExcludeIsCompilation"); init => this.Values["ExcludeIsCompilation"] = value; }
    /// <summary>RequireIsBootleg as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsBootleg { get => this.Read<bool?>("RequireIsBootleg"); init => this.Values["RequireIsBootleg"] = value; }
    /// <summary>ExcludeIsBootleg as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsBootleg { get => this.Read<bool?>("ExcludeIsBootleg"); init => this.Values["ExcludeIsBootleg"] = value; }
    /// <summary>MinDate as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? MinDate { get => this.Read<RoonObject?>("MinDate"); init => this.Values["MinDate"] = value; }
    /// <summary>MaxDate as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? MaxDate { get => this.Read<RoonObject?>("MaxDate"); init => this.Values["MaxDate"] = value; }
    /// <summary>InvertDateRange as supplied by the Core; null before the property is populated.</summary>
    public bool? InvertDateRange { get => this.Read<bool?>("InvertDateRange"); init => this.Values["InvertDateRange"] = value; }
    /// <summary>RequireHasDate as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasDate { get => this.Read<bool?>("RequireHasDate"); init => this.Values["RequireHasDate"] = value; }
    /// <summary>ExcludeHasDate as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasDate { get => this.Read<bool?>("ExcludeHasDate"); init => this.Values["ExcludeHasDate"] = value; }
    /// <summary>MinImportDate as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? MinImportDate { get => this.Read<RoonObject?>("MinImportDate"); init => this.Values["MinImportDate"] = value; }
    /// <summary>MaxImportDate as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? MaxImportDate { get => this.Read<RoonObject?>("MaxImportDate"); init => this.Values["MaxImportDate"] = value; }
    /// <summary>InvertImportDateRange as supplied by the Core; null before the property is populated.</summary>
    public bool? InvertImportDateRange { get => this.Read<bool?>("InvertImportDateRange"); init => this.Values["InvertImportDateRange"] = value; }
    /// <summary>IncludeHidden as supplied by the Core; null before the property is populated.</summary>
    public bool? IncludeHidden { get => this.Read<bool?>("IncludeHidden"); init => this.Values["IncludeHidden"] = value; }
    /// <summary>RequireHidden as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHidden { get => this.Read<bool?>("RequireHidden"); init => this.Values["RequireHidden"] = value; }
    /// <summary>RequireDuplicates as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireDuplicates { get => this.Read<bool?>("RequireDuplicates"); init => this.Values["RequireDuplicates"] = value; }
    /// <summary>RequireHasGenres as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasGenres { get => this.Read<bool?>("RequireHasGenres"); init => this.Values["RequireHasGenres"] = value; }
    /// <summary>ExcludeHasGenres as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasGenres { get => this.Read<bool?>("ExcludeHasGenres"); init => this.Values["ExcludeHasGenres"] = value; }
    /// <summary>RequireContiguousTracks as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireContiguousTracks { get => this.Read<bool?>("RequireContiguousTracks"); init => this.Values["RequireContiguousTracks"] = value; }
    /// <summary>ExcludeContiguousTracks as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeContiguousTracks { get => this.Read<bool?>("ExcludeContiguousTracks"); init => this.Values["ExcludeContiguousTracks"] = value; }
    /// <summary>RequireHasBackCover as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasBackCover { get => this.Read<bool?>("RequireHasBackCover"); init => this.Values["RequireHasBackCover"] = value; }
    /// <summary>ExcludeHasBackCover as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasBackCover { get => this.Read<bool?>("ExcludeHasBackCover"); init => this.Values["ExcludeHasBackCover"] = value; }
    /// <summary>RequireHasAdditionalImages as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasAdditionalImages { get => this.Read<bool?>("RequireHasAdditionalImages"); init => this.Values["RequireHasAdditionalImages"] = value; }
    /// <summary>ExcludeHasAdditionalImages as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasAdditionalImages { get => this.Read<bool?>("ExcludeHasAdditionalImages"); init => this.Values["ExcludeHasAdditionalImages"] = value; }
    /// <summary>RequireHasLinerNotes as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasLinerNotes { get => this.Read<bool?>("RequireHasLinerNotes"); init => this.Values["RequireHasLinerNotes"] = value; }
    /// <summary>ExcludeHasLinerNotes as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasLinerNotes { get => this.Read<bool?>("ExcludeHasLinerNotes"); init => this.Values["ExcludeHasLinerNotes"] = value; }
    /// <summary>RequireHasPdf as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasPdf { get => this.Read<bool?>("RequireHasPdf"); init => this.Values["RequireHasPdf"] = value; }
    /// <summary>ExcludeHasPdf as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasPdf { get => this.Read<bool?>("ExcludeHasPdf"); init => this.Values["ExcludeHasPdf"] = value; }
    /// <summary>RequireDownloadedAlbumIds as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<long>? RequireDownloadedAlbumIds { get => this.Read<IReadOnlyList<long>?>("RequireDownloadedAlbumIds"); init => this.Values["RequireDownloadedAlbumIds"] = value; }
    /// <summary>ExcludeDownloadedAlbumIds as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<long>? ExcludeDownloadedAlbumIds { get => this.Read<IReadOnlyList<long>?>("ExcludeDownloadedAlbumIds"); init => this.Values["ExcludeDownloadedAlbumIds"] = value; }
    /// <summary>SimilarToAlbums as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<AlbumLite>? SimilarToAlbums { get => this.Read<IReadOnlyList<AlbumLite>?>("SimilarToAlbums"); init => this.Values["SimilarToAlbums"] = value; }
}

/// <summary>
/// AlbumQueryOrdering values from the internal broker API.
/// </summary>
public sealed partial class AlbumQueryOrdering : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public AlbumQueryOrdering() { }
    internal AlbumQueryOrdering(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.AlbumQueryOrdering";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.AlbumOrdering Sooloos.Broker.Api.AlbumQueryOrdering::Ordering", (PropertyType)9),
        new TypeMember("Sooloos.Broker.Api.OrderingDirection Sooloos.Broker.Api.AlbumQueryOrdering::Direction", (PropertyType)9),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryOrdering::OrderByLastFirstName", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryOrdering::OrderComposersByLastFirstName", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AlbumQueryOrdering::OrderVariousArtistsByAlbumTitle", (PropertyType)2),
        new TypeMember("Sooloos.Broker.Api.AlbumDatePreference Sooloos.Broker.Api.AlbumQueryOrdering::AlbumDatePreference", (PropertyType)9),
        new TypeMember("int Sooloos.Broker.Api.AlbumQueryOrdering::RandomSeed", (PropertyType)0),
        new TypeMember("string Sooloos.Broker.Api.AlbumQueryOrdering::VariousArtistsSortKey", (PropertyType)20),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.AlbumOrdering", "Sooloos.Broker.Api.OrderingDirection", "bool", "bool", "bool", "Sooloos.Broker.Api.AlbumDatePreference", "int", "string"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public AlbumOrdering? Ordering { get => this.Read<AlbumOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>Direction as supplied by the Core; null before the property is populated.</summary>
    public OrderingDirection? Direction { get => this.Read<OrderingDirection?>("Direction"); init => this.Values["Direction"] = value; }
    /// <summary>OrderByLastFirstName as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderByLastFirstName { get => this.Read<bool?>("OrderByLastFirstName"); init => this.Values["OrderByLastFirstName"] = value; }
    /// <summary>OrderComposersByLastFirstName as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderComposersByLastFirstName { get => this.Read<bool?>("OrderComposersByLastFirstName"); init => this.Values["OrderComposersByLastFirstName"] = value; }
    /// <summary>OrderVariousArtistsByAlbumTitle as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderVariousArtistsByAlbumTitle { get => this.Read<bool?>("OrderVariousArtistsByAlbumTitle"); init => this.Values["OrderVariousArtistsByAlbumTitle"] = value; }
    /// <summary>AlbumDatePreference as supplied by the Core; null before the property is populated.</summary>
    public AlbumDatePreference? AlbumDatePreference { get => this.Read<AlbumDatePreference?>("AlbumDatePreference"); init => this.Values["AlbumDatePreference"] = value; }
    /// <summary>RandomSeed as supplied by the Core; null before the property is populated.</summary>
    public int? RandomSeed { get => this.Read<int?>("RandomSeed"); init => this.Values["RandomSeed"] = value; }
    /// <summary>VariousArtistsSortKey as supplied by the Core; null before the property is populated.</summary>
    public string? VariousArtistsSortKey { get => this.Read<string?>("VariousArtistsSortKey"); init => this.Values["VariousArtistsSortKey"] = value; }
}

/// <summary>
/// AudioDeviceCommonConfig values from the internal broker API.
/// </summary>
public sealed partial class AudioDeviceCommonConfig : RoonObject
{
    internal AudioDeviceCommonConfig(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.AudioDeviceCommonConfig";

    /// <summary>SupportsDspConfig as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsDspConfig => this.Read<bool?>("SupportsDspConfig");
}

/// <summary>
/// AudioDeviceCommonConfigEdit values from the internal broker API.
/// </summary>
internal sealed partial class AudioDeviceCommonConfigEdit : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public AudioDeviceCommonConfigEdit() { }
    internal AudioDeviceCommonConfigEdit(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.AudioDeviceCommonConfigEdit";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::ClearExternalVolumeControl", (PropertyType)2),
        new TypeMember("Sooloos.Broker.Api.ExternalVolumeControl Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::ExternalVolumeControl", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::ClearExternalSourceControls", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.ExternalSourceControl> Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::AddExternalSourceControls", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.ExternalSourceControl> Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::RemoveExternalSourceControls", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::OutputChannels", (PropertyType)20),
        new TypeMember("bool? Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::SwapRearAndSurroundChannels", (PropertyType)12),
        new TypeMember("bool? Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::EnableStereoChannelMapping", (PropertyType)12),
        new TypeMember("string Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::OutputMixing", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::MQACapabilities", (PropertyType)20),
        new TypeMember("bool? Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::EnableMQACoreDecoder", (PropertyType)12),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::ClearAutoSleepSeconds", (PropertyType)2),
        new TypeMember("int? Sooloos.Broker.Api.AudioDeviceCommonConfigEdit::AutoSleepSeconds", (PropertyType)10),
    ];
    private static readonly string[] s_memberTypes = ["bool", "Sooloos.Broker.Api.ExternalVolumeControl", "bool", "System.Collections.Generic.IList<Sooloos.Broker.Api.ExternalSourceControl>", "System.Collections.Generic.IList<Sooloos.Broker.Api.ExternalSourceControl>", "string", "bool?", "bool?", "string", "string", "bool?", "bool", "int?"];

    /// <summary>ClearExternalVolumeControl as supplied by the Core; null before the property is populated.</summary>
    public bool? ClearExternalVolumeControl { get => this.Read<bool?>("ClearExternalVolumeControl"); init => this.Values["ClearExternalVolumeControl"] = value; }
    /// <summary>ExternalVolumeControl as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? ExternalVolumeControl { get => this.Read<RoonObject?>("ExternalVolumeControl"); init => this.Values["ExternalVolumeControl"] = value; }
    /// <summary>ClearExternalSourceControls as supplied by the Core; null before the property is populated.</summary>
    public bool? ClearExternalSourceControls { get => this.Read<bool?>("ClearExternalSourceControls"); init => this.Values["ClearExternalSourceControls"] = value; }
    /// <summary>AddExternalSourceControls as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? AddExternalSourceControls { get => this.Read<IReadOnlyList<RoonObject>?>("AddExternalSourceControls"); init => this.Values["AddExternalSourceControls"] = value; }
    /// <summary>RemoveExternalSourceControls as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? RemoveExternalSourceControls { get => this.Read<IReadOnlyList<RoonObject>?>("RemoveExternalSourceControls"); init => this.Values["RemoveExternalSourceControls"] = value; }
    /// <summary>OutputChannels as supplied by the Core; null before the property is populated.</summary>
    public string? OutputChannels { get => this.Read<string?>("OutputChannels"); init => this.Values["OutputChannels"] = value; }
    /// <summary>SwapRearAndSurroundChannels as supplied by the Core; null before the property is populated.</summary>
    public bool? SwapRearAndSurroundChannels { get => this.Read<bool?>("SwapRearAndSurroundChannels"); init => this.Values["SwapRearAndSurroundChannels"] = value; }
    /// <summary>EnableStereoChannelMapping as supplied by the Core; null before the property is populated.</summary>
    public bool? EnableStereoChannelMapping { get => this.Read<bool?>("EnableStereoChannelMapping"); init => this.Values["EnableStereoChannelMapping"] = value; }
    /// <summary>OutputMixing as supplied by the Core; null before the property is populated.</summary>
    public string? OutputMixing { get => this.Read<string?>("OutputMixing"); init => this.Values["OutputMixing"] = value; }
    /// <summary>MQACapabilities as supplied by the Core; null before the property is populated.</summary>
    public string? MQACapabilities { get => this.Read<string?>("MQACapabilities"); init => this.Values["MQACapabilities"] = value; }
    /// <summary>EnableMQACoreDecoder as supplied by the Core; null before the property is populated.</summary>
    public bool? EnableMQACoreDecoder { get => this.Read<bool?>("EnableMQACoreDecoder"); init => this.Values["EnableMQACoreDecoder"] = value; }
    /// <summary>ClearAutoSleepSeconds as supplied by the Core; null before the property is populated.</summary>
    public bool? ClearAutoSleepSeconds { get => this.Read<bool?>("ClearAutoSleepSeconds"); init => this.Values["ClearAutoSleepSeconds"] = value; }
    /// <summary>AutoSleepSeconds as supplied by the Core; null before the property is populated.</summary>
    public int? AutoSleepSeconds { get => this.Read<int?>("AutoSleepSeconds"); init => this.Values["AutoSleepSeconds"] = value; }
}

/// <summary>
/// AudioDeviceCommonConfigInfo values from the internal broker API.
/// </summary>
internal sealed partial class AudioDeviceCommonConfigInfo : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public AudioDeviceCommonConfigInfo() { }
    internal AudioDeviceCommonConfigInfo(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.AudioDeviceCommonConfigInfo";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsExternalVolumeControl", (PropertyType)2),
        new TypeMember("Sooloos.Broker.Api.ExternalVolumeControl Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::ExternalVolumeControl", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsExternalSourceControl", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.ExternalSourceControl> Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::ExternalSourceControls", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsOutputChannels", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportedOutputChannels", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::OutputChannels", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsSwapRearAndSurroundChannels", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SwapRearAndSurroundChannels", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsEnableStereoChannelMapping", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::EnableStereoChannelMapping", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsOutputMixing", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportedOutputMixing", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::OutputMixing", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsMQACapabilities", (PropertyType)2),
        new TypeMember("string Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::MQACapabilities", (PropertyType)20),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportedMQACapabilities", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsEnableMQACoreDecoder", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::EnableMQACoreDecoder", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportsAutoSleepSeconds", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::SupportedAutoSleepSecondsValues", (PropertyType)23),
        new TypeMember("int? Sooloos.Broker.Api.AudioDeviceCommonConfigInfo::AutoSleepSeconds", (PropertyType)10),
    ];
    private static readonly string[] s_memberTypes = ["bool", "Sooloos.Broker.Api.ExternalVolumeControl", "bool", "System.Collections.Generic.IList<Sooloos.Broker.Api.ExternalSourceControl>", "bool", "System.Collections.Generic.IList<string>", "string", "bool", "bool", "bool", "bool", "bool", "System.Collections.Generic.IList<string>", "string", "bool", "string", "System.Collections.Generic.IList<string>", "bool", "bool", "bool", "System.Collections.Generic.IList<int>", "int?"];

    /// <summary>SupportsExternalVolumeControl as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsExternalVolumeControl { get => this.Read<bool?>("SupportsExternalVolumeControl"); init => this.Values["SupportsExternalVolumeControl"] = value; }
    /// <summary>ExternalVolumeControl as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? ExternalVolumeControl { get => this.Read<RoonObject?>("ExternalVolumeControl"); init => this.Values["ExternalVolumeControl"] = value; }
    /// <summary>SupportsExternalSourceControl as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsExternalSourceControl { get => this.Read<bool?>("SupportsExternalSourceControl"); init => this.Values["SupportsExternalSourceControl"] = value; }
    /// <summary>ExternalSourceControls as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? ExternalSourceControls { get => this.Read<IReadOnlyList<RoonObject>?>("ExternalSourceControls"); init => this.Values["ExternalSourceControls"] = value; }
    /// <summary>SupportsOutputChannels as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsOutputChannels { get => this.Read<bool?>("SupportsOutputChannels"); init => this.Values["SupportsOutputChannels"] = value; }
    /// <summary>SupportedOutputChannels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? SupportedOutputChannels { get => this.Read<IReadOnlyList<string>?>("SupportedOutputChannels"); init => this.Values["SupportedOutputChannels"] = value; }
    /// <summary>OutputChannels as supplied by the Core; null before the property is populated.</summary>
    public string? OutputChannels { get => this.Read<string?>("OutputChannels"); init => this.Values["OutputChannels"] = value; }
    /// <summary>SupportsSwapRearAndSurroundChannels as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsSwapRearAndSurroundChannels { get => this.Read<bool?>("SupportsSwapRearAndSurroundChannels"); init => this.Values["SupportsSwapRearAndSurroundChannels"] = value; }
    /// <summary>SwapRearAndSurroundChannels as supplied by the Core; null before the property is populated.</summary>
    public bool? SwapRearAndSurroundChannels { get => this.Read<bool?>("SwapRearAndSurroundChannels"); init => this.Values["SwapRearAndSurroundChannels"] = value; }
    /// <summary>SupportsEnableStereoChannelMapping as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsEnableStereoChannelMapping { get => this.Read<bool?>("SupportsEnableStereoChannelMapping"); init => this.Values["SupportsEnableStereoChannelMapping"] = value; }
    /// <summary>EnableStereoChannelMapping as supplied by the Core; null before the property is populated.</summary>
    public bool? EnableStereoChannelMapping { get => this.Read<bool?>("EnableStereoChannelMapping"); init => this.Values["EnableStereoChannelMapping"] = value; }
    /// <summary>SupportsOutputMixing as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsOutputMixing { get => this.Read<bool?>("SupportsOutputMixing"); init => this.Values["SupportsOutputMixing"] = value; }
    /// <summary>SupportedOutputMixing as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? SupportedOutputMixing { get => this.Read<IReadOnlyList<string>?>("SupportedOutputMixing"); init => this.Values["SupportedOutputMixing"] = value; }
    /// <summary>OutputMixing as supplied by the Core; null before the property is populated.</summary>
    public string? OutputMixing { get => this.Read<string?>("OutputMixing"); init => this.Values["OutputMixing"] = value; }
    /// <summary>SupportsMQACapabilities as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsMQACapabilities { get => this.Read<bool?>("SupportsMQACapabilities"); init => this.Values["SupportsMQACapabilities"] = value; }
    /// <summary>MQACapabilities as supplied by the Core; null before the property is populated.</summary>
    public string? MQACapabilities { get => this.Read<string?>("MQACapabilities"); init => this.Values["MQACapabilities"] = value; }
    /// <summary>SupportedMQACapabilities as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? SupportedMQACapabilities { get => this.Read<IReadOnlyList<string>?>("SupportedMQACapabilities"); init => this.Values["SupportedMQACapabilities"] = value; }
    /// <summary>SupportsEnableMQACoreDecoder as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsEnableMQACoreDecoder { get => this.Read<bool?>("SupportsEnableMQACoreDecoder"); init => this.Values["SupportsEnableMQACoreDecoder"] = value; }
    /// <summary>EnableMQACoreDecoder as supplied by the Core; null before the property is populated.</summary>
    public bool? EnableMQACoreDecoder { get => this.Read<bool?>("EnableMQACoreDecoder"); init => this.Values["EnableMQACoreDecoder"] = value; }
    /// <summary>SupportsAutoSleepSeconds as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsAutoSleepSeconds { get => this.Read<bool?>("SupportsAutoSleepSeconds"); init => this.Values["SupportsAutoSleepSeconds"] = value; }
    /// <summary>SupportedAutoSleepSecondsValues as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? SupportedAutoSleepSecondsValues { get => this.Read<IReadOnlyList<int>?>("SupportedAutoSleepSecondsValues"); init => this.Values["SupportedAutoSleepSecondsValues"] = value; }
    /// <summary>AutoSleepSeconds as supplied by the Core; null before the property is populated.</summary>
    public int? AutoSleepSeconds { get => this.Read<int?>("AutoSleepSeconds"); init => this.Values["AutoSleepSeconds"] = value; }
}

/// <summary>
/// Channel values from the internal broker API.
/// </summary>
public sealed partial class Channel : RoonObject
{
    internal Channel(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Channel";

    /// <summary>ChannelId as supplied by the Core; null before the property is populated.</summary>
    public byte[]? ChannelId => this.Read<byte[]?>("ChannelId");
    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>Type as supplied by the Core; null before the property is populated.</summary>
    public string? Type => this.Read<string?>("Type");
    /// <summary>Description as supplied by the Core; null before the property is populated.</summary>
    public string? Description => this.Read<string?>("Description");
    /// <summary>Image as supplied by the Core; null before the property is populated.</summary>
    public Image? Image => this.Read<Image?>("Image");
    /// <summary>Website as supplied by the Core; null before the property is populated.</summary>
    public string? Website => this.Read<string?>("Website");
    /// <summary>Languages as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? Languages => this.Read<IReadOnlyList<string>?>("Languages");
    /// <summary>Location as supplied by the Core; null before the property is populated.</summary>
    public string? Location => this.Read<string?>("Location");
    /// <summary>Frequency as supplied by the Core; null before the property is populated.</summary>
    public string? Frequency => this.Read<string?>("Frequency");
    /// <summary>Band as supplied by the Core; null before the property is populated.</summary>
    public string? Band => this.Read<string?>("Band");
}

/// <summary>
/// ChannelQueryCriteria values from the internal broker API.
/// </summary>
public sealed partial class ChannelQueryCriteria : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public ChannelQueryCriteria() { }
    internal ChannelQueryCriteria(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.ChannelQueryCriteria";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.ChannelQueryOrdering Sooloos.Broker.Api.ChannelQueryCriteria::Ordering", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.ChannelQueryCriteria::TextFilter", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.ChannelQueryCriteria::RequireIsPlayed", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.ChannelQueryCriteria::RequireInLibrary", (PropertyType)2),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.ChannelQueryOrdering", "string", "bool", "bool"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public ChannelQueryOrdering? Ordering { get => this.Read<ChannelQueryOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>TextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TextFilter { get => this.Read<string?>("TextFilter"); init => this.Values["TextFilter"] = value; }
    /// <summary>RequireIsPlayed as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsPlayed { get => this.Read<bool?>("RequireIsPlayed"); init => this.Values["RequireIsPlayed"] = value; }
    /// <summary>RequireInLibrary as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireInLibrary { get => this.Read<bool?>("RequireInLibrary"); init => this.Values["RequireInLibrary"] = value; }
}

/// <summary>
/// ChannelQueryOrdering values from the internal broker API.
/// </summary>
public sealed partial class ChannelQueryOrdering : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public ChannelQueryOrdering() { }
    internal ChannelQueryOrdering(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.ChannelQueryOrdering";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.ChannelOrdering Sooloos.Broker.Api.ChannelQueryOrdering::Ordering", (PropertyType)9),
        new TypeMember("Sooloos.Broker.Api.OrderingDirection Sooloos.Broker.Api.ChannelQueryOrdering::Direction", (PropertyType)9),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.ChannelOrdering", "Sooloos.Broker.Api.OrderingDirection"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public ChannelOrdering? Ordering { get => this.Read<ChannelOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>Direction as supplied by the Core; null before the property is populated.</summary>
    public OrderingDirection? Direction { get => this.Read<OrderingDirection?>("Direction"); init => this.Values["Direction"] = value; }
}

/// <summary>
/// Disc values from the internal broker API.
/// </summary>
public sealed partial class Disc : RoonObject
{
    internal Disc(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Disc";

    /// <summary>MediaNumber as supplied by the Core; null before the property is populated.</summary>
    public int? MediaNumber => this.Read<int?>("MediaNumber");
    /// <summary>TrackCount as supplied by the Core; null before the property is populated.</summary>
    public int? TrackCount => this.Read<int?>("TrackCount");
    /// <summary>LengthSeconds as supplied by the Core; null before the property is populated.</summary>
    public int? LengthSeconds => this.Read<int?>("LengthSeconds");
}

/// <summary>
/// Endpoint values from the internal broker API.
/// </summary>
public sealed partial class Endpoint : RoonObject
{
    internal Endpoint(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Endpoint";

    /// <summary>EndpointId as supplied by the Core; null before the property is populated.</summary>
    public byte[]? EndpointId => this.Read<byte[]?>("EndpointId");
    /// <summary>Device as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? Device => this.Read<RoonObject?>("Device");
    /// <summary>Zone as supplied by the Core; null before the property is populated.</summary>
    public Zone? Zone => this.Read<Zone?>("Zone");
    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>IsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsAvailable => this.Read<bool?>("IsAvailable");
    /// <summary>VolumeControlType as supplied by the Core; null before the property is populated.</summary>
    public VolumeControlType? VolumeControlType => this.Read<VolumeControlType?>("VolumeControlType");
    /// <summary>IsMuted as supplied by the Core; null before the property is populated.</summary>
    public bool? IsMuted => this.Read<bool?>("IsMuted");
    /// <summary>SupportsVolumeDouble as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsVolumeDouble => this.Read<bool?>("SupportsVolumeDouble");
    /// <summary>MinVolumeDouble as supplied by the Core; null before the property is populated.</summary>
    public double? MinVolumeDouble => this.Read<double?>("MinVolumeDouble");
    /// <summary>MaxVolumeDouble as supplied by the Core; null before the property is populated.</summary>
    public double? MaxVolumeDouble => this.Read<double?>("MaxVolumeDouble");
    /// <summary>VolumeDouble as supplied by the Core; null before the property is populated.</summary>
    public double? VolumeDouble => this.Read<double?>("VolumeDouble");
    /// <summary>VolumeStepDouble as supplied by the Core; null before the property is populated.</summary>
    public double? VolumeStepDouble => this.Read<double?>("VolumeStepDouble");
    /// <summary>MinVolume as supplied by the Core; null before the property is populated.</summary>
    public int? MinVolume => this.Read<int?>("MinVolume");
    /// <summary>MaxVolume as supplied by the Core; null before the property is populated.</summary>
    public int? MaxVolume => this.Read<int?>("MaxVolume");
    /// <summary>Volume as supplied by the Core; null before the property is populated.</summary>
    public int? Volume => this.Read<int?>("Volume");
}

/// <summary>
/// ExtendedTrackInfo values from the internal broker API.
/// </summary>
public sealed partial class ExtendedTrackInfo : RoonObject
{
    internal ExtendedTrackInfo(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.ExtendedTrackInfo";

    /// <summary>UserVisiblePath as supplied by the Core; null before the property is populated.</summary>
    public string? UserVisiblePath => this.Read<string?>("UserVisiblePath");
    /// <summary>UserVisibleDirectory as supplied by the Core; null before the property is populated.</summary>
    public string? UserVisibleDirectory => this.Read<string?>("UserVisibleDirectory");
}

/// <summary>
/// GenreLite values from the internal broker API.
/// </summary>
public sealed partial class GenreLite : RoonObject
{
    internal GenreLite(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.GenreLite";

    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>IsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsAvailable => this.Read<bool?>("IsAvailable");
    /// <summary>IsDefaultGenre as supplied by the Core; null before the property is populated.</summary>
    public bool? IsDefaultGenre => this.Read<bool?>("IsDefaultGenre");
    /// <summary>Parent as supplied by the Core; null before the property is populated.</summary>
    public GenreLite? Parent => this.Read<GenreLite?>("Parent");
    /// <summary>Level as supplied by the Core; null before the property is populated.</summary>
    public int? Level => this.Read<int?>("Level");
    /// <summary>SubgenreCount as supplied by the Core; null before the property is populated.</summary>
    public int? SubgenreCount => this.Read<int?>("SubgenreCount");
}

/// <summary>
/// GenreQueryCriteria values from the internal broker API.
/// </summary>
public sealed partial class GenreQueryCriteria : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public GenreQueryCriteria() { }
    internal GenreQueryCriteria(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.GenreQueryCriteria";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("string Sooloos.Broker.Api.GenreQueryCriteria::UiLanguage", (PropertyType)20),
        new TypeMember("Sooloos.Broker.Api.GenreQueryOrdering Sooloos.Broker.Api.GenreQueryCriteria::Ordering", (PropertyType)23),
        new TypeMember("bool? Sooloos.Broker.Api.GenreQueryCriteria::RequireInUse", (PropertyType)12),
        new TypeMember("bool? Sooloos.Broker.Api.GenreQueryCriteria::RequireDirectlyInUse", (PropertyType)12),
        new TypeMember("string Sooloos.Broker.Api.GenreQueryCriteria::LimitToParent", (PropertyType)20),
        new TypeMember("int? Sooloos.Broker.Api.GenreQueryCriteria::MaximumLevel", (PropertyType)10),
    ];
    private static readonly string[] s_memberTypes = ["string", "Sooloos.Broker.Api.GenreQueryOrdering", "bool?", "bool?", "string", "int?"];

    /// <summary>UiLanguage as supplied by the Core; null before the property is populated.</summary>
    public string? UiLanguage { get => this.Read<string?>("UiLanguage"); init => this.Values["UiLanguage"] = value; }
    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public GenreQueryOrdering? Ordering { get => this.Read<GenreQueryOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>RequireInUse as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireInUse { get => this.Read<bool?>("RequireInUse"); init => this.Values["RequireInUse"] = value; }
    /// <summary>RequireDirectlyInUse as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireDirectlyInUse { get => this.Read<bool?>("RequireDirectlyInUse"); init => this.Values["RequireDirectlyInUse"] = value; }
    /// <summary>LimitToParent as supplied by the Core; null before the property is populated.</summary>
    public string? LimitToParent { get => this.Read<string?>("LimitToParent"); init => this.Values["LimitToParent"] = value; }
    /// <summary>MaximumLevel as supplied by the Core; null before the property is populated.</summary>
    public int? MaximumLevel { get => this.Read<int?>("MaximumLevel"); init => this.Values["MaximumLevel"] = value; }
}

/// <summary>
/// GenreQueryOrdering values from the internal broker API.
/// </summary>
public sealed partial class GenreQueryOrdering : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public GenreQueryOrdering() { }
    internal GenreQueryOrdering(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.GenreQueryOrdering";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.GenreOrdering Sooloos.Broker.Api.GenreQueryOrdering::Ordering", (PropertyType)9),
        new TypeMember("Sooloos.Broker.Api.OrderingDirection Sooloos.Broker.Api.GenreQueryOrdering::Direction", (PropertyType)9),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.GenreOrdering", "Sooloos.Broker.Api.OrderingDirection"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public GenreOrdering? Ordering { get => this.Read<GenreOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>Direction as supplied by the Core; null before the property is populated.</summary>
    public OrderingDirection? Direction { get => this.Read<OrderingDirection?>("Direction"); init => this.Values["Direction"] = value; }
}

/// <summary>
/// HistoryPlay values from the internal broker API.
/// </summary>
public sealed partial class HistoryPlay : RoonObject
{
    internal HistoryPlay(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.HistoryPlay";

    /// <summary>HistoryPlayId as supplied by the Core; null before the property is populated.</summary>
    public long? HistoryPlayId => this.Read<long?>("HistoryPlayId");
    /// <summary>Track as supplied by the Core; null before the property is populated.</summary>
    public TrackLite? Track => this.Read<TrackLite?>("Track");
    /// <summary>SecondsPlayed as supplied by the Core; null before the property is populated.</summary>
    public int? SecondsPlayed => this.Read<int?>("SecondsPlayed");
    /// <summary>Time as supplied by the Core; null before the property is populated.</summary>
    public DateTime? Time => this.Read<DateTime?>("Time");
    /// <summary>IsFromSwim as supplied by the Core; null before the property is populated.</summary>
    public bool? IsFromSwim => this.Read<bool?>("IsFromSwim");
}

/// <summary>
/// HistoryQueryCriteria values from the internal broker API.
/// </summary>
public sealed partial class HistoryQueryCriteria : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public HistoryQueryCriteria() { }
    internal HistoryQueryCriteria(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.HistoryQueryCriteria";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.HistoryQueryOrdering Sooloos.Broker.Api.HistoryQueryCriteria::Ordering", (PropertyType)23),
        new TypeMember("System.DateTime? Sooloos.Broker.Api.HistoryQueryCriteria::MinPlayDate", (PropertyType)18),
        new TypeMember("System.DateTime? Sooloos.Broker.Api.HistoryQueryCriteria::MaxPlayDate", (PropertyType)18),
        new TypeMember("bool Sooloos.Broker.Api.HistoryQueryCriteria::InvertPlayDateRange", (PropertyType)2),
        new TypeMember("string Sooloos.Broker.Api.HistoryQueryCriteria::TextFilter", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.HistoryQueryCriteria::TextFilterIgnoresAlbum", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.HistoryQueryCriteria::TextFilterIgnoresMainPerformer", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumLite> Sooloos.Broker.Api.HistoryQueryCriteria::RequireAlbums", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumLite> Sooloos.Broker.Api.HistoryQueryCriteria::ExcludeAlbums", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TrackLite> Sooloos.Broker.Api.HistoryQueryCriteria::RequireTracks", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TrackLite> Sooloos.Broker.Api.HistoryQueryCriteria::ExcludeTracks", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.HistoryQueryCriteria::RequireMainPerformers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.HistoryQueryCriteria::ExcludeMainPerformers", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.HistoryQueryCriteria::UiLanguage", (PropertyType)20),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.HistoryQueryCriteria::LanguagePreferences", (PropertyType)23),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.HistoryQueryOrdering", "System.DateTime?", "System.DateTime?", "bool", "string", "bool", "bool", "System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TrackLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TrackLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "string", "System.Collections.Generic.IList<string>"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public HistoryQueryOrdering? Ordering { get => this.Read<HistoryQueryOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>MinPlayDate as supplied by the Core; null before the property is populated.</summary>
    public DateTime? MinPlayDate { get => this.Read<DateTime?>("MinPlayDate"); init => this.Values["MinPlayDate"] = value; }
    /// <summary>MaxPlayDate as supplied by the Core; null before the property is populated.</summary>
    public DateTime? MaxPlayDate { get => this.Read<DateTime?>("MaxPlayDate"); init => this.Values["MaxPlayDate"] = value; }
    /// <summary>InvertPlayDateRange as supplied by the Core; null before the property is populated.</summary>
    public bool? InvertPlayDateRange { get => this.Read<bool?>("InvertPlayDateRange"); init => this.Values["InvertPlayDateRange"] = value; }
    /// <summary>TextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TextFilter { get => this.Read<string?>("TextFilter"); init => this.Values["TextFilter"] = value; }
    /// <summary>TextFilterIgnoresAlbum as supplied by the Core; null before the property is populated.</summary>
    public bool? TextFilterIgnoresAlbum { get => this.Read<bool?>("TextFilterIgnoresAlbum"); init => this.Values["TextFilterIgnoresAlbum"] = value; }
    /// <summary>TextFilterIgnoresMainPerformer as supplied by the Core; null before the property is populated.</summary>
    public bool? TextFilterIgnoresMainPerformer { get => this.Read<bool?>("TextFilterIgnoresMainPerformer"); init => this.Values["TextFilterIgnoresMainPerformer"] = value; }
    /// <summary>RequireAlbums as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<AlbumLite>? RequireAlbums { get => this.Read<IReadOnlyList<AlbumLite>?>("RequireAlbums"); init => this.Values["RequireAlbums"] = value; }
    /// <summary>ExcludeAlbums as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<AlbumLite>? ExcludeAlbums { get => this.Read<IReadOnlyList<AlbumLite>?>("ExcludeAlbums"); init => this.Values["ExcludeAlbums"] = value; }
    /// <summary>RequireTracks as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<TrackLite>? RequireTracks { get => this.Read<IReadOnlyList<TrackLite>?>("RequireTracks"); init => this.Values["RequireTracks"] = value; }
    /// <summary>ExcludeTracks as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<TrackLite>? ExcludeTracks { get => this.Read<IReadOnlyList<TrackLite>?>("ExcludeTracks"); init => this.Values["ExcludeTracks"] = value; }
    /// <summary>RequireMainPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireMainPerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireMainPerformers"); init => this.Values["RequireMainPerformers"] = value; }
    /// <summary>ExcludeMainPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeMainPerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeMainPerformers"); init => this.Values["ExcludeMainPerformers"] = value; }
    /// <summary>UiLanguage as supplied by the Core; null before the property is populated.</summary>
    public string? UiLanguage { get => this.Read<string?>("UiLanguage"); init => this.Values["UiLanguage"] = value; }
    /// <summary>LanguagePreferences as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? LanguagePreferences { get => this.Read<IReadOnlyList<string>?>("LanguagePreferences"); init => this.Values["LanguagePreferences"] = value; }
}

/// <summary>
/// HistoryQueryOrdering values from the internal broker API.
/// </summary>
public sealed partial class HistoryQueryOrdering : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public HistoryQueryOrdering() { }
    internal HistoryQueryOrdering(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.HistoryQueryOrdering";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.HistoryOrdering Sooloos.Broker.Api.HistoryQueryOrdering::Ordering", (PropertyType)9),
        new TypeMember("Sooloos.Broker.Api.OrderingDirection Sooloos.Broker.Api.HistoryQueryOrdering::Direction", (PropertyType)9),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.HistoryOrdering", "Sooloos.Broker.Api.OrderingDirection"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public HistoryOrdering? Ordering { get => this.Read<HistoryOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>Direction as supplied by the Core; null before the property is populated.</summary>
    public OrderingDirection? Direction { get => this.Read<OrderingDirection?>("Direction"); init => this.Values["Direction"] = value; }
}

/// <summary>
/// Image values from the internal broker API.
/// </summary>
public sealed partial class Image : RoonObject
{
    internal Image(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Image";

    /// <summary>Url as supplied by the Core; null before the property is populated.</summary>
    public string? Url => this.Read<string?>("Url");
    /// <summary>ImageId as supplied by the Core; null before the property is populated.</summary>
    public long? ImageId => this.Read<long?>("ImageId");
    /// <summary>OriginalWidth as supplied by the Core; null before the property is populated.</summary>
    public int? OriginalWidth => this.Read<int?>("OriginalWidth");
    /// <summary>OriginalHeight as supplied by the Core; null before the property is populated.</summary>
    public int? OriginalHeight => this.Read<int?>("OriginalHeight");
}

/// <summary>
/// Library values from the internal broker API.
/// </summary>
public sealed partial class Library : RoonObject
{
    internal Library(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Library";

    /// <summary>AlbumCount as supplied by the Core; null before the property is populated.</summary>
    public int? AlbumCount => this.Read<int?>("AlbumCount");
    /// <summary>TrackCount as supplied by the Core; null before the property is populated.</summary>
    public int? TrackCount => this.Read<int?>("TrackCount");
    /// <summary>PerformerCount as supplied by the Core; null before the property is populated.</summary>
    public int? PerformerCount => this.Read<int?>("PerformerCount");
}

/// <summary>
/// OneBox_SimilarAlbums values from the internal broker API.
/// </summary>
public sealed partial class OneBoxSimilarAlbums : RoonObject
{
    internal OneBoxSimilarAlbums(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.OneBox_SimilarAlbums";

    /// <summary>SimilarityType as supplied by the Core; null before the property is populated.</summary>
    public string? SimilarityType => this.Read<string?>("SimilarityType");
    /// <summary>Albums as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<AlbumLite>? Albums => this.Read<IReadOnlyList<AlbumLite>?>("Albums");
}

/// <summary>
/// PartialList values from the internal broker API.
/// </summary>
/// <typeparam name="T">The catalog type of the items</typeparam>
public sealed partial class PartialList<T> : RoonObject where T : RoonObject
{
    internal PartialList(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PartialList<" + CatalogFactory.WireName(typeof(T)) + ">";

    /// <summary>Items as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<T>? Items => this.Read<IReadOnlyList<T>?>("Items");
    /// <summary>Offset as supplied by the Core; null before the property is populated.</summary>
    public int? Offset => this.Read<int?>("Offset");
    /// <summary>TotalCount as supplied by the Core; null before the property is populated.</summary>
    public int? TotalCount => this.Read<int?>("TotalCount");
}

/// <summary>
/// Performer values from the internal broker API.
/// </summary>
public sealed partial class Performer : RoonObject
{
    internal Performer(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Performer";

    /// <summary>PerformerId as supplied by the Core; null before the property is populated.</summary>
    public long? PerformerId => this.Read<long?>("PerformerId");
    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>Avatar as supplied by the Core; null before the property is populated.</summary>
    public Image? Avatar => this.Read<Image?>("Avatar");
    /// <summary>Photo as supplied by the Core; null before the property is populated.</summary>
    public Image? Photo => this.Read<Image?>("Photo");
    /// <summary>MainPerformerAlbumCount as supplied by the Core; null before the property is populated.</summary>
    public int? MainPerformerAlbumCount => this.Read<int?>("MainPerformerAlbumCount");
    /// <summary>Country as supplied by the Core; null before the property is populated.</summary>
    public string? Country => this.Read<string?>("Country");
    /// <summary>Genres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? Genres => this.Read<IReadOnlyList<string>?>("Genres");
    /// <summary>IsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsAvailable => this.Read<bool?>("IsAvailable");
}

/// <summary>
/// PerformerLite values from the internal broker API.
/// </summary>
public sealed partial class PerformerLite : RoonObject
{
    internal PerformerLite(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PerformerLite";

    /// <summary>PerformerId as supplied by the Core; null before the property is populated.</summary>
    public long? PerformerId => this.Read<long?>("PerformerId");
    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>Avatar as supplied by the Core; null before the property is populated.</summary>
    public Image? Avatar => this.Read<Image?>("Avatar");
    /// <summary>Photo as supplied by the Core; null before the property is populated.</summary>
    public Image? Photo => this.Read<Image?>("Photo");
    /// <summary>MainPerformerAlbumCount as supplied by the Core; null before the property is populated.</summary>
    public int? MainPerformerAlbumCount => this.Read<int?>("MainPerformerAlbumCount");
    /// <summary>Source as supplied by the Core; null before the property is populated.</summary>
    public MediaSource? Source => this.Read<MediaSource?>("Source");
}

/// <summary>
/// PerformerQueryCriteria values from the internal broker API.
/// </summary>
public sealed partial class PerformerQueryCriteria : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public PerformerQueryCriteria() { }
    internal PerformerQueryCriteria(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PerformerQueryCriteria";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.PerformerQueryOrdering Sooloos.Broker.Api.PerformerQueryCriteria::Ordering", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::LanguagePreferences", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.PerformerQueryCriteria::UiLanguage", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::IncludeHidden", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::IncludeInterestingComposers", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::IncludeUninterestingComposers", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireIsClassicalComposer", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeIsClassicalComposer", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequiresMissingItems", (PropertyType)2),
        new TypeMember("string Sooloos.Broker.Api.PerformerQueryCriteria::Substring", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.PerformerQueryCriteria::TextFilter", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireIsMainPerformer", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeIsMainPerformer", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireIsComposer", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeIsComposer", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireIsConductor", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeIsConductor", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite> Sooloos.Broker.Api.PerformerQueryCriteria::RequirePerformerTags", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludePerformerTags", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite> Sooloos.Broker.Api.PerformerQueryCriteria::RequireComposerTags", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeComposerTags", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.Location> Sooloos.Broker.Api.PerformerQueryCriteria::RequireLocations", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.Location> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeLocations", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerType> Sooloos.Broker.Api.PerformerQueryCriteria::RequireTypes", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerType> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeTypes", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.PerformerQueryCriteria::BirthPlacesMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::RequireBirthPlaces", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeBirthPlaces", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.PerformerQueryCriteria::DeathPlacesMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::RequireDeathPlaces", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeDeathPlaces", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.PerformerQueryCriteria::CountriesMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::RequireCountries", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeCountries", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.PerformerQueryCriteria::PeriodsMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::RequirePeriods", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludePeriods", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.PerformerQueryCriteria::GenresMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::RequireGenres", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeGenres", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite> Sooloos.Broker.Api.PerformerQueryCriteria::RequireGenreObjects", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite> Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeGenreObjects", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireIsFavorite", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeIsFavorite", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireIsBanned", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeIsBanned", (PropertyType)2),
        new TypeMember("int? Sooloos.Broker.Api.PerformerQueryCriteria::MinYearAlive", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.PerformerQueryCriteria::MaxYearAlive", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.PerformerQueryCriteria::MinYearActive", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.PerformerQueryCriteria::MaxYearActive", (PropertyType)10),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireHasGenres", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeHasGenres", (PropertyType)2),
        new TypeMember("int? Sooloos.Broker.Api.PerformerQueryCriteria::MinAlbumCount", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.PerformerQueryCriteria::MaxAlbumCount", (PropertyType)10),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireIsExportSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeIsExportSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::RequireIsComposerExportSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryCriteria::ExcludeIsComposerExportSupported", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.PerformerQueryCriteria::SimilarToPerformers", (PropertyType)23),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.PerformerQueryOrdering", "System.Collections.Generic.IList<string>", "string", "bool", "bool", "bool", "bool", "bool", "bool", "string", "string", "bool", "bool", "bool", "bool", "bool", "bool", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.Location>", "System.Collections.Generic.IList<Sooloos.Broker.Api.Location>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerType>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerType>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite>", "bool", "bool", "bool", "bool", "int?", "int?", "int?", "int?", "bool", "bool", "int?", "int?", "bool", "bool", "bool", "bool", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public PerformerQueryOrdering? Ordering { get => this.Read<PerformerQueryOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>LanguagePreferences as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? LanguagePreferences { get => this.Read<IReadOnlyList<string>?>("LanguagePreferences"); init => this.Values["LanguagePreferences"] = value; }
    /// <summary>UiLanguage as supplied by the Core; null before the property is populated.</summary>
    public string? UiLanguage { get => this.Read<string?>("UiLanguage"); init => this.Values["UiLanguage"] = value; }
    /// <summary>IncludeHidden as supplied by the Core; null before the property is populated.</summary>
    public bool? IncludeHidden { get => this.Read<bool?>("IncludeHidden"); init => this.Values["IncludeHidden"] = value; }
    /// <summary>IncludeInterestingComposers as supplied by the Core; null before the property is populated.</summary>
    public bool? IncludeInterestingComposers { get => this.Read<bool?>("IncludeInterestingComposers"); init => this.Values["IncludeInterestingComposers"] = value; }
    /// <summary>IncludeUninterestingComposers as supplied by the Core; null before the property is populated.</summary>
    public bool? IncludeUninterestingComposers { get => this.Read<bool?>("IncludeUninterestingComposers"); init => this.Values["IncludeUninterestingComposers"] = value; }
    /// <summary>RequireIsClassicalComposer as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsClassicalComposer { get => this.Read<bool?>("RequireIsClassicalComposer"); init => this.Values["RequireIsClassicalComposer"] = value; }
    /// <summary>ExcludeIsClassicalComposer as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsClassicalComposer { get => this.Read<bool?>("ExcludeIsClassicalComposer"); init => this.Values["ExcludeIsClassicalComposer"] = value; }
    /// <summary>RequiresMissingItems as supplied by the Core; null before the property is populated.</summary>
    public bool? RequiresMissingItems { get => this.Read<bool?>("RequiresMissingItems"); init => this.Values["RequiresMissingItems"] = value; }
    /// <summary>Substring as supplied by the Core; null before the property is populated.</summary>
    public string? Substring { get => this.Read<string?>("Substring"); init => this.Values["Substring"] = value; }
    /// <summary>TextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TextFilter { get => this.Read<string?>("TextFilter"); init => this.Values["TextFilter"] = value; }
    /// <summary>RequireIsMainPerformer as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsMainPerformer { get => this.Read<bool?>("RequireIsMainPerformer"); init => this.Values["RequireIsMainPerformer"] = value; }
    /// <summary>ExcludeIsMainPerformer as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsMainPerformer { get => this.Read<bool?>("ExcludeIsMainPerformer"); init => this.Values["ExcludeIsMainPerformer"] = value; }
    /// <summary>RequireIsComposer as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsComposer { get => this.Read<bool?>("RequireIsComposer"); init => this.Values["RequireIsComposer"] = value; }
    /// <summary>ExcludeIsComposer as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsComposer { get => this.Read<bool?>("ExcludeIsComposer"); init => this.Values["ExcludeIsComposer"] = value; }
    /// <summary>RequireIsConductor as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsConductor { get => this.Read<bool?>("RequireIsConductor"); init => this.Values["RequireIsConductor"] = value; }
    /// <summary>ExcludeIsConductor as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsConductor { get => this.Read<bool?>("ExcludeIsConductor"); init => this.Values["ExcludeIsConductor"] = value; }
    /// <summary>RequirePerformerTags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? RequirePerformerTags { get => this.Read<IReadOnlyList<RoonObject>?>("RequirePerformerTags"); init => this.Values["RequirePerformerTags"] = value; }
    /// <summary>ExcludePerformerTags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? ExcludePerformerTags { get => this.Read<IReadOnlyList<RoonObject>?>("ExcludePerformerTags"); init => this.Values["ExcludePerformerTags"] = value; }
    /// <summary>RequireComposerTags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? RequireComposerTags { get => this.Read<IReadOnlyList<RoonObject>?>("RequireComposerTags"); init => this.Values["RequireComposerTags"] = value; }
    /// <summary>ExcludeComposerTags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? ExcludeComposerTags { get => this.Read<IReadOnlyList<RoonObject>?>("ExcludeComposerTags"); init => this.Values["ExcludeComposerTags"] = value; }
    /// <summary>RequireLocations as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? RequireLocations { get => this.Read<IReadOnlyList<RoonObject>?>("RequireLocations"); init => this.Values["RequireLocations"] = value; }
    /// <summary>ExcludeLocations as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? ExcludeLocations { get => this.Read<IReadOnlyList<RoonObject>?>("ExcludeLocations"); init => this.Values["ExcludeLocations"] = value; }
    /// <summary>RequireTypes as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerType>? RequireTypes { get => this.Read<IReadOnlyList<PerformerType>?>("RequireTypes"); init => this.Values["RequireTypes"] = value; }
    /// <summary>ExcludeTypes as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerType>? ExcludeTypes { get => this.Read<IReadOnlyList<PerformerType>?>("ExcludeTypes"); init => this.Values["ExcludeTypes"] = value; }
    /// <summary>BirthPlacesMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? BirthPlacesMode { get => this.Read<CriteriaMode?>("BirthPlacesMode"); init => this.Values["BirthPlacesMode"] = value; }
    /// <summary>RequireBirthPlaces as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireBirthPlaces { get => this.Read<IReadOnlyList<string>?>("RequireBirthPlaces"); init => this.Values["RequireBirthPlaces"] = value; }
    /// <summary>ExcludeBirthPlaces as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeBirthPlaces { get => this.Read<IReadOnlyList<string>?>("ExcludeBirthPlaces"); init => this.Values["ExcludeBirthPlaces"] = value; }
    /// <summary>DeathPlacesMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? DeathPlacesMode { get => this.Read<CriteriaMode?>("DeathPlacesMode"); init => this.Values["DeathPlacesMode"] = value; }
    /// <summary>RequireDeathPlaces as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireDeathPlaces { get => this.Read<IReadOnlyList<string>?>("RequireDeathPlaces"); init => this.Values["RequireDeathPlaces"] = value; }
    /// <summary>ExcludeDeathPlaces as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeDeathPlaces { get => this.Read<IReadOnlyList<string>?>("ExcludeDeathPlaces"); init => this.Values["ExcludeDeathPlaces"] = value; }
    /// <summary>CountriesMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? CountriesMode { get => this.Read<CriteriaMode?>("CountriesMode"); init => this.Values["CountriesMode"] = value; }
    /// <summary>RequireCountries as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireCountries { get => this.Read<IReadOnlyList<string>?>("RequireCountries"); init => this.Values["RequireCountries"] = value; }
    /// <summary>ExcludeCountries as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeCountries { get => this.Read<IReadOnlyList<string>?>("ExcludeCountries"); init => this.Values["ExcludeCountries"] = value; }
    /// <summary>PeriodsMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? PeriodsMode { get => this.Read<CriteriaMode?>("PeriodsMode"); init => this.Values["PeriodsMode"] = value; }
    /// <summary>RequirePeriods as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequirePeriods { get => this.Read<IReadOnlyList<string>?>("RequirePeriods"); init => this.Values["RequirePeriods"] = value; }
    /// <summary>ExcludePeriods as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludePeriods { get => this.Read<IReadOnlyList<string>?>("ExcludePeriods"); init => this.Values["ExcludePeriods"] = value; }
    /// <summary>GenresMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? GenresMode { get => this.Read<CriteriaMode?>("GenresMode"); init => this.Values["GenresMode"] = value; }
    /// <summary>RequireGenres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireGenres { get => this.Read<IReadOnlyList<string>?>("RequireGenres"); init => this.Values["RequireGenres"] = value; }
    /// <summary>ExcludeGenres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeGenres { get => this.Read<IReadOnlyList<string>?>("ExcludeGenres"); init => this.Values["ExcludeGenres"] = value; }
    /// <summary>RequireGenreObjects as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<GenreLite>? RequireGenreObjects { get => this.Read<IReadOnlyList<GenreLite>?>("RequireGenreObjects"); init => this.Values["RequireGenreObjects"] = value; }
    /// <summary>ExcludeGenreObjects as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<GenreLite>? ExcludeGenreObjects { get => this.Read<IReadOnlyList<GenreLite>?>("ExcludeGenreObjects"); init => this.Values["ExcludeGenreObjects"] = value; }
    /// <summary>RequireIsFavorite as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsFavorite { get => this.Read<bool?>("RequireIsFavorite"); init => this.Values["RequireIsFavorite"] = value; }
    /// <summary>ExcludeIsFavorite as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsFavorite { get => this.Read<bool?>("ExcludeIsFavorite"); init => this.Values["ExcludeIsFavorite"] = value; }
    /// <summary>RequireIsBanned as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsBanned { get => this.Read<bool?>("RequireIsBanned"); init => this.Values["RequireIsBanned"] = value; }
    /// <summary>ExcludeIsBanned as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsBanned { get => this.Read<bool?>("ExcludeIsBanned"); init => this.Values["ExcludeIsBanned"] = value; }
    /// <summary>MinYearAlive as supplied by the Core; null before the property is populated.</summary>
    public int? MinYearAlive { get => this.Read<int?>("MinYearAlive"); init => this.Values["MinYearAlive"] = value; }
    /// <summary>MaxYearAlive as supplied by the Core; null before the property is populated.</summary>
    public int? MaxYearAlive { get => this.Read<int?>("MaxYearAlive"); init => this.Values["MaxYearAlive"] = value; }
    /// <summary>MinYearActive as supplied by the Core; null before the property is populated.</summary>
    public int? MinYearActive { get => this.Read<int?>("MinYearActive"); init => this.Values["MinYearActive"] = value; }
    /// <summary>MaxYearActive as supplied by the Core; null before the property is populated.</summary>
    public int? MaxYearActive { get => this.Read<int?>("MaxYearActive"); init => this.Values["MaxYearActive"] = value; }
    /// <summary>RequireHasGenres as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasGenres { get => this.Read<bool?>("RequireHasGenres"); init => this.Values["RequireHasGenres"] = value; }
    /// <summary>ExcludeHasGenres as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasGenres { get => this.Read<bool?>("ExcludeHasGenres"); init => this.Values["ExcludeHasGenres"] = value; }
    /// <summary>MinAlbumCount as supplied by the Core; null before the property is populated.</summary>
    public int? MinAlbumCount { get => this.Read<int?>("MinAlbumCount"); init => this.Values["MinAlbumCount"] = value; }
    /// <summary>MaxAlbumCount as supplied by the Core; null before the property is populated.</summary>
    public int? MaxAlbumCount { get => this.Read<int?>("MaxAlbumCount"); init => this.Values["MaxAlbumCount"] = value; }
    /// <summary>RequireIsExportSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsExportSupported { get => this.Read<bool?>("RequireIsExportSupported"); init => this.Values["RequireIsExportSupported"] = value; }
    /// <summary>ExcludeIsExportSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsExportSupported { get => this.Read<bool?>("ExcludeIsExportSupported"); init => this.Values["ExcludeIsExportSupported"] = value; }
    /// <summary>RequireIsComposerExportSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsComposerExportSupported { get => this.Read<bool?>("RequireIsComposerExportSupported"); init => this.Values["RequireIsComposerExportSupported"] = value; }
    /// <summary>ExcludeIsComposerExportSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsComposerExportSupported { get => this.Read<bool?>("ExcludeIsComposerExportSupported"); init => this.Values["ExcludeIsComposerExportSupported"] = value; }
    /// <summary>SimilarToPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? SimilarToPerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("SimilarToPerformers"); init => this.Values["SimilarToPerformers"] = value; }
}

/// <summary>
/// PerformerQueryOrdering values from the internal broker API.
/// </summary>
public sealed partial class PerformerQueryOrdering : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public PerformerQueryOrdering() { }
    internal PerformerQueryOrdering(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PerformerQueryOrdering";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.PerformerOrdering Sooloos.Broker.Api.PerformerQueryOrdering::Ordering", (PropertyType)9),
        new TypeMember("Sooloos.Broker.Api.OrderingDirection Sooloos.Broker.Api.PerformerQueryOrdering::Direction", (PropertyType)9),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryOrdering::OrderByLastFirstName", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PerformerQueryOrdering::OrderComposersByLastFirstName", (PropertyType)2),
        new TypeMember("Sooloos.Broker.Api.AlbumDatePreference Sooloos.Broker.Api.PerformerQueryOrdering::AlbumDatePreference", (PropertyType)9),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.PerformerOrdering", "Sooloos.Broker.Api.OrderingDirection", "bool", "bool", "Sooloos.Broker.Api.AlbumDatePreference"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public PerformerOrdering? Ordering { get => this.Read<PerformerOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>Direction as supplied by the Core; null before the property is populated.</summary>
    public OrderingDirection? Direction { get => this.Read<OrderingDirection?>("Direction"); init => this.Values["Direction"] = value; }
    /// <summary>OrderByLastFirstName as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderByLastFirstName { get => this.Read<bool?>("OrderByLastFirstName"); init => this.Values["OrderByLastFirstName"] = value; }
    /// <summary>OrderComposersByLastFirstName as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderComposersByLastFirstName { get => this.Read<bool?>("OrderComposersByLastFirstName"); init => this.Values["OrderComposersByLastFirstName"] = value; }
    /// <summary>AlbumDatePreference as supplied by the Core; null before the property is populated.</summary>
    public AlbumDatePreference? AlbumDatePreference { get => this.Read<AlbumDatePreference?>("AlbumDatePreference"); init => this.Values["AlbumDatePreference"] = value; }
}

/// <summary>
/// PlayFeedback values from the internal broker API.
/// </summary>
public sealed partial class PlayFeedback : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public PlayFeedback() { }
    internal PlayFeedback(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PlayFeedback";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.PlayAction Sooloos.Broker.Api.PlayFeedback::Action", (PropertyType)9),
        new TypeMember("int Sooloos.Broker.Api.PlayFeedback::ItemCount", (PropertyType)0),
        new TypeMember("bool Sooloos.Broker.Api.PlayFeedback::DidLimitItemCount", (PropertyType)2),
        new TypeMember("int Sooloos.Broker.Api.PlayFeedback::ItemCountLimit", (PropertyType)0),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.PlayAction", "int", "bool", "int"];

    /// <summary>Action as supplied by the Core; null before the property is populated.</summary>
    public PlayAction? Action { get => this.Read<PlayAction?>("Action"); init => this.Values["Action"] = value; }
    /// <summary>ItemCount as supplied by the Core; null before the property is populated.</summary>
    public int? ItemCount { get => this.Read<int?>("ItemCount"); init => this.Values["ItemCount"] = value; }
    /// <summary>DidLimitItemCount as supplied by the Core; null before the property is populated.</summary>
    public bool? DidLimitItemCount { get => this.Read<bool?>("DidLimitItemCount"); init => this.Values["DidLimitItemCount"] = value; }
    /// <summary>ItemCountLimit as supplied by the Core; null before the property is populated.</summary>
    public int? ItemCountLimit { get => this.Read<int?>("ItemCountLimit"); init => this.Values["ItemCountLimit"] = value; }
}

/// <summary>
/// PlayParameters values from the internal broker API.
/// </summary>
public sealed partial class PlayParameters : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public PlayParameters() { }
    internal PlayParameters(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PlayParameters";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.PlayPriority Sooloos.Broker.Api.PlayParameters::Priority", (PropertyType)9),
        new TypeMember("bool Sooloos.Broker.Api.PlayParameters::Shuffle", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PlayParameters::IsFromHere", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PlayParameters::LanguagePreferences", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.PlayParameters::ClickSource", (PropertyType)20),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.PlayPriority", "bool", "bool", "System.Collections.Generic.IList<string>", "string"];

    /// <summary>Priority as supplied by the Core; null before the property is populated.</summary>
    public PlayPriority? Priority { get => this.Read<PlayPriority?>("Priority"); init => this.Values["Priority"] = value; }
    /// <summary>Shuffle as supplied by the Core; null before the property is populated.</summary>
    public bool? Shuffle { get => this.Read<bool?>("Shuffle"); init => this.Values["Shuffle"] = value; }
    /// <summary>IsFromHere as supplied by the Core; null before the property is populated.</summary>
    public bool? IsFromHere { get => this.Read<bool?>("IsFromHere"); init => this.Values["IsFromHere"] = value; }
    /// <summary>LanguagePreferences as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? LanguagePreferences { get => this.Read<IReadOnlyList<string>?>("LanguagePreferences"); init => this.Values["LanguagePreferences"] = value; }
    /// <summary>ClickSource as supplied by the Core; null before the property is populated.</summary>
    public string? ClickSource { get => this.Read<string?>("ClickSource"); init => this.Values["ClickSource"] = value; }
}

/// <summary>
/// Playlist values from the internal broker API.
/// </summary>
public sealed partial class Playlist : RoonObject
{
    internal Playlist(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Playlist";

    /// <summary>PlaylistId as supplied by the Core; null before the property is populated.</summary>
    public byte[]? PlaylistId => this.Read<byte[]?>("PlaylistId");
    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>Type as supplied by the Core; null before the property is populated.</summary>
    public PlaylistType? Type => this.Read<PlaylistType?>("Type");
    /// <summary>IsReadOnly as supplied by the Core; null before the property is populated.</summary>
    public bool? IsReadOnly => this.Read<bool?>("IsReadOnly");
    /// <summary>ItemCount as supplied by the Core; null before the property is populated.</summary>
    public int? ItemCount => this.Read<int?>("ItemCount");
    /// <summary>Description as supplied by the Core; null before the property is populated.</summary>
    public string? Description => this.Read<string?>("Description");
    /// <summary>CuratedBy as supplied by the Core; null before the property is populated.</summary>
    public string? CuratedBy => this.Read<string?>("CuratedBy");
    /// <summary>Profile as supplied by the Core; null before the property is populated.</summary>
    public Profile? Profile => this.Read<Profile?>("Profile");
    /// <summary>LengthSeconds as supplied by the Core; null before the property is populated.</summary>
    public int? LengthSeconds => this.Read<int?>("LengthSeconds");
    /// <summary>Images as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Image>? Images => this.Read<IReadOnlyList<Image>?>("Images");
    /// <summary>CoverImage as supplied by the Core; null before the property is populated.</summary>
    public Image? CoverImage => this.Read<Image?>("CoverImage");
    /// <summary>IsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsAvailable => this.Read<bool?>("IsAvailable");
    /// <summary>IsPlayable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsPlayable => this.Read<bool?>("IsPlayable");
    /// <summary>SupportsVirtualItemsQuery as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsVirtualItemsQuery => this.Read<bool?>("SupportsVirtualItemsQuery");
    /// <summary>SupportsVirtualItemsQueryV2 as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsVirtualItemsQueryV2 => this.Read<bool?>("SupportsVirtualItemsQueryV2");
}

/// <summary>
/// PlaylistFolder values from the internal broker API.
/// </summary>
public sealed partial class PlaylistFolder : RoonObject
{
    internal PlaylistFolder(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PlaylistFolder";

    /// <summary>PlaylistFolderId as supplied by the Core; null before the property is populated.</summary>
    public byte[]? PlaylistFolderId => this.Read<byte[]?>("PlaylistFolderId");
    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>FolderType as supplied by the Core; null before the property is populated.</summary>
    public PlaylistFolderType? FolderType => this.Read<PlaylistFolderType?>("FolderType");
    /// <summary>Parent as supplied by the Core; null before the property is populated.</summary>
    public PlaylistFolder? Parent => this.Read<PlaylistFolder?>("Parent");
    /// <summary>Children as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PlaylistFolder>? Children => this.Read<IReadOnlyList<PlaylistFolder>?>("Children");
    /// <summary>Playlists as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Playlist>? Playlists => this.Read<IReadOnlyList<Playlist>?>("Playlists");
    /// <summary>TotalPlaylistCount as supplied by the Core; null before the property is populated.</summary>
    public int? TotalPlaylistCount => this.Read<int?>("TotalPlaylistCount");
}

/// <summary>
/// PlaylistItem values from the internal broker API.
/// </summary>
public sealed partial class PlaylistItem : RoonObject
{
    internal PlaylistItem(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PlaylistItem";

    /// <summary>PlaylistItemId as supplied by the Core; null before the property is populated.</summary>
    public long? PlaylistItemId => this.Read<long?>("PlaylistItemId");
    /// <summary>Index as supplied by the Core; null before the property is populated.</summary>
    public int? Index => this.Read<int?>("Index");
    /// <summary>Track as supplied by the Core; null before the property is populated.</summary>
    public TrackLite? Track => this.Read<TrackLite?>("Track");
    /// <summary>Playlist as supplied by the Core; null before the property is populated.</summary>
    public Playlist? Playlist => this.Read<Playlist?>("Playlist");
}

/// <summary>
/// PlaylistItemQueryCriteria values from the internal broker API.
/// </summary>
public sealed partial class PlaylistItemQueryCriteria : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public PlaylistItemQueryCriteria() { }
    internal PlaylistItemQueryCriteria(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PlaylistItemQueryCriteria";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("string Sooloos.Broker.Api.PlaylistItemQueryCriteria::UiLanguage", (PropertyType)20),
        new TypeMember("Sooloos.Broker.Api.PlaylistItemQueryOrdering Sooloos.Broker.Api.PlaylistItemQueryCriteria::Ordering", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.PlaylistItemQueryCriteria::TrackTitleTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.PlaylistItemQueryCriteria::AlbumTitleTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.PlaylistItemQueryCriteria::AlbumPerformedByTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.PlaylistItemQueryCriteria::TrackMainPerformerTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.PlaylistItemQueryCriteria::TrackComposerTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.PlaylistItemQueryCriteria::PathTextFilter", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.PlaylistItemQueryCriteria::RequireDuplicates", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.PlaylistItemQueryCriteria::LanguagePreferences", (PropertyType)23),
    ];
    private static readonly string[] s_memberTypes = ["string", "Sooloos.Broker.Api.PlaylistItemQueryOrdering", "string", "string", "string", "string", "string", "string", "bool", "System.Collections.Generic.IList<string>"];

    /// <summary>UiLanguage as supplied by the Core; null before the property is populated.</summary>
    public string? UiLanguage { get => this.Read<string?>("UiLanguage"); init => this.Values["UiLanguage"] = value; }
    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public PlaylistItemQueryOrdering? Ordering { get => this.Read<PlaylistItemQueryOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>TrackTitleTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TrackTitleTextFilter { get => this.Read<string?>("TrackTitleTextFilter"); init => this.Values["TrackTitleTextFilter"] = value; }
    /// <summary>AlbumTitleTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? AlbumTitleTextFilter { get => this.Read<string?>("AlbumTitleTextFilter"); init => this.Values["AlbumTitleTextFilter"] = value; }
    /// <summary>AlbumPerformedByTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? AlbumPerformedByTextFilter { get => this.Read<string?>("AlbumPerformedByTextFilter"); init => this.Values["AlbumPerformedByTextFilter"] = value; }
    /// <summary>TrackMainPerformerTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TrackMainPerformerTextFilter { get => this.Read<string?>("TrackMainPerformerTextFilter"); init => this.Values["TrackMainPerformerTextFilter"] = value; }
    /// <summary>TrackComposerTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TrackComposerTextFilter { get => this.Read<string?>("TrackComposerTextFilter"); init => this.Values["TrackComposerTextFilter"] = value; }
    /// <summary>PathTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? PathTextFilter { get => this.Read<string?>("PathTextFilter"); init => this.Values["PathTextFilter"] = value; }
    /// <summary>RequireDuplicates as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireDuplicates { get => this.Read<bool?>("RequireDuplicates"); init => this.Values["RequireDuplicates"] = value; }
    /// <summary>LanguagePreferences as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? LanguagePreferences { get => this.Read<IReadOnlyList<string>?>("LanguagePreferences"); init => this.Values["LanguagePreferences"] = value; }
}

/// <summary>
/// PlaylistItemQueryOrdering values from the internal broker API.
/// </summary>
public sealed partial class PlaylistItemQueryOrdering : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public PlaylistItemQueryOrdering() { }
    internal PlaylistItemQueryOrdering(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.PlaylistItemQueryOrdering";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.PlaylistItemOrdering Sooloos.Broker.Api.PlaylistItemQueryOrdering::Ordering", (PropertyType)9),
        new TypeMember("Sooloos.Broker.Api.TrackOrdering? Sooloos.Broker.Api.PlaylistItemQueryOrdering::TrackOrdering", (PropertyType)19),
        new TypeMember("Sooloos.Broker.Api.OrderingDirection Sooloos.Broker.Api.PlaylistItemQueryOrdering::Direction", (PropertyType)9),
        new TypeMember("bool Sooloos.Broker.Api.PlaylistItemQueryOrdering::OrderByLastFirstName", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.PlaylistItemQueryOrdering::OrderComposersByLastFirstName", (PropertyType)2),
        new TypeMember("Sooloos.Broker.Api.AlbumDatePreference Sooloos.Broker.Api.PlaylistItemQueryOrdering::AlbumDatePreference", (PropertyType)9),
        new TypeMember("string Sooloos.Broker.Api.PlaylistItemQueryOrdering::VariousArtistsSortKey", (PropertyType)20),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.PlaylistItemOrdering", "Sooloos.Broker.Api.TrackOrdering?", "Sooloos.Broker.Api.OrderingDirection", "bool", "bool", "Sooloos.Broker.Api.AlbumDatePreference", "string"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public PlaylistItemOrdering? Ordering { get => this.Read<PlaylistItemOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>TrackOrdering as supplied by the Core; null before the property is populated.</summary>
    public TrackOrdering? TrackOrdering { get => this.Read<TrackOrdering?>("TrackOrdering"); init => this.Values["TrackOrdering"] = value; }
    /// <summary>Direction as supplied by the Core; null before the property is populated.</summary>
    public OrderingDirection? Direction { get => this.Read<OrderingDirection?>("Direction"); init => this.Values["Direction"] = value; }
    /// <summary>OrderByLastFirstName as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderByLastFirstName { get => this.Read<bool?>("OrderByLastFirstName"); init => this.Values["OrderByLastFirstName"] = value; }
    /// <summary>OrderComposersByLastFirstName as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderComposersByLastFirstName { get => this.Read<bool?>("OrderComposersByLastFirstName"); init => this.Values["OrderComposersByLastFirstName"] = value; }
    /// <summary>AlbumDatePreference as supplied by the Core; null before the property is populated.</summary>
    public AlbumDatePreference? AlbumDatePreference { get => this.Read<AlbumDatePreference?>("AlbumDatePreference"); init => this.Values["AlbumDatePreference"] = value; }
    /// <summary>VariousArtistsSortKey as supplied by the Core; null before the property is populated.</summary>
    public string? VariousArtistsSortKey { get => this.Read<string?>("VariousArtistsSortKey"); init => this.Values["VariousArtistsSortKey"] = value; }
}

/// <summary>
/// Playlists values from the internal broker API.
/// </summary>
public sealed partial class Playlists : RoonObject
{
    internal Playlists(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Playlists";

    /// <summary>AllPlaylists as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Playlist>? AllPlaylists => this.Read<IReadOnlyList<Playlist>?>("AllPlaylists");
    /// <summary>LocalPlaylists as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Playlist>? LocalPlaylists => this.Read<IReadOnlyList<Playlist>?>("LocalPlaylists");
    /// <summary>AllPlaylistFolders as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PlaylistFolder>? AllPlaylistFolders => this.Read<IReadOnlyList<PlaylistFolder>?>("AllPlaylistFolders");
    /// <summary>RootFolder as supplied by the Core; null before the property is populated.</summary>
    public PlaylistFolder? RootFolder => this.Read<PlaylistFolder?>("RootFolder");
}

/// <summary>
/// Profile values from the internal broker API.
/// </summary>
public sealed partial class Profile : RoonObject
{
    internal Profile(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Profile";

    /// <summary>ProfileId as supplied by the Core; null before the property is populated.</summary>
    public byte[]? ProfileId => this.Read<byte[]?>("ProfileId");
    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>Image as supplied by the Core; null before the property is populated.</summary>
    public Image? Image => this.Read<Image?>("Image");
}

/// <summary>
/// Qobuz values from the internal broker API.
/// </summary>
public sealed partial class Qobuz : RoonObject
{
    internal Qobuz(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Qobuz";

    /// <summary>LoginStatus as supplied by the Core; null before the property is populated.</summary>
    public LoginStatus? LoginStatus => this.Read<LoginStatus?>("LoginStatus");
}

/// <summary>
/// QobuzGenre values from the internal broker API.
/// </summary>
public sealed partial class QobuzGenre : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public QobuzGenre() { }
    internal QobuzGenre(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.QobuzGenre";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("string Sooloos.Broker.Api.QobuzGenre::Name", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.QobuzGenre::GenreId", (PropertyType)20),
    ];
    private static readonly string[] s_memberTypes = ["string", "string"];

    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name { get => this.Read<string?>("Name"); init => this.Values["Name"] = value; }
    /// <summary>GenreId as supplied by the Core; null before the property is populated.</summary>
    public string? GenreId { get => this.Read<string?>("GenreId"); init => this.Values["GenreId"] = value; }
}

/// <summary>
/// Queue values from the internal broker API.
/// </summary>
public sealed partial class Queue : RoonObject
{
    internal Queue(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Queue";

    /// <summary>Zone as supplied by the Core; null before the property is populated.</summary>
    public Zone? Zone => this.Read<Zone?>("Zone");
    /// <summary>CurrentItemIndex as supplied by the Core; null before the property is populated.</summary>
    public int? CurrentItemIndex => this.Read<int?>("CurrentItemIndex");
    /// <summary>LengthSeconds as supplied by the Core; null before the property is populated.</summary>
    public int? LengthSeconds => this.Read<int?>("LengthSeconds");
    /// <summary>Count as supplied by the Core; null before the property is populated.</summary>
    public int? Count => this.Read<int?>("Count");
    /// <summary>LengthSecondsRemaining as supplied by the Core; null before the property is populated.</summary>
    public int? LengthSecondsRemaining => this.Read<int?>("LengthSecondsRemaining");
    /// <summary>TrackCountRemaining as supplied by the Core; null before the property is populated.</summary>
    public int? TrackCountRemaining => this.Read<int?>("TrackCountRemaining");
}

/// <summary>
/// Radio values from the internal broker API.
/// </summary>
public sealed partial class Radio : RoonObject
{
    internal Radio(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Radio";

    /// <summary>CountryCode as supplied by the Core; null before the property is populated.</summary>
    public string? CountryCode => this.Read<string?>("CountryCode");
    /// <summary>Channels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Channel>? Channels => this.Read<IReadOnlyList<Channel>?>("Channels");
}

/// <summary>
/// SearchParameters values from the internal broker API.
/// </summary>
public sealed partial class SearchParameters : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public SearchParameters() { }
    internal SearchParameters(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.SearchParameters";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("System.Sooid Sooloos.Broker.Api.SearchParameters::ProfileId", (PropertyType)4),
        new TypeMember("string Sooloos.Broker.Api.SearchParameters::Terms", (PropertyType)20),
        new TypeMember("int Sooloos.Broker.Api.SearchParameters::MaxCount", (PropertyType)0),
        new TypeMember("bool Sooloos.Broker.Api.SearchParameters::IncludeHidden", (PropertyType)2),
        new TypeMember("string Sooloos.Broker.Api.SearchParameters::CancelKey", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.SearchParameters::IsInstantSearch", (PropertyType)2),
        new TypeMember("int Sooloos.Broker.Api.SearchParameters::MaxTopResultCount", (PropertyType)0),
        new TypeMember("int Sooloos.Broker.Api.SearchParameters::RequestTimeoutInMs", (PropertyType)0),
    ];
    private static readonly string[] s_memberTypes = ["System.Sooid", "string", "int", "bool", "string", "bool", "int", "int"];

    /// <summary>ProfileId as supplied by the Core; null before the property is populated.</summary>
    public byte[]? ProfileId { get => this.Read<byte[]?>("ProfileId"); init => this.Values["ProfileId"] = value; }
    /// <summary>Terms as supplied by the Core; null before the property is populated.</summary>
    public string? Terms { get => this.Read<string?>("Terms"); init => this.Values["Terms"] = value; }
    /// <summary>MaxCount as supplied by the Core; null before the property is populated.</summary>
    public int? MaxCount { get => this.Read<int?>("MaxCount"); init => this.Values["MaxCount"] = value; }
    /// <summary>IncludeHidden as supplied by the Core; null before the property is populated.</summary>
    public bool? IncludeHidden { get => this.Read<bool?>("IncludeHidden"); init => this.Values["IncludeHidden"] = value; }
    /// <summary>CancelKey as supplied by the Core; null before the property is populated.</summary>
    public string? CancelKey { get => this.Read<string?>("CancelKey"); init => this.Values["CancelKey"] = value; }
    /// <summary>IsInstantSearch as supplied by the Core; null before the property is populated.</summary>
    public bool? IsInstantSearch { get => this.Read<bool?>("IsInstantSearch"); init => this.Values["IsInstantSearch"] = value; }
    /// <summary>MaxTopResultCount as supplied by the Core; null before the property is populated.</summary>
    public int? MaxTopResultCount { get => this.Read<int?>("MaxTopResultCount"); init => this.Values["MaxTopResultCount"] = value; }
    /// <summary>RequestTimeoutInMs as supplied by the Core; null before the property is populated.</summary>
    public int? RequestTimeoutInMs { get => this.Read<int?>("RequestTimeoutInMs"); init => this.Values["RequestTimeoutInMs"] = value; }
}

/// <summary>
/// RaatServer values from the internal broker API.
/// </summary>
public sealed partial class RaatServer : RoonObject
{
    internal RaatServer(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.RaatServer";

    /// <summary>MachineId as supplied by the Core; null before the property is populated.</summary>
    public System.Guid? MachineId => this.Read<System.Guid?>("MachineId");
    /// <summary>Devices as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RaatServerAudioDevice>? Devices => this.Read<IReadOnlyList<RaatServerAudioDevice>?>("Devices");
}

/// <summary>
/// RaatServerAudioDevice values from the internal broker API.
/// </summary>
public sealed partial class RaatServerAudioDevice : AudioDevice
{
    internal RaatServerAudioDevice(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.RaatServerAudioDevice";

    /// <summary>LocalUniqueId as supplied by the Core; null before the property is populated.</summary>
    public string? LocalUniqueId => this.Read<string?>("LocalUniqueId");
}

/// <summary>
/// SqueezeboxAudioDevice values from the internal broker API.
/// </summary>
public sealed partial class SqueezeboxAudioDevice : AudioDevice
{
    internal SqueezeboxAudioDevice(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.SqueezeboxAudioDevice";

    /// <summary>Model as supplied by the Core; null before the property is populated.</summary>
    public string? Model => this.Read<string?>("Model");
    /// <summary>Uuid as supplied by the Core; null before the property is populated.</summary>
    public string? Uuid => this.Read<string?>("Uuid");
    /// <summary>MacAddress as supplied by the Core; null before the property is populated.</summary>
    public string? MacAddress => this.Read<string?>("MacAddress");
    /// <summary>IPAddress as supplied by the Core; null before the property is populated.</summary>
    public string? IPAddress => this.Read<string?>("IPAddress");
    /// <summary>MaxSampleRate as supplied by the Core; null before the property is populated.</summary>
    public int? MaxSampleRate => this.Read<int?>("MaxSampleRate");
    /// <summary>SupportsDsdStrategy as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsDsdStrategy => this.Read<bool?>("SupportsDsdStrategy");
    /// <summary>DsdStrategy as supplied by the Core; null before the property is populated.</summary>
    public DsdStrategy? DsdStrategy => this.Read<DsdStrategy?>("DsdStrategy");
    /// <summary>SupportsMaxSampleRateMultiplier as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsMaxSampleRateMultiplier => this.Read<bool?>("SupportsMaxSampleRateMultiplier");
    /// <summary>MaxSampleRateMultiplier as supplied by the Core; null before the property is populated.</summary>
    public int? MaxSampleRateMultiplier => this.Read<int?>("MaxSampleRateMultiplier");
    /// <summary>SupportsDisableVolume as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsDisableVolume => this.Read<bool?>("SupportsDisableVolume");
    /// <summary>DisableVolume as supplied by the Core; null before the property is populated.</summary>
    public bool? DisableVolume => this.Read<bool?>("DisableVolume");
    /// <summary>SupportsResyncDelay as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsResyncDelay => this.Read<bool?>("SupportsResyncDelay");
    /// <summary>ResyncDelay as supplied by the Core; null before the property is populated.</summary>
    public double? ResyncDelay => this.Read<double?>("ResyncDelay");
    /// <summary>SupportsUseFlacCompression as supplied by the Core; null before the property is populated.</summary>
    public bool? SupportsUseFlacCompression => this.Read<bool?>("SupportsUseFlacCompression");
    /// <summary>UseFlacCompression as supplied by the Core; null before the property is populated.</summary>
    public bool? UseFlacCompression => this.Read<bool?>("UseFlacCompression");
}

/// <summary>
/// SwimParameters values from the internal broker API.
/// </summary>
public sealed partial class SwimParameters : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public SwimParameters() { }
    internal SwimParameters(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.SwimParameters";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("System.Guid Sooloos.Broker.Api.SwimParameters::BrokerId", (PropertyType)3),
        new TypeMember("Sooloos.Broker.Api.SwimPriority Sooloos.Broker.Api.SwimParameters::Priority", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TrackBase> Sooloos.Broker.Api.SwimParameters::Tracks", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumBase> Sooloos.Broker.Api.SwimParameters::Albums", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerBase> Sooloos.Broker.Api.SwimParameters::Composers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerBase> Sooloos.Broker.Api.SwimParameters::Performers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.SwimParameters::Genres", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.SwimParameters::Labels", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagBase> Sooloos.Broker.Api.SwimParameters::Tags", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PlaylistBase> Sooloos.Broker.Api.SwimParameters::Playlists", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.MixBase> Sooloos.Broker.Api.SwimParameters::Mixes", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.WorkBase> Sooloos.Broker.Api.SwimParameters::Works", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformanceBase> Sooloos.Broker.Api.SwimParameters::Performances", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<System.Sooid> Sooloos.Broker.Api.SwimParameters::Sooids", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.SwimParameters::LimitToSeed", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.SwimParameters::LimitToLibrary", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.SwimParameters::PreplayTrackFromSeed", (PropertyType)2),
        new TypeMember("Sooloos.Broker.Api.AlbumQueryCriteria Sooloos.Broker.Api.SwimParameters::AlbumCriteria", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.PerformerQueryCriteria Sooloos.Broker.Api.SwimParameters::PerformerCriteria", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.PerformerQueryCriteria Sooloos.Broker.Api.SwimParameters::ComposerCriteria", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.WorkQueryCriteria Sooloos.Broker.Api.SwimParameters::WorkCriteria", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.TrackQueryCriteria Sooloos.Broker.Api.SwimParameters::TrackCriteria", (PropertyType)23),
        new TypeMember("bool? Sooloos.Broker.Api.SwimParameters::UseLocalGenres", (PropertyType)12),
        new TypeMember("bool? Sooloos.Broker.Api.SwimParameters::UseMetadataGenres", (PropertyType)12),
        new TypeMember("bool? Sooloos.Broker.Api.SwimParameters::IncludeHidden", (PropertyType)12),
    ];
    private static readonly string[] s_memberTypes = ["System.Guid", "Sooloos.Broker.Api.SwimPriority", "System.Collections.Generic.IList<Sooloos.Broker.Api.TrackBase>", "System.Collections.Generic.IList<Sooloos.Broker.Api.AlbumBase>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerBase>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerBase>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagBase>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PlaylistBase>", "System.Collections.Generic.IList<Sooloos.Broker.Api.MixBase>", "System.Collections.Generic.IList<Sooloos.Broker.Api.WorkBase>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformanceBase>", "System.Collections.Generic.IList<System.Sooid>", "bool", "bool", "bool", "Sooloos.Broker.Api.AlbumQueryCriteria", "Sooloos.Broker.Api.PerformerQueryCriteria", "Sooloos.Broker.Api.PerformerQueryCriteria", "Sooloos.Broker.Api.WorkQueryCriteria", "Sooloos.Broker.Api.TrackQueryCriteria", "bool?", "bool?", "bool?"];

    /// <summary>BrokerId as supplied by the Core; null before the property is populated.</summary>
    public Guid? BrokerId { get => this.Read<Guid?>("BrokerId"); init => this.Values["BrokerId"] = value; }
    /// <summary>Priority as supplied by the Core; null before the property is populated.</summary>
    public SwimPriority? Priority { get => this.Read<SwimPriority?>("Priority"); init => this.Values["Priority"] = value; }
    /// <summary>Tracks as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Tracks { get => this.Read<IReadOnlyList<RoonObject>?>("Tracks"); init => this.Values["Tracks"] = value; }
    /// <summary>Albums as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Albums { get => this.Read<IReadOnlyList<RoonObject>?>("Albums"); init => this.Values["Albums"] = value; }
    /// <summary>Composers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Composers { get => this.Read<IReadOnlyList<RoonObject>?>("Composers"); init => this.Values["Composers"] = value; }
    /// <summary>Performers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Performers { get => this.Read<IReadOnlyList<RoonObject>?>("Performers"); init => this.Values["Performers"] = value; }
    /// <summary>Genres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? Genres { get => this.Read<IReadOnlyList<string>?>("Genres"); init => this.Values["Genres"] = value; }
    /// <summary>Labels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? Labels { get => this.Read<IReadOnlyList<string>?>("Labels"); init => this.Values["Labels"] = value; }
    /// <summary>Tags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Tags { get => this.Read<IReadOnlyList<RoonObject>?>("Tags"); init => this.Values["Tags"] = value; }
    /// <summary>Playlists as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Playlists { get => this.Read<IReadOnlyList<RoonObject>?>("Playlists"); init => this.Values["Playlists"] = value; }
    /// <summary>Mixes as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Mixes { get => this.Read<IReadOnlyList<RoonObject>?>("Mixes"); init => this.Values["Mixes"] = value; }
    /// <summary>Works as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Works { get => this.Read<IReadOnlyList<RoonObject>?>("Works"); init => this.Values["Works"] = value; }
    /// <summary>Performances as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? Performances { get => this.Read<IReadOnlyList<RoonObject>?>("Performances"); init => this.Values["Performances"] = value; }
    /// <summary>Sooids as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<byte[]>? Sooids { get => this.Read<IReadOnlyList<byte[]>?>("Sooids"); init => this.Values["Sooids"] = value; }
    /// <summary>LimitToSeed as supplied by the Core; null before the property is populated.</summary>
    public bool? LimitToSeed { get => this.Read<bool?>("LimitToSeed"); init => this.Values["LimitToSeed"] = value; }
    /// <summary>LimitToLibrary as supplied by the Core; null before the property is populated.</summary>
    public bool? LimitToLibrary { get => this.Read<bool?>("LimitToLibrary"); init => this.Values["LimitToLibrary"] = value; }
    /// <summary>PreplayTrackFromSeed as supplied by the Core; null before the property is populated.</summary>
    public bool? PreplayTrackFromSeed { get => this.Read<bool?>("PreplayTrackFromSeed"); init => this.Values["PreplayTrackFromSeed"] = value; }
    /// <summary>AlbumCriteria as supplied by the Core; null before the property is populated.</summary>
    public AlbumQueryCriteria? AlbumCriteria { get => this.Read<AlbumQueryCriteria?>("AlbumCriteria"); init => this.Values["AlbumCriteria"] = value; }
    /// <summary>PerformerCriteria as supplied by the Core; null before the property is populated.</summary>
    public PerformerQueryCriteria? PerformerCriteria { get => this.Read<PerformerQueryCriteria?>("PerformerCriteria"); init => this.Values["PerformerCriteria"] = value; }
    /// <summary>ComposerCriteria as supplied by the Core; null before the property is populated.</summary>
    public PerformerQueryCriteria? ComposerCriteria { get => this.Read<PerformerQueryCriteria?>("ComposerCriteria"); init => this.Values["ComposerCriteria"] = value; }
    /// <summary>WorkCriteria as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? WorkCriteria { get => this.Read<RoonObject?>("WorkCriteria"); init => this.Values["WorkCriteria"] = value; }
    /// <summary>TrackCriteria as supplied by the Core; null before the property is populated.</summary>
    public TrackQueryCriteria? TrackCriteria { get => this.Read<TrackQueryCriteria?>("TrackCriteria"); init => this.Values["TrackCriteria"] = value; }
    /// <summary>UseLocalGenres as supplied by the Core; null before the property is populated.</summary>
    public bool? UseLocalGenres { get => this.Read<bool?>("UseLocalGenres"); init => this.Values["UseLocalGenres"] = value; }
    /// <summary>UseMetadataGenres as supplied by the Core; null before the property is populated.</summary>
    public bool? UseMetadataGenres { get => this.Read<bool?>("UseMetadataGenres"); init => this.Values["UseMetadataGenres"] = value; }
    /// <summary>IncludeHidden as supplied by the Core; null before the property is populated.</summary>
    public bool? IncludeHidden { get => this.Read<bool?>("IncludeHidden"); init => this.Values["IncludeHidden"] = value; }
}

/// <summary>
/// Tidal values from the internal broker API.
/// </summary>
public sealed partial class Tidal : RoonObject
{
    internal Tidal(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Tidal";

    /// <summary>LoginStatus as supplied by the Core; null before the property is populated.</summary>
    public LoginStatus? LoginStatus => this.Read<LoginStatus?>("LoginStatus");
}

/// <summary>
/// Track values from the internal broker API.
/// </summary>
public sealed partial class Track : RoonObject
{
    internal Track(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Track";

    /// <summary>TrackId as supplied by the Core; null before the property is populated.</summary>
    public long? TrackId => this.Read<long?>("TrackId");
    /// <summary>Title as supplied by the Core; null before the property is populated.</summary>
    public string? Title => this.Read<string?>("Title");
    /// <summary>Album as supplied by the Core; null before the property is populated.</summary>
    public AlbumLite? Album => this.Read<AlbumLite?>("Album");
    /// <summary>LengthSeconds as supplied by the Core; null before the property is populated.</summary>
    public int? LengthSeconds => this.Read<int?>("LengthSeconds");
    /// <summary>TrackNumber as supplied by the Core; null before the property is populated.</summary>
    public int? TrackNumber => this.Read<int?>("TrackNumber");
    /// <summary>MediaNumber as supplied by the Core; null before the property is populated.</summary>
    public int? MediaNumber => this.Read<int?>("MediaNumber");
    /// <summary>IsPlayable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsPlayable => this.Read<bool?>("IsPlayable");
    /// <summary>IsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsAvailable => this.Read<bool?>("IsAvailable");
    /// <summary>Format as supplied by the Core; null before the property is populated.</summary>
    public string? Format => this.Read<string?>("Format");
    /// <summary>FileFormat as supplied by the Core; null before the property is populated.</summary>
    public string? FileFormat => this.Read<string?>("FileFormat");
    /// <summary>SampleRate as supplied by the Core; null before the property is populated.</summary>
    public int? SampleRate => this.Read<int?>("SampleRate");
    /// <summary>BitDepth as supplied by the Core; null before the property is populated.</summary>
    public int? BitDepth => this.Read<int?>("BitDepth");
    /// <summary>Channels as supplied by the Core; null before the property is populated.</summary>
    public int? Channels => this.Read<int?>("Channels");
}

/// <summary>
/// TrackLite values from the internal broker API.
/// </summary>
public sealed partial class TrackLite : RoonObject
{
    internal TrackLite(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.TrackLite";

    /// <summary>TrackId as supplied by the Core; null before the property is populated.</summary>
    public long? TrackId => this.Read<long?>("TrackId");
    /// <summary>Title as supplied by the Core; null before the property is populated.</summary>
    public string? Title => this.Read<string?>("Title");
    /// <summary>Album as supplied by the Core; null before the property is populated.</summary>
    public AlbumLite? Album => this.Read<AlbumLite?>("Album");
    /// <summary>LengthSeconds as supplied by the Core; null before the property is populated.</summary>
    public int? LengthSeconds => this.Read<int?>("LengthSeconds");
    /// <summary>TrackNumber as supplied by the Core; null before the property is populated.</summary>
    public int? TrackNumber => this.Read<int?>("TrackNumber");
    /// <summary>MediaNumber as supplied by the Core; null before the property is populated.</summary>
    public int? MediaNumber => this.Read<int?>("MediaNumber");
    /// <summary>IsPlayable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsPlayable => this.Read<bool?>("IsPlayable");
    /// <summary>IsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? IsAvailable => this.Read<bool?>("IsAvailable");
    /// <summary>Format as supplied by the Core; null before the property is populated.</summary>
    public string? Format => this.Read<string?>("Format");
    /// <summary>FileFormat as supplied by the Core; null before the property is populated.</summary>
    public string? FileFormat => this.Read<string?>("FileFormat");
    /// <summary>SampleRate as supplied by the Core; null before the property is populated.</summary>
    public int? SampleRate => this.Read<int?>("SampleRate");
    /// <summary>BitDepth as supplied by the Core; null before the property is populated.</summary>
    public int? BitDepth => this.Read<int?>("BitDepth");
    /// <summary>Channels as supplied by the Core; null before the property is populated.</summary>
    public int? Channels => this.Read<int?>("Channels");
    /// <summary>Source as supplied by the Core; null before the property is populated.</summary>
    public MediaSource? Source => this.Read<MediaSource?>("Source");
}

/// <summary>
/// TrackLiteVersions values from the internal broker API.
/// </summary>
public sealed partial class TrackLiteVersions : RoonObject
{
    internal TrackLiteVersions(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.TrackLiteVersions";

    /// <summary>Tracks as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<TrackLite>? Tracks => this.Read<IReadOnlyList<TrackLite>?>("Tracks");
}

/// <summary>
/// TrackQueryCriteria values from the internal broker API.
/// </summary>
public sealed partial class TrackQueryCriteria : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public TrackQueryCriteria() { }
    internal TrackQueryCriteria(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.TrackQueryCriteria";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::UiLanguage", (PropertyType)20),
        new TypeMember("Sooloos.Broker.Api.TrackQueryOrdering Sooloos.Broker.Api.TrackQueryCriteria::Ordering", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::TextFilter", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::TextFilterIgnoresMainPerformer", (PropertyType)2),
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::TrackTitleTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::AlbumTitleTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::AlbumPerformedByTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::TrackMainPerformerTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::TrackComposerTextFilter", (PropertyType)20),
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::PathTextFilter", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequiresMissingItems", (PropertyType)2),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.TrackQueryCriteria::MainPerformersMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::RequireMainPerformers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeMainPerformers", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.TrackQueryCriteria::PerformersMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::RequirePerformers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::ExcludePerformers", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.TrackQueryCriteria::ProductionMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::RequireProduction", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeProduction", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.TrackQueryCriteria::ComposersMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::RequireComposers", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeComposers", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.TrackQueryCriteria::ConductorsMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::RequireConductors", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeConductors", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite> Sooloos.Broker.Api.TrackQueryCriteria::RequireTags", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeTags", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.Location> Sooloos.Broker.Api.TrackQueryCriteria::RequireLocations", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.Location> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeLocations", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.TrackQueryCriteria::LabelsMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.TrackQueryCriteria::RequireLabels", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeLabels", (PropertyType)23),
        new TypeMember("Sooloos.Broker.Api.CriteriaMode Sooloos.Broker.Api.TrackQueryCriteria::GenresMode", (PropertyType)9),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.TrackQueryCriteria::RequireGenres", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeGenres", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite> Sooloos.Broker.Api.TrackQueryCriteria::RequireGenreObjects", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeGenreObjects", (PropertyType)23),
        new TypeMember("Sooloos.NullDate Sooloos.Broker.Api.TrackQueryCriteria::MinDate", (PropertyType)23),
        new TypeMember("Sooloos.NullDate Sooloos.Broker.Api.TrackQueryCriteria::MaxDate", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::InvertDateRange", (PropertyType)2),
        new TypeMember("Sooloos.NullDate Sooloos.Broker.Api.TrackQueryCriteria::MinImportDate", (PropertyType)23),
        new TypeMember("Sooloos.NullDate Sooloos.Broker.Api.TrackQueryCriteria::MaxImportDate", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::InvertImportDateRange", (PropertyType)2),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::RequirePlayedInLastNDays", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::ExcludePlayedInLastNDays", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::RequireImportedInLastNDays", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::ExcludeImportedInLastNDays", (PropertyType)10),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.TrackQueryCriteria::RequireRatings", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeRatings", (PropertyType)23),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsFavorite", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsFavorite", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsBanned", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsBanned", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsBannedAlbum", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsBannedAlbum", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsPick", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsPick", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireHasLyrics", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeHasLyrics", (PropertyType)2),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::RequireInTheMostPlayedN", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::ExcludeInTheMostPlayedN", (PropertyType)10),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::IncludeHidden", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireHidden", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsLive", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsLive", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsTidal", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsTidal", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsQobuz", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsQobuz", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsLossy", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsLossy", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsLossless", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsLossless", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsMQA", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsMQA", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsLocal", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsLocal", (PropertyType)2),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::MinPlayCount", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::MaxPlayCount", (PropertyType)10),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsExportSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsExportSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsDownloadSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsDownloadSupported", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsAvailable", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsAvailable", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.TrackQueryCriteria::RequireSampleRates", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeSampleRates", (PropertyType)23),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::MinLossyBitRate", (PropertyType)10),
        new TypeMember("int? Sooloos.Broker.Api.TrackQueryCriteria::MaxLossyBitRate", (PropertyType)10),
        new TypeMember("double? Sooloos.Broker.Api.TrackQueryCriteria::MinLoudnessRange", (PropertyType)15),
        new TypeMember("double? Sooloos.Broker.Api.TrackQueryCriteria::MaxLoudnessRange", (PropertyType)15),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.TrackQueryCriteria::RequireBitsPerSample", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<int> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeBitsPerSample", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.TrackQueryCriteria::RequireChannelLayout", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeChannelLayout", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.FileFormat> Sooloos.Broker.Api.TrackQueryCriteria::RequireFileFormats", (PropertyType)23),
        new TypeMember("System.Collections.Generic.IList<Sooloos.Broker.Api.FileFormat> Sooloos.Broker.Api.TrackQueryCriteria::ExcludeFileFormats", (PropertyType)23),
        new TypeMember("string Sooloos.Broker.Api.TrackQueryCriteria::RequireInDirectory", (PropertyType)20),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsIdentified", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsIdentified", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::RequireIsCorrupt", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryCriteria::ExcludeIsCorrupt", (PropertyType)2),
        new TypeMember("System.Collections.Generic.IList<string> Sooloos.Broker.Api.TrackQueryCriteria::LanguagePreferences", (PropertyType)23),
    ];
    private static readonly string[] s_memberTypes = ["string", "Sooloos.Broker.Api.TrackQueryOrdering", "string", "bool", "string", "string", "string", "string", "string", "string", "bool", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.PerformerLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.TagLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.Location>", "System.Collections.Generic.IList<Sooloos.Broker.Api.Location>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "Sooloos.Broker.Api.CriteriaMode", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite>", "System.Collections.Generic.IList<Sooloos.Broker.Api.GenreLite>", "Sooloos.NullDate", "Sooloos.NullDate", "bool", "Sooloos.NullDate", "Sooloos.NullDate", "bool", "int?", "int?", "int?", "int?", "System.Collections.Generic.IList<int>", "System.Collections.Generic.IList<int>", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "int?", "int?", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "bool", "int?", "int?", "bool", "bool", "bool", "bool", "bool", "bool", "System.Collections.Generic.IList<int>", "System.Collections.Generic.IList<int>", "int?", "int?", "double?", "double?", "System.Collections.Generic.IList<int>", "System.Collections.Generic.IList<int>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<string>", "System.Collections.Generic.IList<Sooloos.Broker.Api.FileFormat>", "System.Collections.Generic.IList<Sooloos.Broker.Api.FileFormat>", "string", "bool", "bool", "bool", "bool", "System.Collections.Generic.IList<string>"];

    /// <summary>UiLanguage as supplied by the Core; null before the property is populated.</summary>
    public string? UiLanguage { get => this.Read<string?>("UiLanguage"); init => this.Values["UiLanguage"] = value; }
    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public TrackQueryOrdering? Ordering { get => this.Read<TrackQueryOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>TextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TextFilter { get => this.Read<string?>("TextFilter"); init => this.Values["TextFilter"] = value; }
    /// <summary>TextFilterIgnoresMainPerformer as supplied by the Core; null before the property is populated.</summary>
    public bool? TextFilterIgnoresMainPerformer { get => this.Read<bool?>("TextFilterIgnoresMainPerformer"); init => this.Values["TextFilterIgnoresMainPerformer"] = value; }
    /// <summary>TrackTitleTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TrackTitleTextFilter { get => this.Read<string?>("TrackTitleTextFilter"); init => this.Values["TrackTitleTextFilter"] = value; }
    /// <summary>AlbumTitleTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? AlbumTitleTextFilter { get => this.Read<string?>("AlbumTitleTextFilter"); init => this.Values["AlbumTitleTextFilter"] = value; }
    /// <summary>AlbumPerformedByTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? AlbumPerformedByTextFilter { get => this.Read<string?>("AlbumPerformedByTextFilter"); init => this.Values["AlbumPerformedByTextFilter"] = value; }
    /// <summary>TrackMainPerformerTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TrackMainPerformerTextFilter { get => this.Read<string?>("TrackMainPerformerTextFilter"); init => this.Values["TrackMainPerformerTextFilter"] = value; }
    /// <summary>TrackComposerTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? TrackComposerTextFilter { get => this.Read<string?>("TrackComposerTextFilter"); init => this.Values["TrackComposerTextFilter"] = value; }
    /// <summary>PathTextFilter as supplied by the Core; null before the property is populated.</summary>
    public string? PathTextFilter { get => this.Read<string?>("PathTextFilter"); init => this.Values["PathTextFilter"] = value; }
    /// <summary>RequiresMissingItems as supplied by the Core; null before the property is populated.</summary>
    public bool? RequiresMissingItems { get => this.Read<bool?>("RequiresMissingItems"); init => this.Values["RequiresMissingItems"] = value; }
    /// <summary>MainPerformersMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? MainPerformersMode { get => this.Read<CriteriaMode?>("MainPerformersMode"); init => this.Values["MainPerformersMode"] = value; }
    /// <summary>RequireMainPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireMainPerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireMainPerformers"); init => this.Values["RequireMainPerformers"] = value; }
    /// <summary>ExcludeMainPerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeMainPerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeMainPerformers"); init => this.Values["ExcludeMainPerformers"] = value; }
    /// <summary>PerformersMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? PerformersMode { get => this.Read<CriteriaMode?>("PerformersMode"); init => this.Values["PerformersMode"] = value; }
    /// <summary>RequirePerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequirePerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("RequirePerformers"); init => this.Values["RequirePerformers"] = value; }
    /// <summary>ExcludePerformers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludePerformers { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludePerformers"); init => this.Values["ExcludePerformers"] = value; }
    /// <summary>ProductionMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? ProductionMode { get => this.Read<CriteriaMode?>("ProductionMode"); init => this.Values["ProductionMode"] = value; }
    /// <summary>RequireProduction as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireProduction { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireProduction"); init => this.Values["RequireProduction"] = value; }
    /// <summary>ExcludeProduction as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeProduction { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeProduction"); init => this.Values["ExcludeProduction"] = value; }
    /// <summary>ComposersMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? ComposersMode { get => this.Read<CriteriaMode?>("ComposersMode"); init => this.Values["ComposersMode"] = value; }
    /// <summary>RequireComposers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireComposers { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireComposers"); init => this.Values["RequireComposers"] = value; }
    /// <summary>ExcludeComposers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeComposers { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeComposers"); init => this.Values["ExcludeComposers"] = value; }
    /// <summary>ConductorsMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? ConductorsMode { get => this.Read<CriteriaMode?>("ConductorsMode"); init => this.Values["ConductorsMode"] = value; }
    /// <summary>RequireConductors as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? RequireConductors { get => this.Read<IReadOnlyList<PerformerLite>?>("RequireConductors"); init => this.Values["RequireConductors"] = value; }
    /// <summary>ExcludeConductors as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? ExcludeConductors { get => this.Read<IReadOnlyList<PerformerLite>?>("ExcludeConductors"); init => this.Values["ExcludeConductors"] = value; }
    /// <summary>RequireTags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? RequireTags { get => this.Read<IReadOnlyList<RoonObject>?>("RequireTags"); init => this.Values["RequireTags"] = value; }
    /// <summary>ExcludeTags as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? ExcludeTags { get => this.Read<IReadOnlyList<RoonObject>?>("ExcludeTags"); init => this.Values["ExcludeTags"] = value; }
    /// <summary>RequireLocations as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? RequireLocations { get => this.Read<IReadOnlyList<RoonObject>?>("RequireLocations"); init => this.Values["RequireLocations"] = value; }
    /// <summary>ExcludeLocations as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RoonObject>? ExcludeLocations { get => this.Read<IReadOnlyList<RoonObject>?>("ExcludeLocations"); init => this.Values["ExcludeLocations"] = value; }
    /// <summary>LabelsMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? LabelsMode { get => this.Read<CriteriaMode?>("LabelsMode"); init => this.Values["LabelsMode"] = value; }
    /// <summary>RequireLabels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireLabels { get => this.Read<IReadOnlyList<string>?>("RequireLabels"); init => this.Values["RequireLabels"] = value; }
    /// <summary>ExcludeLabels as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeLabels { get => this.Read<IReadOnlyList<string>?>("ExcludeLabels"); init => this.Values["ExcludeLabels"] = value; }
    /// <summary>GenresMode as supplied by the Core; null before the property is populated.</summary>
    public CriteriaMode? GenresMode { get => this.Read<CriteriaMode?>("GenresMode"); init => this.Values["GenresMode"] = value; }
    /// <summary>RequireGenres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireGenres { get => this.Read<IReadOnlyList<string>?>("RequireGenres"); init => this.Values["RequireGenres"] = value; }
    /// <summary>ExcludeGenres as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeGenres { get => this.Read<IReadOnlyList<string>?>("ExcludeGenres"); init => this.Values["ExcludeGenres"] = value; }
    /// <summary>RequireGenreObjects as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<GenreLite>? RequireGenreObjects { get => this.Read<IReadOnlyList<GenreLite>?>("RequireGenreObjects"); init => this.Values["RequireGenreObjects"] = value; }
    /// <summary>ExcludeGenreObjects as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<GenreLite>? ExcludeGenreObjects { get => this.Read<IReadOnlyList<GenreLite>?>("ExcludeGenreObjects"); init => this.Values["ExcludeGenreObjects"] = value; }
    /// <summary>MinDate as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? MinDate { get => this.Read<RoonObject?>("MinDate"); init => this.Values["MinDate"] = value; }
    /// <summary>MaxDate as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? MaxDate { get => this.Read<RoonObject?>("MaxDate"); init => this.Values["MaxDate"] = value; }
    /// <summary>InvertDateRange as supplied by the Core; null before the property is populated.</summary>
    public bool? InvertDateRange { get => this.Read<bool?>("InvertDateRange"); init => this.Values["InvertDateRange"] = value; }
    /// <summary>MinImportDate as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? MinImportDate { get => this.Read<RoonObject?>("MinImportDate"); init => this.Values["MinImportDate"] = value; }
    /// <summary>MaxImportDate as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? MaxImportDate { get => this.Read<RoonObject?>("MaxImportDate"); init => this.Values["MaxImportDate"] = value; }
    /// <summary>InvertImportDateRange as supplied by the Core; null before the property is populated.</summary>
    public bool? InvertImportDateRange { get => this.Read<bool?>("InvertImportDateRange"); init => this.Values["InvertImportDateRange"] = value; }
    /// <summary>RequirePlayedInLastNDays as supplied by the Core; null before the property is populated.</summary>
    public int? RequirePlayedInLastNDays { get => this.Read<int?>("RequirePlayedInLastNDays"); init => this.Values["RequirePlayedInLastNDays"] = value; }
    /// <summary>ExcludePlayedInLastNDays as supplied by the Core; null before the property is populated.</summary>
    public int? ExcludePlayedInLastNDays { get => this.Read<int?>("ExcludePlayedInLastNDays"); init => this.Values["ExcludePlayedInLastNDays"] = value; }
    /// <summary>RequireImportedInLastNDays as supplied by the Core; null before the property is populated.</summary>
    public int? RequireImportedInLastNDays { get => this.Read<int?>("RequireImportedInLastNDays"); init => this.Values["RequireImportedInLastNDays"] = value; }
    /// <summary>ExcludeImportedInLastNDays as supplied by the Core; null before the property is populated.</summary>
    public int? ExcludeImportedInLastNDays { get => this.Read<int?>("ExcludeImportedInLastNDays"); init => this.Values["ExcludeImportedInLastNDays"] = value; }
    /// <summary>RequireRatings as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? RequireRatings { get => this.Read<IReadOnlyList<int>?>("RequireRatings"); init => this.Values["RequireRatings"] = value; }
    /// <summary>ExcludeRatings as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? ExcludeRatings { get => this.Read<IReadOnlyList<int>?>("ExcludeRatings"); init => this.Values["ExcludeRatings"] = value; }
    /// <summary>RequireIsFavorite as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsFavorite { get => this.Read<bool?>("RequireIsFavorite"); init => this.Values["RequireIsFavorite"] = value; }
    /// <summary>ExcludeIsFavorite as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsFavorite { get => this.Read<bool?>("ExcludeIsFavorite"); init => this.Values["ExcludeIsFavorite"] = value; }
    /// <summary>RequireIsBanned as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsBanned { get => this.Read<bool?>("RequireIsBanned"); init => this.Values["RequireIsBanned"] = value; }
    /// <summary>ExcludeIsBanned as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsBanned { get => this.Read<bool?>("ExcludeIsBanned"); init => this.Values["ExcludeIsBanned"] = value; }
    /// <summary>RequireIsBannedAlbum as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsBannedAlbum { get => this.Read<bool?>("RequireIsBannedAlbum"); init => this.Values["RequireIsBannedAlbum"] = value; }
    /// <summary>ExcludeIsBannedAlbum as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsBannedAlbum { get => this.Read<bool?>("ExcludeIsBannedAlbum"); init => this.Values["ExcludeIsBannedAlbum"] = value; }
    /// <summary>RequireIsPick as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsPick { get => this.Read<bool?>("RequireIsPick"); init => this.Values["RequireIsPick"] = value; }
    /// <summary>ExcludeIsPick as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsPick { get => this.Read<bool?>("ExcludeIsPick"); init => this.Values["ExcludeIsPick"] = value; }
    /// <summary>RequireHasLyrics as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHasLyrics { get => this.Read<bool?>("RequireHasLyrics"); init => this.Values["RequireHasLyrics"] = value; }
    /// <summary>ExcludeHasLyrics as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeHasLyrics { get => this.Read<bool?>("ExcludeHasLyrics"); init => this.Values["ExcludeHasLyrics"] = value; }
    /// <summary>RequireInTheMostPlayedN as supplied by the Core; null before the property is populated.</summary>
    public int? RequireInTheMostPlayedN { get => this.Read<int?>("RequireInTheMostPlayedN"); init => this.Values["RequireInTheMostPlayedN"] = value; }
    /// <summary>ExcludeInTheMostPlayedN as supplied by the Core; null before the property is populated.</summary>
    public int? ExcludeInTheMostPlayedN { get => this.Read<int?>("ExcludeInTheMostPlayedN"); init => this.Values["ExcludeInTheMostPlayedN"] = value; }
    /// <summary>IncludeHidden as supplied by the Core; null before the property is populated.</summary>
    public bool? IncludeHidden { get => this.Read<bool?>("IncludeHidden"); init => this.Values["IncludeHidden"] = value; }
    /// <summary>RequireHidden as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireHidden { get => this.Read<bool?>("RequireHidden"); init => this.Values["RequireHidden"] = value; }
    /// <summary>RequireIsLive as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsLive { get => this.Read<bool?>("RequireIsLive"); init => this.Values["RequireIsLive"] = value; }
    /// <summary>ExcludeIsLive as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsLive { get => this.Read<bool?>("ExcludeIsLive"); init => this.Values["ExcludeIsLive"] = value; }
    /// <summary>RequireIsTidal as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsTidal { get => this.Read<bool?>("RequireIsTidal"); init => this.Values["RequireIsTidal"] = value; }
    /// <summary>ExcludeIsTidal as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsTidal { get => this.Read<bool?>("ExcludeIsTidal"); init => this.Values["ExcludeIsTidal"] = value; }
    /// <summary>RequireIsQobuz as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsQobuz { get => this.Read<bool?>("RequireIsQobuz"); init => this.Values["RequireIsQobuz"] = value; }
    /// <summary>ExcludeIsQobuz as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsQobuz { get => this.Read<bool?>("ExcludeIsQobuz"); init => this.Values["ExcludeIsQobuz"] = value; }
    /// <summary>RequireIsLossy as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsLossy { get => this.Read<bool?>("RequireIsLossy"); init => this.Values["RequireIsLossy"] = value; }
    /// <summary>ExcludeIsLossy as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsLossy { get => this.Read<bool?>("ExcludeIsLossy"); init => this.Values["ExcludeIsLossy"] = value; }
    /// <summary>RequireIsLossless as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsLossless { get => this.Read<bool?>("RequireIsLossless"); init => this.Values["RequireIsLossless"] = value; }
    /// <summary>ExcludeIsLossless as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsLossless { get => this.Read<bool?>("ExcludeIsLossless"); init => this.Values["ExcludeIsLossless"] = value; }
    /// <summary>RequireIsMQA as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsMQA { get => this.Read<bool?>("RequireIsMQA"); init => this.Values["RequireIsMQA"] = value; }
    /// <summary>ExcludeIsMQA as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsMQA { get => this.Read<bool?>("ExcludeIsMQA"); init => this.Values["ExcludeIsMQA"] = value; }
    /// <summary>RequireIsLocal as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsLocal { get => this.Read<bool?>("RequireIsLocal"); init => this.Values["RequireIsLocal"] = value; }
    /// <summary>ExcludeIsLocal as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsLocal { get => this.Read<bool?>("ExcludeIsLocal"); init => this.Values["ExcludeIsLocal"] = value; }
    /// <summary>MinPlayCount as supplied by the Core; null before the property is populated.</summary>
    public int? MinPlayCount { get => this.Read<int?>("MinPlayCount"); init => this.Values["MinPlayCount"] = value; }
    /// <summary>MaxPlayCount as supplied by the Core; null before the property is populated.</summary>
    public int? MaxPlayCount { get => this.Read<int?>("MaxPlayCount"); init => this.Values["MaxPlayCount"] = value; }
    /// <summary>RequireIsExportSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsExportSupported { get => this.Read<bool?>("RequireIsExportSupported"); init => this.Values["RequireIsExportSupported"] = value; }
    /// <summary>ExcludeIsExportSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsExportSupported { get => this.Read<bool?>("ExcludeIsExportSupported"); init => this.Values["ExcludeIsExportSupported"] = value; }
    /// <summary>RequireIsDownloadSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsDownloadSupported { get => this.Read<bool?>("RequireIsDownloadSupported"); init => this.Values["RequireIsDownloadSupported"] = value; }
    /// <summary>ExcludeIsDownloadSupported as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsDownloadSupported { get => this.Read<bool?>("ExcludeIsDownloadSupported"); init => this.Values["ExcludeIsDownloadSupported"] = value; }
    /// <summary>RequireIsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsAvailable { get => this.Read<bool?>("RequireIsAvailable"); init => this.Values["RequireIsAvailable"] = value; }
    /// <summary>ExcludeIsAvailable as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsAvailable { get => this.Read<bool?>("ExcludeIsAvailable"); init => this.Values["ExcludeIsAvailable"] = value; }
    /// <summary>RequireSampleRates as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? RequireSampleRates { get => this.Read<IReadOnlyList<int>?>("RequireSampleRates"); init => this.Values["RequireSampleRates"] = value; }
    /// <summary>ExcludeSampleRates as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? ExcludeSampleRates { get => this.Read<IReadOnlyList<int>?>("ExcludeSampleRates"); init => this.Values["ExcludeSampleRates"] = value; }
    /// <summary>MinLossyBitRate as supplied by the Core; null before the property is populated.</summary>
    public int? MinLossyBitRate { get => this.Read<int?>("MinLossyBitRate"); init => this.Values["MinLossyBitRate"] = value; }
    /// <summary>MaxLossyBitRate as supplied by the Core; null before the property is populated.</summary>
    public int? MaxLossyBitRate { get => this.Read<int?>("MaxLossyBitRate"); init => this.Values["MaxLossyBitRate"] = value; }
    /// <summary>MinLoudnessRange as supplied by the Core; null before the property is populated.</summary>
    public double? MinLoudnessRange { get => this.Read<double?>("MinLoudnessRange"); init => this.Values["MinLoudnessRange"] = value; }
    /// <summary>MaxLoudnessRange as supplied by the Core; null before the property is populated.</summary>
    public double? MaxLoudnessRange { get => this.Read<double?>("MaxLoudnessRange"); init => this.Values["MaxLoudnessRange"] = value; }
    /// <summary>RequireBitsPerSample as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? RequireBitsPerSample { get => this.Read<IReadOnlyList<int>?>("RequireBitsPerSample"); init => this.Values["RequireBitsPerSample"] = value; }
    /// <summary>ExcludeBitsPerSample as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<int>? ExcludeBitsPerSample { get => this.Read<IReadOnlyList<int>?>("ExcludeBitsPerSample"); init => this.Values["ExcludeBitsPerSample"] = value; }
    /// <summary>RequireChannelLayout as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? RequireChannelLayout { get => this.Read<IReadOnlyList<string>?>("RequireChannelLayout"); init => this.Values["RequireChannelLayout"] = value; }
    /// <summary>ExcludeChannelLayout as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? ExcludeChannelLayout { get => this.Read<IReadOnlyList<string>?>("ExcludeChannelLayout"); init => this.Values["ExcludeChannelLayout"] = value; }
    /// <summary>RequireFileFormats as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<FileFormat>? RequireFileFormats { get => this.Read<IReadOnlyList<FileFormat>?>("RequireFileFormats"); init => this.Values["RequireFileFormats"] = value; }
    /// <summary>ExcludeFileFormats as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<FileFormat>? ExcludeFileFormats { get => this.Read<IReadOnlyList<FileFormat>?>("ExcludeFileFormats"); init => this.Values["ExcludeFileFormats"] = value; }
    /// <summary>RequireInDirectory as supplied by the Core; null before the property is populated.</summary>
    public string? RequireInDirectory { get => this.Read<string?>("RequireInDirectory"); init => this.Values["RequireInDirectory"] = value; }
    /// <summary>RequireIsIdentified as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsIdentified { get => this.Read<bool?>("RequireIsIdentified"); init => this.Values["RequireIsIdentified"] = value; }
    /// <summary>ExcludeIsIdentified as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsIdentified { get => this.Read<bool?>("ExcludeIsIdentified"); init => this.Values["ExcludeIsIdentified"] = value; }
    /// <summary>RequireIsCorrupt as supplied by the Core; null before the property is populated.</summary>
    public bool? RequireIsCorrupt { get => this.Read<bool?>("RequireIsCorrupt"); init => this.Values["RequireIsCorrupt"] = value; }
    /// <summary>ExcludeIsCorrupt as supplied by the Core; null before the property is populated.</summary>
    public bool? ExcludeIsCorrupt { get => this.Read<bool?>("ExcludeIsCorrupt"); init => this.Values["ExcludeIsCorrupt"] = value; }
    /// <summary>LanguagePreferences as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<string>? LanguagePreferences { get => this.Read<IReadOnlyList<string>?>("LanguagePreferences"); init => this.Values["LanguagePreferences"] = value; }
}

/// <summary>
/// TrackQueryOrdering values from the internal broker API.
/// </summary>
public sealed partial class TrackQueryOrdering : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public TrackQueryOrdering() { }
    internal TrackQueryOrdering(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.TrackQueryOrdering";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("Sooloos.Broker.Api.TrackOrdering Sooloos.Broker.Api.TrackQueryOrdering::Ordering", (PropertyType)9),
        new TypeMember("Sooloos.Broker.Api.OrderingDirection Sooloos.Broker.Api.TrackQueryOrdering::Direction", (PropertyType)9),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryOrdering::OrderByLastFirstName", (PropertyType)2),
        new TypeMember("bool Sooloos.Broker.Api.TrackQueryOrdering::OrderComposersByLastFirstName", (PropertyType)2),
        new TypeMember("Sooloos.Broker.Api.AlbumDatePreference Sooloos.Broker.Api.TrackQueryOrdering::AlbumDatePreference", (PropertyType)9),
        new TypeMember("int Sooloos.Broker.Api.TrackQueryOrdering::RandomSeed", (PropertyType)0),
    ];
    private static readonly string[] s_memberTypes = ["Sooloos.Broker.Api.TrackOrdering", "Sooloos.Broker.Api.OrderingDirection", "bool", "bool", "Sooloos.Broker.Api.AlbumDatePreference", "int"];

    /// <summary>Ordering as supplied by the Core; null before the property is populated.</summary>
    public TrackOrdering? Ordering { get => this.Read<TrackOrdering?>("Ordering"); init => this.Values["Ordering"] = value; }
    /// <summary>Direction as supplied by the Core; null before the property is populated.</summary>
    public OrderingDirection? Direction { get => this.Read<OrderingDirection?>("Direction"); init => this.Values["Direction"] = value; }
    /// <summary>OrderByLastFirstName as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderByLastFirstName { get => this.Read<bool?>("OrderByLastFirstName"); init => this.Values["OrderByLastFirstName"] = value; }
    /// <summary>OrderComposersByLastFirstName as supplied by the Core; null before the property is populated.</summary>
    public bool? OrderComposersByLastFirstName { get => this.Read<bool?>("OrderComposersByLastFirstName"); init => this.Values["OrderComposersByLastFirstName"] = value; }
    /// <summary>AlbumDatePreference as supplied by the Core; null before the property is populated.</summary>
    public AlbumDatePreference? AlbumDatePreference { get => this.Read<AlbumDatePreference?>("AlbumDatePreference"); init => this.Values["AlbumDatePreference"] = value; }
    /// <summary>RandomSeed as supplied by the Core; null before the property is populated.</summary>
    public int? RandomSeed { get => this.Read<int?>("RandomSeed"); init => this.Values["RandomSeed"] = value; }
}

/// <summary>
/// Transport values from the internal broker API.
/// </summary>
public sealed partial class Transport : RoonObject
{
    internal Transport(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Transport";

    /// <summary>Zones as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Zone>? Zones => this.Read<IReadOnlyList<Zone>?>("Zones");
    /// <summary>Endpoints as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Endpoint>? Endpoints => this.Read<IReadOnlyList<Endpoint>?>("Endpoints");
    /// <summary>RaatServers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<RaatServer>? RaatServers => this.Read<IReadOnlyList<RaatServer>?>("RaatServers");
    /// <summary>SqueezeboxAudioDevices as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<SqueezeboxAudioDevice>? SqueezeboxAudioDevices => this.Read<IReadOnlyList<SqueezeboxAudioDevice>?>("SqueezeboxAudioDevices");
}

/// <summary>
/// TransportItem values from the internal broker API.
/// </summary>
public sealed partial class TransportItem : RoonObject
{
    internal TransportItem(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.TransportItem";

    /// <summary>TransportItemId as supplied by the Core; null before the property is populated.</summary>
    public long? TransportItemId => this.Read<long?>("TransportItemId");
    /// <summary>Tracks as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<TransportTrack>? Tracks => this.Read<IReadOnlyList<TransportTrack>?>("Tracks");
    /// <summary>IsCurrent as supplied by the Core; null before the property is populated.</summary>
    public bool? IsCurrent => this.Read<bool?>("IsCurrent");
    /// <summary>IsFromSwim as supplied by the Core; null before the property is populated.</summary>
    public bool? IsFromSwim => this.Read<bool?>("IsFromSwim");
}

/// <summary>
/// TransportTrack values from the internal broker API.
/// </summary>
public sealed partial class TransportTrack : RoonObject
{
    internal TransportTrack(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.TransportTrack";

    /// <summary>ProfileId as supplied by the Core; null before the property is populated.</summary>
    public byte[]? ProfileId => this.Read<byte[]?>("ProfileId");
    /// <summary>Track as supplied by the Core; null before the property is populated.</summary>
    public TrackLite? Track => this.Read<TrackLite?>("Track");
    /// <summary>IsCurrent as supplied by the Core; null before the property is populated.</summary>
    public bool? IsCurrent => this.Read<bool?>("IsCurrent");
    /// <summary>PlaylistItemId as supplied by the Core; null before the property is populated.</summary>
    public long? PlaylistItemId => this.Read<long?>("PlaylistItemId");
    /// <summary>LastPlayed as supplied by the Core; null before the property is populated.</summary>
    public DateTime? LastPlayed => this.Read<DateTime?>("LastPlayed");
    /// <summary>SecondsPlayed as supplied by the Core; null before the property is populated.</summary>
    public int? SecondsPlayed => this.Read<int?>("SecondsPlayed");
}

/// <summary>
/// UnifiedSearchResults values from the internal broker API.
/// </summary>
public sealed partial class UnifiedSearchResults : RoonObject
{
    internal UnifiedSearchResults(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.UnifiedSearchResults";

    /// <summary>Performers as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<PerformerLite>? Performers => this.Read<IReadOnlyList<PerformerLite>?>("Performers");
    /// <summary>Albums as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<AlbumLiteVersions>? Albums => this.Read<IReadOnlyList<AlbumLiteVersions>?>("Albums");
    /// <summary>Tracks as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<TrackLiteVersions>? Tracks => this.Read<IReadOnlyList<TrackLiteVersions>?>("Tracks");
}

/// <summary>
/// VirtualQueryParameters values from the internal broker API.
/// </summary>
public sealed partial class VirtualQueryParameters : RoonStruct
{
    /// <summary>Creates sparse request parameters.</summary>
    public VirtualQueryParameters() { }
    internal VirtualQueryParameters(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.VirtualQueryParameters";

    internal override TypeMember[] Schema => s_schema;
    internal override string[] MemberTypes => s_memberTypes;
    private static readonly TypeMember[] s_schema =
    [
        new TypeMember("int Sooloos.Broker.Api.VirtualQueryParameters::PageSize", (PropertyType)0),
        new TypeMember("object Sooloos.Broker.Api.VirtualQueryParameters::CopySelectionState", (PropertyType)23),
    ];
    private static readonly string[] s_memberTypes = ["int", "object"];

    /// <summary>PageSize as supplied by the Core; null before the property is populated.</summary>
    public int? PageSize { get => this.Read<int?>("PageSize"); init => this.Values["PageSize"] = value; }
    /// <summary>CopySelectionState as supplied by the Core; null before the property is populated.</summary>
    public RoonObject? CopySelectionState { get => this.Read<RoonObject?>("CopySelectionState"); init => this.Values["CopySelectionState"] = value; }
}

/// <summary>
/// Zone values from the internal broker API.
/// </summary>
public sealed partial class Zone : RoonObject
{
    internal Zone(RoonSession session, object value) : base(session, value) { }
    internal override string WireName => "Sooloos.Broker.Api.Zone";

    /// <summary>ZoneId as supplied by the Core; null before the property is populated.</summary>
    public byte[]? ZoneId => this.Read<byte[]?>("ZoneId");
    /// <summary>Name as supplied by the Core; null before the property is populated.</summary>
    public string? Name => this.Read<string?>("Name");
    /// <summary>Endpoints as supplied by the Core; null before the property is populated.</summary>
    public IReadOnlyList<Endpoint>? Endpoints => this.Read<IReadOnlyList<Endpoint>?>("Endpoints");
    /// <summary>Mode as supplied by the Core; null before the property is populated.</summary>
    public ZoneMode? Mode => this.Read<ZoneMode?>("Mode");
    /// <summary>State as supplied by the Core; null before the property is populated.</summary>
    public new ZoneState? State => this.Read<ZoneState?>("State");
    /// <summary>SeekPosition as supplied by the Core; null before the property is populated.</summary>
    public int? SeekPosition => this.Read<int?>("SeekPosition");
    /// <summary>NowPlaying as supplied by the Core; null before the property is populated.</summary>
    public TransportItem? NowPlaying => this.Read<TransportItem?>("NowPlaying");
    /// <summary>Queue as supplied by the Core; null before the property is populated.</summary>
    public Queue? Queue => this.Read<Queue?>("Queue");
    /// <summary>IsNextAllowed as supplied by the Core; null before the property is populated.</summary>
    public bool? IsNextAllowed => this.Read<bool?>("IsNextAllowed");
    /// <summary>IsSkipAllowed as supplied by the Core; null before the property is populated.</summary>
    public bool? IsSkipAllowed => this.Read<bool?>("IsSkipAllowed");
    /// <summary>IsPreviousAllowed as supplied by the Core; null before the property is populated.</summary>
    public bool? IsPreviousAllowed => this.Read<bool?>("IsPreviousAllowed");
    /// <summary>IsPauseAllowed as supplied by the Core; null before the property is populated.</summary>
    public bool? IsPauseAllowed => this.Read<bool?>("IsPauseAllowed");
    /// <summary>IsPlayAllowed as supplied by the Core; null before the property is populated.</summary>
    public bool? IsPlayAllowed => this.Read<bool?>("IsPlayAllowed");
    /// <summary>IsSeekAllowed as supplied by the Core; null before the property is populated.</summary>
    public bool? IsSeekAllowed => this.Read<bool?>("IsSeekAllowed");
    /// <summary>AutoSwim as supplied by the Core; null before the property is populated.</summary>
    public bool? AutoSwim => this.Read<bool?>("AutoSwim");
    /// <summary>CanAutoSwimNow as supplied by the Core; null before the property is populated.</summary>
    public bool? CanAutoSwimNow => this.Read<bool?>("CanAutoSwimNow");
    /// <summary>Loop as supplied by the Core; null before the property is populated.</summary>
    public LoopMode? Loop => this.Read<LoopMode?>("Loop");
    /// <summary>Shuffle as supplied by the Core; null before the property is populated.</summary>
    public bool? Shuffle => this.Read<bool?>("Shuffle");
}

internal static class CatalogFactory
{
    internal static string WireName(Type type)
    {
        if (type == typeof(Album)) return "Sooloos.Broker.Api.Album";
        if (type == typeof(AlbumFormat)) return "Sooloos.Broker.Api.AlbumFormat";
        if (type == typeof(AlbumLite)) return "Sooloos.Broker.Api.AlbumLite";
        if (type == typeof(AlbumLiteVersions)) return "Sooloos.Broker.Api.AlbumLiteVersions";
        if (type == typeof(AlbumQueryCriteria)) return "Sooloos.Broker.Api.AlbumQueryCriteria";
        if (type == typeof(AlbumQueryOrdering)) return "Sooloos.Broker.Api.AlbumQueryOrdering";
        if (type == typeof(AudioDeviceCommonConfig)) return "Sooloos.Broker.Api.AudioDeviceCommonConfig";
        if (type == typeof(AudioDeviceCommonConfigEdit)) return "Sooloos.Broker.Api.AudioDeviceCommonConfigEdit";
        if (type == typeof(AudioDeviceCommonConfigInfo)) return "Sooloos.Broker.Api.AudioDeviceCommonConfigInfo";
        if (type == typeof(Channel)) return "Sooloos.Broker.Api.Channel";
        if (type == typeof(ChannelQueryCriteria)) return "Sooloos.Broker.Api.ChannelQueryCriteria";
        if (type == typeof(ChannelQueryOrdering)) return "Sooloos.Broker.Api.ChannelQueryOrdering";
        if (type == typeof(Disc)) return "Sooloos.Broker.Api.Disc";
        if (type == typeof(Endpoint)) return "Sooloos.Broker.Api.Endpoint";
        if (type == typeof(ExtendedTrackInfo)) return "Sooloos.Broker.Api.ExtendedTrackInfo";
        if (type == typeof(GenreLite)) return "Sooloos.Broker.Api.GenreLite";
        if (type == typeof(GenreQueryCriteria)) return "Sooloos.Broker.Api.GenreQueryCriteria";
        if (type == typeof(GenreQueryOrdering)) return "Sooloos.Broker.Api.GenreQueryOrdering";
        if (type == typeof(HistoryPlay)) return "Sooloos.Broker.Api.HistoryPlay";
        if (type == typeof(HistoryQueryCriteria)) return "Sooloos.Broker.Api.HistoryQueryCriteria";
        if (type == typeof(HistoryQueryOrdering)) return "Sooloos.Broker.Api.HistoryQueryOrdering";
        if (type == typeof(Image)) return "Sooloos.Broker.Api.Image";
        if (type == typeof(Library)) return "Sooloos.Broker.Api.Library";
        if (type == typeof(OneBoxSimilarAlbums)) return "Sooloos.Broker.Api.OneBox_SimilarAlbums";
        if (type == typeof(PartialList<AlbumLite>)) return "Sooloos.Broker.Api.PartialList<Sooloos.Broker.Api.AlbumLite>";
        if (type == typeof(PartialList<PerformerLite>)) return "Sooloos.Broker.Api.PartialList<Sooloos.Broker.Api.PerformerLite>";
        if (type == typeof(PartialList<Playlist>)) return "Sooloos.Broker.Api.PartialList<Sooloos.Broker.Api.Playlist>";
        if (type == typeof(PartialList<TrackLite>)) return "Sooloos.Broker.Api.PartialList<Sooloos.Broker.Api.TrackLite>";
        if (type == typeof(Performer)) return "Sooloos.Broker.Api.Performer";
        if (type == typeof(PerformerLite)) return "Sooloos.Broker.Api.PerformerLite";
        if (type == typeof(PerformerQueryCriteria)) return "Sooloos.Broker.Api.PerformerQueryCriteria";
        if (type == typeof(PerformerQueryOrdering)) return "Sooloos.Broker.Api.PerformerQueryOrdering";
        if (type == typeof(PlayFeedback)) return "Sooloos.Broker.Api.PlayFeedback";
        if (type == typeof(PlayParameters)) return "Sooloos.Broker.Api.PlayParameters";
        if (type == typeof(Playlist)) return "Sooloos.Broker.Api.Playlist";
        if (type == typeof(PlaylistFolder)) return "Sooloos.Broker.Api.PlaylistFolder";
        if (type == typeof(PlaylistItem)) return "Sooloos.Broker.Api.PlaylistItem";
        if (type == typeof(PlaylistItemQueryCriteria)) return "Sooloos.Broker.Api.PlaylistItemQueryCriteria";
        if (type == typeof(PlaylistItemQueryOrdering)) return "Sooloos.Broker.Api.PlaylistItemQueryOrdering";
        if (type == typeof(Playlists)) return "Sooloos.Broker.Api.Playlists";
        if (type == typeof(Profile)) return "Sooloos.Broker.Api.Profile";
        if (type == typeof(Qobuz)) return "Sooloos.Broker.Api.Qobuz";
        if (type == typeof(QobuzGenre)) return "Sooloos.Broker.Api.QobuzGenre";
        if (type == typeof(Queue)) return "Sooloos.Broker.Api.Queue";
        if (type == typeof(Radio)) return "Sooloos.Broker.Api.Radio";
        if (type == typeof(SearchParameters)) return "Sooloos.Broker.Api.SearchParameters";
        if (type == typeof(RaatServer)) return "Sooloos.Broker.Api.RaatServer";
        if (type == typeof(RaatServerAudioDevice)) return "Sooloos.Broker.Api.RaatServerAudioDevice";
        if (type == typeof(SqueezeboxAudioDevice)) return "Sooloos.Broker.Api.SqueezeboxAudioDevice";
        if (type == typeof(SwimParameters)) return "Sooloos.Broker.Api.SwimParameters";
        if (type == typeof(Tidal)) return "Sooloos.Broker.Api.Tidal";
        if (type == typeof(Track)) return "Sooloos.Broker.Api.Track";
        if (type == typeof(TrackLite)) return "Sooloos.Broker.Api.TrackLite";
        if (type == typeof(TrackLiteVersions)) return "Sooloos.Broker.Api.TrackLiteVersions";
        if (type == typeof(TrackQueryCriteria)) return "Sooloos.Broker.Api.TrackQueryCriteria";
        if (type == typeof(TrackQueryOrdering)) return "Sooloos.Broker.Api.TrackQueryOrdering";
        if (type == typeof(Transport)) return "Sooloos.Broker.Api.Transport";
        if (type == typeof(TransportItem)) return "Sooloos.Broker.Api.TransportItem";
        if (type == typeof(TransportTrack)) return "Sooloos.Broker.Api.TransportTrack";
        if (type == typeof(UnifiedSearchResults)) return "Sooloos.Broker.Api.UnifiedSearchResults";
        if (type == typeof(VirtualQueryParameters)) return "Sooloos.Broker.Api.VirtualQueryParameters";
        if (type == typeof(Zone)) return "Sooloos.Broker.Api.Zone";
        throw new ArgumentException("Type is not a generated catalog type", nameof(type));
    }
    internal static RoonObject Create(Type type, RoonSession session, object value)
    {
        if (type == typeof(Album)) return new Album(session, value);
        if (type == typeof(AlbumFormat)) return new AlbumFormat(session, value);
        if (type == typeof(AlbumLite)) return new AlbumLite(session, value);
        if (type == typeof(AlbumLiteVersions)) return new AlbumLiteVersions(session, value);
        if (type == typeof(AlbumQueryCriteria)) return new AlbumQueryCriteria(session, value);
        if (type == typeof(AlbumQueryOrdering)) return new AlbumQueryOrdering(session, value);
        if (type == typeof(AudioDeviceCommonConfig)) return new AudioDeviceCommonConfig(session, value);
        if (type == typeof(AudioDeviceCommonConfigEdit)) return new AudioDeviceCommonConfigEdit(session, value);
        if (type == typeof(AudioDeviceCommonConfigInfo)) return new AudioDeviceCommonConfigInfo(session, value);
        if (type == typeof(Channel)) return new Channel(session, value);
        if (type == typeof(ChannelQueryCriteria)) return new ChannelQueryCriteria(session, value);
        if (type == typeof(ChannelQueryOrdering)) return new ChannelQueryOrdering(session, value);
        if (type == typeof(Disc)) return new Disc(session, value);
        if (type == typeof(Endpoint)) return new Endpoint(session, value);
        if (type == typeof(ExtendedTrackInfo)) return new ExtendedTrackInfo(session, value);
        if (type == typeof(GenreLite)) return new GenreLite(session, value);
        if (type == typeof(GenreQueryCriteria)) return new GenreQueryCriteria(session, value);
        if (type == typeof(GenreQueryOrdering)) return new GenreQueryOrdering(session, value);
        if (type == typeof(HistoryPlay)) return new HistoryPlay(session, value);
        if (type == typeof(HistoryQueryCriteria)) return new HistoryQueryCriteria(session, value);
        if (type == typeof(HistoryQueryOrdering)) return new HistoryQueryOrdering(session, value);
        if (type == typeof(Image)) return new Image(session, value);
        if (type == typeof(Library)) return new Library(session, value);
        if (type == typeof(OneBoxSimilarAlbums)) return new OneBoxSimilarAlbums(session, value);
        if (type == typeof(PartialList<AlbumLite>)) return new PartialList<AlbumLite>(session, value);
        if (type == typeof(PartialList<PerformerLite>)) return new PartialList<PerformerLite>(session, value);
        if (type == typeof(PartialList<Playlist>)) return new PartialList<Playlist>(session, value);
        if (type == typeof(PartialList<TrackLite>)) return new PartialList<TrackLite>(session, value);
        if (type == typeof(Performer)) return new Performer(session, value);
        if (type == typeof(PerformerLite)) return new PerformerLite(session, value);
        if (type == typeof(PerformerQueryCriteria)) return new PerformerQueryCriteria(session, value);
        if (type == typeof(PerformerQueryOrdering)) return new PerformerQueryOrdering(session, value);
        if (type == typeof(PlayFeedback)) return new PlayFeedback(session, value);
        if (type == typeof(PlayParameters)) return new PlayParameters(session, value);
        if (type == typeof(Playlist)) return new Playlist(session, value);
        if (type == typeof(PlaylistFolder)) return new PlaylistFolder(session, value);
        if (type == typeof(PlaylistItem)) return new PlaylistItem(session, value);
        if (type == typeof(PlaylistItemQueryCriteria)) return new PlaylistItemQueryCriteria(session, value);
        if (type == typeof(PlaylistItemQueryOrdering)) return new PlaylistItemQueryOrdering(session, value);
        if (type == typeof(Playlists)) return new Playlists(session, value);
        if (type == typeof(Profile)) return new Profile(session, value);
        if (type == typeof(Qobuz)) return new Qobuz(session, value);
        if (type == typeof(QobuzGenre)) return new QobuzGenre(session, value);
        if (type == typeof(Queue)) return new Queue(session, value);
        if (type == typeof(Radio)) return new Radio(session, value);
        if (type == typeof(SearchParameters)) return new SearchParameters(session, value);
        if (type == typeof(RaatServer)) return new RaatServer(session, value);
        if (type == typeof(RaatServerAudioDevice)) return new RaatServerAudioDevice(session, value);
        if (type == typeof(SqueezeboxAudioDevice)) return new SqueezeboxAudioDevice(session, value);
        if (type == typeof(SwimParameters)) return new SwimParameters(session, value);
        if (type == typeof(Tidal)) return new Tidal(session, value);
        if (type == typeof(Track)) return new Track(session, value);
        if (type == typeof(TrackLite)) return new TrackLite(session, value);
        if (type == typeof(TrackLiteVersions)) return new TrackLiteVersions(session, value);
        if (type == typeof(TrackQueryCriteria)) return new TrackQueryCriteria(session, value);
        if (type == typeof(TrackQueryOrdering)) return new TrackQueryOrdering(session, value);
        if (type == typeof(Transport)) return new Transport(session, value);
        if (type == typeof(TransportItem)) return new TransportItem(session, value);
        if (type == typeof(TransportTrack)) return new TransportTrack(session, value);
        if (type == typeof(UnifiedSearchResults)) return new UnifiedSearchResults(session, value);
        if (type == typeof(VirtualQueryParameters)) return new VirtualQueryParameters(session, value);
        if (type == typeof(Zone)) return new Zone(session, value);
        if (type == typeof(RoonObject)) return new RoonObject(session, value);
        throw new ArgumentException("Type is not a generated catalog type", nameof(type));
    }
}
