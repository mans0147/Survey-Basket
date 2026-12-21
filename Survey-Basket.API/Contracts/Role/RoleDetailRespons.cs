namespace Survey_Basket.API.Contracts.Role;

public record RoleDetailRespons(
    string Id,
    string Name,
    bool IsDeleted,
    IEnumerable<string> permissions
);