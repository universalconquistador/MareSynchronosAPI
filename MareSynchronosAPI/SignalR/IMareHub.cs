using MareSynchronos.API.Data;
using MareSynchronos.API.Data.Enum;
using MareSynchronos.API.Dto;
using MareSynchronos.API.Dto.CharaData;
using MareSynchronos.API.Dto.Emote;
using MareSynchronos.API.Dto.Group;
using MareSynchronos.API.Dto.Stage;
using MareSynchronos.API.Dto.User;

namespace MareSynchronos.API.SignalR;

public interface IMareHub
{
    const int ApiVersion = 40;
    const string Path = "/mare";

    Task<bool> CheckClientHealth();

    Task Client_GroupChangePermissions(GroupPermissionDto groupPermission);
    Task Client_GroupDelete(GroupDto groupDto);
    Task Client_GroupPairChangeUserInfo(GroupPairUserInfoDto userInfo);
    Task Client_GroupPairJoined(GroupPairFullInfoDto groupPairInfoDto);
    Task Client_GroupPairLeft(GroupPairDto groupPairDto);
    Task Client_GroupSendFullInfo(GroupFullInfoDto groupInfo);
    Task Client_GroupSendInfo(GroupInfoDto groupInfo);
    Task Client_ReceiveServerMessage(MessageSeverity messageSeverity, string message);
    Task Client_ReceivePairingMessage(UserDto dto);
    Task Client_UpdateSystemInfo(SystemInfoDto systemInfo);
    Task Client_UserAddClientPair(UserPairDto dto);
    Task Client_UserReceiveCharacterData(OnlineUserCharaDataDto dataDto);
    Task Client_UserReceiveUploadStatus(UserDto dto);
    Task Client_UserRemoveClientPair(UserDto dto);
    Task Client_UserSendOffline(UserDto dto);
    Task Client_UserSendOnline(OnlineUserIdentDto dto);
    Task Client_UserUpdateOtherPairPermissions(UserPermissionsDto dto);
    Task Client_UpdateUserIndividualPairStatusDto(UserIndividualPairStatusDto dto);
    Task Client_UserUpdateProfile(UserDto dto);
    Task Client_UserUpdatePreferences(UserPreferencesDto dto);
    Task Client_UserUpdateSelfPairPermissions(UserPermissionsDto dto);
    Task Client_UserUpdateDefaultPermissions(DefaultPermissionsDto dto);
    Task Client_GroupChangeUserPairPermissions(GroupPairUserPermissionDto dto);
    Task Client_GposeLobbyJoin(UserData userData);
    Task Client_GposeLobbyLeave(UserData userData);
    Task Client_GposeLobbyPushCharacterData(CharaDataDownloadDto charaDownloadDto);
    Task Client_GposeLobbyPushPoseData(UserData userData, PoseData poseData);
    Task Client_GposeLobbyPushWorldData(UserData userData, WorldData worldData);

    /// <summary>
    /// Confirms to the client that they have started or stopped listening for broadcasts.
    /// </summary>
    /// <param name="isListening">Whether the client is now listening for broadcasts.</param>
    Task Client_BroadcastListeningChanged(bool isListening);

    /// <summary>
    /// Sends an updated list of pending pairing requests to the client.
    /// Add and remove from this to indicate new or no longer pending requests.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    Task Client_UpdatePairRequests(UserPairRequestsDto dto);
    Task Client_UpdateGroupInvites(GroupJoinInvitesDto dto);
    Task Client_UpdateEmoteSyncUsers(EmoteResponseDto dto);
    Task Client_StartEmoteSyncGroup(ScheduledEmoteActionDto dto);
    Task Client_ProcessJsonDataType(JsonDataTypeDto dto);

    /// <summary>
    /// Sent to a user when they subscribe and/or unsubscribe from stages either directly or through
    /// the feed of a user or group.
    /// </summary>
    /// <param name="addedSubscribedStages">The stages that the user has just subscribed to.</param>
    /// <param name="removedSubscribedStageIds">The IDs of the stages that the user has just unsubscribed from.</param>
    Task Client_StageSubscriptionsChanged(StageFullInfoDto[] addedSubscribedStages, string[] removedSubscribedStageIds);
    /// <summary>
    /// Sent to a user when the contents of one of their subscribed stages changes.
    /// </summary>
    /// <param name="stageId">The ID of the stage whose contents has changed.</param>
    /// <param name="newContents">The new contents of the stage.</param>
    Task Client_StageSubscribedContentsChanged(string stageId, StageContentsDto newContents);
    /// <summary>
    /// Sent to a user when the state of one of their subscribed stages changes.
    /// </summary>
    /// <param name="stageId">The ID of the stage whose state has changed.</param>
    /// <param name="newState">The new state of the stage.</param>
    Task Client_StageSubscribedStateChanged(string stageId, StageStateDto newState);

    Task<ConnectionDto> GetConnectionDto();

    Task GroupBanUser(GroupPairDto dto, string reason);
    Task GroupChangeGroupPermissionState(GroupPermissionDto dto);
    Task GroupChangeOwnership(GroupPairDto groupPair);
    Task<bool> GroupChangePassword(GroupPasswordDto groupPassword);
    Task GroupSetProfile(GroupDto group, GroupProfile groupProfile);
    Task GroupClear(GroupDto group, bool clearOnlyGuestUsers);
    Task<GroupJoinDto> GroupCreate();
    Task<List<string>> GroupCreateTempInvite(GroupDto group, int amount);
    Task GroupDelete(GroupDto group);
    Task<List<BannedGroupUserDto>> GroupGetBannedUsers(GroupDto group);
    Task<GroupJoinInfoDto> GroupJoin(GroupPasswordDto passwordedGroup);
    Task<(GroupJoinResult Result, GroupJoinInfoDto? JoinInfo)> GroupJoinV2(GroupPasswordDto passwordedGroup);
    Task<bool> GroupJoinFinalize(GroupJoinDto passwordedGroup);
    Task<GroupJoinResult> GroupJoinFinalizeV2(GroupJoinDto passwordedGroup);
    Task<bool> GroupZoneJoin(GroupZoneJoinDto groupZoneJoin);
    Task<GroupJoinResult> GroupZoneJoinV2(GroupZoneJoinDto groupZoneJoin);
    Task GroupLeave(GroupDto group);
    Task GroupRemoveUser(GroupPairDto groupPair);
    Task GroupSetUserInfo(GroupPairUserInfoDto groupPair);
    Task<List<GroupFullInfoDto>> GroupsGetAll();
    Task GroupUnbanUser(GroupPairDto groupPair);
    Task<int> GroupPrune(GroupDto group, int days, bool execute);

    Task UserAddPair(UserDto user, bool pairingNotice);
    Task<bool> UserBlockPair(UserBlockPairDto dto);
    Task<List<UserBlockedPairDto>> UserGetBlockedPairs();
    Task UserDelete();
    Task<List<OnlineUserIdentDto>> UserGetOnlinePairs(CensusDataDto? censusDataDto);
    Task<List<UserFullPairDto>> UserGetPairedClients();
    Task<UserProfileDto> UserGetProfile(UserDto dto);
    Task UserPushData(UserCharaDataMessageDto dto);
    Task UserRemovePair(UserDto userDto);
    Task UserSetProfile(UserProfileDto userDescription);
    Task UserUpdateDefaultPermissions(DefaultPermissionsDto defaultPermissionsDto);
    Task UserUpdatePreferences(UserPreferencesDto userPreferencesDto);
    Task SetBulkPermissions(BulkPermissionsDto dto);

    Task<CharaDataFullDto?> CharaDataCreate();
    Task<CharaDataFullDto?> CharaDataUpdate(CharaDataUpdateDto updateDto);
    Task<bool> CharaDataDelete(string id);
    Task<CharaDataMetaInfoDto?> CharaDataGetMetainfo(string id);
    Task<CharaDataDownloadDto?> CharaDataDownload(string id);
    Task<List<CharaDataFullDto>> CharaDataGetOwn();
    Task<List<CharaDataMetaInfoDto>> CharaDataGetShared();
    Task<CharaDataFullDto?> CharaDataAttemptRestore(string id);

    Task<string> GposeLobbyCreate();
    Task<List<UserData>> GposeLobbyJoin(string lobbyId);
    Task<bool> GposeLobbyLeave();
    Task GposeLobbyPushCharacterData(CharaDataDownloadDto charaDownloadDto);
    Task GposeLobbyPushPoseData(PoseData poseData);
    Task GposeLobbyPushWorldData(WorldData worldData);

    /// <summary>
    /// Starts listening for broadcasts to the player.
    /// </summary>
    /// <param name="ident">The identity of the player's character.</param>
    Task BroadcastStartListening(string ident);

    /// <summary>
    /// Stops listening for broadcasts to the player.
    /// </summary>
    Task BroadcastStopListening();

    /// <summary>
    /// Sends a broadcast for one of the player's groups, and retrieves all the broadcasts that have come in for this player
    /// since listening started or the last receive call.
    /// </summary>
    /// <param name="location">The location of the player.</param>
    /// <param name="visibleIdents">The identities of the other players around the player.</param>
    /// <param name="sendDto">Information about broadcasting the group.</param>
    /// <returns>The broadcasts that have been received for the player.</returns>
    Task<List<GroupBroadcastDto>> BroadcastSendReceive(WorldData location, List<string> visibleIdents, BroadcastSendDto sendDto);

    /// <summary>
    /// Retrieves all the broadcasts that have come in for this player
    /// since listening started or the last receive call.
    /// </summary>
    /// <param name="location">The location of the player.</param>
    /// <returns>The broadcasts that have been received for the player.</returns>
    Task<List<GroupBroadcastDto>> BroadcastReceive(WorldData location);

    /// <summary>
    /// Adds a new pair request or confirms an existing to make a 2-way pairing.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task UserMakePairRequest(UserPairRequestDto request);

    Task UserRejectPairRequest(UserPairRequestDto request);

    Task GroupUserInvite(GroupPairDto dto);
    Task GroupUserRejectInvite(GroupJoinInviteDto dto);

    Task<AccountInfoDto> GetAccountInfo();
    Task<(bool, string)> UpdateAlias(UserData? userData = null, GroupData? groupData = null);
    Task UserEmoteSyncAction(EmoteActionDto dto);

    Task<JsonDataResponseDto> UserSendJsonData(JsonDataTypeDto dto);

    Task<StageFullInfoDto> StageCreate(string stageFileHash, List<StageModUsageDto> mods, string ownerGroupId, StageCustomizeDto customization, StageStateDto state);
    Task<StageFullInfoDto> StageGetInfo(string stageId);
    Task<(List<StageFullInfoDto> Stages, bool HasMore)> StageListForUser(string userId, int page);
    Task<(List<StageFullInfoDto> Stages, bool HasMore)> StageListForGroup(string groupId, int page);
    Task<(List<StageFullInfoDto> Stages, bool HasMore)> StageListSubscribed(int page);
    Task<(List<string> UserIds, List<string> GroupIds)> StageGetSubscribedFeeds();
    Task StageDelete(string stageId);
    Task<StageContentsDto> StageOverwriteContents(string stageId, string newStageFileHash, List<StageModUsageDto> newMods);
    Task StageUpdateCustomize(string stageId, StageCustomizeDto newCustomization);
    Task StageUpdateState(string stageId, StageStateDto newState);
    Task StageSetSubscribed(string stageId, bool subscribed);
    Task StageSetUserFeedSubscribed(string userId, bool subscribed);
    Task StageSetGroupFeedSubscribed(string groupId, bool subscribed);
    Task<StageFullInfoDto[]> StageGetSubscribedForLocation(int worldId, int territoryId, int wardId, int divisionId, int houseId, int roomId);
}
