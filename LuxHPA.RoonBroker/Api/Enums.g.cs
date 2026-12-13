// Generated once from catalog.authoritative.json.
namespace LuxHPA.RoonBroker.Api;
/// <summary>Catalog AlbumDatePreference values.</summary>
public enum AlbumDatePreference
{
    /// <summary>OriginalReleaseDate</summary>
    OriginalReleaseDate = 0,
    /// <summary>Default</summary>
    Default = 1,
    /// <summary>ReleaseDate</summary>
    ReleaseDate = 0,
}
/// <summary>Catalog AlbumOrdering values.</summary>
public enum AlbumOrdering
{
    /// <summary>MainPerformerName</summary>
    MainPerformerName = 0,
    /// <summary>ImportDate</summary>
    ImportDate = 1,
    /// <summary>Date</summary>
    Date = 2,
    /// <summary>MostPlayed</summary>
    MostPlayed = 3,
    /// <summary>Title</summary>
    Title = 4,
    /// <summary>MostPopular</summary>
    MostPopular = 5,
    /// <summary>Relevance</summary>
    Relevance = 6,
    /// <summary>Random</summary>
    Random = 7,
}
/// <summary>Catalog AlbumType values.</summary>
public enum AlbumType
{
    /// <summary>Main</summary>
    Main = 0,
    /// <summary>Single</summary>
    Single = 1,
    /// <summary>Compilation</summary>
    Compilation = 3,
    /// <summary>Other</summary>
    Other = 4,
    /// <summary>Unknown</summary>
    Unknown = 5,
    /// <summary>ExtendedPlay</summary>
    ExtendedPlay = 6,
    /// <summary>Soundtrack</summary>
    Soundtrack = 7,
    /// <summary>Show</summary>
    Show = 2,
}
/// <summary>Catalog ChannelOrdering values.</summary>
public enum ChannelOrdering
{
    /// <summary>Name</summary>
    Name = 0,
    /// <summary>MostPlayed</summary>
    MostPlayed = 1,
    /// <summary>ImportDate</summary>
    ImportDate = 2,
    /// <summary>LastPlayed</summary>
    LastPlayed = 3,
}
/// <summary>Catalog CriteriaMode values.</summary>
public enum CriteriaMode
{
    /// <summary>And</summary>
    And = 0,
    /// <summary>Or</summary>
    Or = 1,
}
/// <summary>Catalog FileFormat values.</summary>
public enum FileFormat
{
    /// <summary>Unknown</summary>
    Unknown = 0,
    /// <summary>Flac</summary>
    Flac = 1,
    /// <summary>Aac</summary>
    Aac = 2,
    /// <summary>Alac</summary>
    Alac = 3,
    /// <summary>Mp3</summary>
    Mp3 = 4,
    /// <summary>Wav</summary>
    Wav = 5,
    /// <summary>Ogg</summary>
    Ogg = 6,
    /// <summary>Aiff</summary>
    Aiff = 7,
    /// <summary>Wma</summary>
    Wma = 8,
    /// <summary>Tidal</summary>
    Tidal = 12,
    /// <summary>Dsf</summary>
    Dsf = 13,
    /// <summary>Dff</summary>
    Dff = 14,
    /// <summary>Qobuz</summary>
    Qobuz = 15,
    /// <summary>KKBox</summary>
    KKBox = 17,
}
/// <summary>Catalog GetAlbumMode values.</summary>
public enum GetAlbumMode
{
    /// <summary>Full</summary>
    Full = 0,
    /// <summary>Basic</summary>
    Basic = 1,
}
/// <summary>Catalog GenreOrdering values.</summary>
public enum GenreOrdering
{
    /// <summary>Name</summary>
    Name = 0,
    /// <summary>Relevance</summary>
    Relevance = 1,
}
/// <summary>Catalog HistoryOrdering values.</summary>
public enum HistoryOrdering
{
    /// <summary>DatePlayed</summary>
    DatePlayed = 0,
}
/// <summary>Catalog ImageSize values.</summary>
public enum ImageSize
{
    /// <summary>Small</summary>
    Small = 0,
    /// <summary>Medium</summary>
    Medium = 1,
    /// <summary>Large</summary>
    Large = 2,
}
/// <summary>Catalog InsertionPoint values.</summary>
public enum InsertionPoint
{
    /// <summary>Beginning</summary>
    Beginning = 0,
    /// <summary>End</summary>
    End = 1,
    /// <summary>After</summary>
    After = 2,
    /// <summary>Before</summary>
    Before = 3,
}
/// <summary>Catalog LoginStatus values.</summary>
public enum LoginStatus
{
    /// <summary>NotSupported</summary>
    NotSupported = 0,
    /// <summary>Disabled</summary>
    Disabled = 1,
    /// <summary>NoAccountConfigured</summary>
    NoAccountConfigured = 2,
    /// <summary>AttemptingLogin</summary>
    AttemptingLogin = 3,
    /// <summary>LoginSucceeded</summary>
    LoginSucceeded = 4,
    /// <summary>LoginFailed</summary>
    LoginFailed = 5,
    /// <summary>InvalidSubscription</summary>
    InvalidSubscription = 6,
    /// <summary>Suspended</summary>
    Suspended = 7,
    /// <summary>AttemptExpired</summary>
    AttemptExpired = 8,
}
/// <summary>Catalog LoopMode values.</summary>
public enum LoopMode
{
    /// <summary>Disabled</summary>
    Disabled = 0,
    /// <summary>Loop</summary>
    Loop = 1,
    /// <summary>LoopOne</summary>
    LoopOne = 2,
}
/// <summary>Catalog MediaSource values.</summary>
public enum MediaSource
{
    /// <summary>Local</summary>
    Local = 1,
    /// <summary>MetadataService</summary>
    MetadataService = 8,
    /// <summary>None</summary>
    None = 16,
    /// <summary>IHeartRadio</summary>
    IHeartRadio = 32,
    /// <summary>Tidal</summary>
    Tidal = 128,
    /// <summary>Qobuz</summary>
    Qobuz = 256,
    /// <summary>Streaming</summary>
    Streaming = 512,
    /// <summary>Hiro</summary>
    Hiro = 1024,
    /// <summary>KKBox</summary>
    KKBox = 2048,
    /// <summary>Nugs</summary>
    Nugs = 4096,
}
/// <summary>Catalog OrderingDirection values.</summary>
public enum OrderingDirection
{
    /// <summary>Default</summary>
    Default = 0,
    /// <summary>Ascending</summary>
    Ascending = 1,
    /// <summary>Descending</summary>
    Descending = 2,
}
/// <summary>Catalog PerformerOrdering values.</summary>
public enum PerformerOrdering
{
    /// <summary>Name</summary>
    Name = 0,
    /// <summary>MainAlbumCount</summary>
    MainAlbumCount = 2,
    /// <summary>InterestingWorkCount</summary>
    InterestingWorkCount = 3,
    /// <summary>MostPlayed</summary>
    MostPlayed = 4,
    /// <summary>ComposerMostPlayed</summary>
    ComposerMostPlayed = 5,
    /// <summary>PerformerMostPopular</summary>
    PerformerMostPopular = 6,
    /// <summary>ComposerMostPopular</summary>
    ComposerMostPopular = 7,
}
/// <summary>Catalog PerformerType values.</summary>
public enum PerformerType
{
    /// <summary>Unknown</summary>
    Unknown = 0,
    /// <summary>Individual</summary>
    Individual = 1,
    /// <summary>Group</summary>
    Group = 2,
}
/// <summary>Catalog PlayAction values.</summary>
public enum PlayAction
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>PlayedTracks</summary>
    PlayedTracks = 1,
    /// <summary>PlayedChannel</summary>
    PlayedChannel = 2,
    /// <summary>PlayedPreviewUrls</summary>
    PlayedPreviewUrls = 3,
    /// <summary>PlayedLocalFiles</summary>
    PlayedLocalFiles = 4,
    /// <summary>SwimStarted</summary>
    SwimStarted = 5,
    /// <summary>FailedInMeasurementMode</summary>
    FailedInMeasurementMode = 6,
}
/// <summary>Catalog PlayPriority values.</summary>
public enum PlayPriority
{
    /// <summary>Now</summary>
    Now = 0,
    /// <summary>Interrupt</summary>
    Interrupt = 1,
    /// <summary>PlayBefore</summary>
    PlayBefore = 2,
    /// <summary>Next</summary>
    Next = 3,
    /// <summary>Queue</summary>
    Queue = 4,
}
/// <summary>Catalog PlaylistFolderType values.</summary>
public enum PlaylistFolderType
{
    /// <summary>Custom</summary>
    Custom = 0,
    /// <summary>Profile</summary>
    Profile = 1,
    /// <summary>Shared</summary>
    Shared = 2,
    /// <summary>Imported</summary>
    Imported = 3,
    /// <summary>ITunes</summary>
    ITunes = 4,
    /// <summary>Tidal</summary>
    Tidal = 5,
    /// <summary>Qobuz</summary>
    Qobuz = 6,
    /// <summary>KKBox</summary>
    KKBox = 7,
}
/// <summary>Catalog PlaylistItemOrdering values.</summary>
public enum PlaylistItemOrdering
{
    /// <summary>PlaylistItemIndex</summary>
    PlaylistItemIndex = 0,
    /// <summary>Track</summary>
    Track = 1,
}
/// <summary>Catalog PlaylistType values.</summary>
public enum PlaylistType
{
    /// <summary>Invalid</summary>
    Invalid = 0,
    /// <summary>ITunes</summary>
    ITunes = 1,
    /// <summary>Sooloos</summary>
    Sooloos = 5,
    /// <summary>SooloosReadOnly</summary>
    SooloosReadOnly = 6,
    /// <summary>IPod</summary>
    IPod = 8,
    /// <summary>Tidal</summary>
    Tidal = 10,
    /// <summary>File</summary>
    File = 11,
    /// <summary>Qobuz</summary>
    Qobuz = 12,
    /// <summary>RoonEditorial</summary>
    RoonEditorial = 13,
    /// <summary>KKBox</summary>
    KKBox = 14,
    /// <summary>Smart</summary>
    Smart = 15,
}
/// <summary>Catalog SwimPriority values.</summary>
public enum SwimPriority
{
    /// <summary>Now</summary>
    Now = 0,
    /// <summary>Add</summary>
    Add = 1,
    /// <summary>Change</summary>
    Change = 2,
    /// <summary>AutoSwim</summary>
    AutoSwim = 3,
}
/// <summary>Catalog TrackOrdering values.</summary>
public enum TrackOrdering
{
    /// <summary>TrackTitle</summary>
    TrackTitle = 0,
    /// <summary>Date</summary>
    Date = 1,
    /// <summary>PlayCount</summary>
    PlayCount = 2,
    /// <summary>LastPlayed</summary>
    LastPlayed = 3,
    /// <summary>AlbumPerformedBy</summary>
    AlbumPerformedBy = 4,
    /// <summary>AlbumTitle</summary>
    AlbumTitle = 5,
    /// <summary>TrackLength</summary>
    TrackLength = 6,
    /// <summary>ImportDate</summary>
    ImportDate = 7,
    /// <summary>Path</summary>
    Path = 8,
    /// <summary>LoudnessRange</summary>
    LoudnessRange = 9,
    /// <summary>TrackMainPerformer</summary>
    TrackMainPerformer = 10,
    /// <summary>TrackComposer</summary>
    TrackComposer = 11,
    /// <summary>TrackNumber</summary>
    TrackNumber = 13,
    /// <summary>MostPopular</summary>
    MostPopular = 14,
    /// <summary>Format</summary>
    Format = 15,
    /// <summary>Random</summary>
    Random = 16,
}
/// <summary>Catalog VolumeControlType values.</summary>
public enum VolumeControlType
{
    /// <summary>None</summary>
    None = 0,
    /// <summary>DigitalAttenuationDb</summary>
    DigitalAttenuationDb = 1,
    /// <summary>Meridian</summary>
    Meridian = 2,
    /// <summary>Other</summary>
    Other = 3,
    /// <summary>Fixed</summary>
    Fixed = 4,
    /// <summary>Incremental</summary>
    Incremental = 5,
    /// <summary>TemporarilyUnavailable</summary>
    TemporarilyUnavailable = 6,
    /// <summary>HiddenNumber</summary>
    HiddenNumber = 7,
}
/// <summary>Catalog ZoneMode values.</summary>
public enum ZoneMode
{
    /// <summary>Track</summary>
    Track = 0,
    /// <summary>Channel</summary>
    Channel = 1,
    /// <summary>AudioInputTrack</summary>
    AudioInputTrack = 2,
    /// <summary>AudioInputChannel</summary>
    AudioInputChannel = 3,
}
/// <summary>Catalog ZoneState values.</summary>
public enum ZoneState
{
    /// <summary>Playing</summary>
    Playing = 0,
    /// <summary>Loading</summary>
    Loading = 1,
    /// <summary>Paused</summary>
    Paused = 2,
    /// <summary>Stopped</summary>
    Stopped = 3,
}
