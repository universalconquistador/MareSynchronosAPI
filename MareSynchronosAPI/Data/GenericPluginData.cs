using System.Text;

namespace PlayerSync.Api;

public sealed record GenericPluginData(string PluginId, string Id, bool IsState, string Payload, string[]? TargetUids = null)
{
    // Consolidating this here so the server can make use of it as well
    public static readonly (uint, uint) IpcVersion = (1, 1);
    public const int IpcMaxIdLength = 256;
    public const int IpcMaxPayloadBytes = 1024 * 1024;
    public const int IpcSendRateLimitMs = 500;
    public const int IpcMaxRecipients = 100;

    public static bool IsValid(string? payload) => payload != null && payload.Length <= IpcMaxPayloadBytes && Encoding.UTF8.GetByteCount(payload) <= IpcMaxPayloadBytes;
}
