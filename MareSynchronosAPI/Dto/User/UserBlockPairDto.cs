using MareSynchronos.API.Data;
using MessagePack;

namespace MareSynchronos.API.Dto.User;

[MessagePackObject(keyAsPropertyName: true)]
public record UserBlockPairDto(UserData User, bool IsBlocked, string? Reason = null) : UserDto(User);