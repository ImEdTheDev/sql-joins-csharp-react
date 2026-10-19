namespace PurchasesApi.Dtos;

// The API contract: what the frontend receives (not the database entities).

public record PurchaseDto(
    int Id,
    string Product,
    decimal Amount
);

public record UserPurchasesDto(
    int Id,
    string Name,
    List<PurchaseDto> Purchases
);

// Video 2: one row per user with the numbers for the dashboard.
public record UserSummaryDto(
    int Id,
    string Name,
    int PurchaseCount,
    decimal TotalSpent
);
