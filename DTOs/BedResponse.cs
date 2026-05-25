namespace APBD8.DTOs;

public record BedResponse(
    int Id,
    BedTypeResponse BedType,
    RoomResponse Room
    );