namespace APBD8.DTOs;

public record RoomResponse(
    string Id,
    bool HasTv,
    WardResponse Ward
    );