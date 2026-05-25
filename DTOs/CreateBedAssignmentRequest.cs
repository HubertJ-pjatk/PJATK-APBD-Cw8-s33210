using System.ComponentModel.DataAnnotations;

namespace APBD8.DTOs;

public record CreateBedAssignmentRequest(
    [Required] DateTime From,
    DateTime? To,
    [Required] string BedType,
    [Required] string Ward
    );