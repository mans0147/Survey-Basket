namespace Survey_Basket.API.Contracts.Role;

public record RoleRequest(
    string Name,
    IList<string> Permissions
);