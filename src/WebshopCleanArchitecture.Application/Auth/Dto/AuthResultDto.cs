namespace WebshopCleanArchitecture.Application.Auth.Dto;

public sealed record AuthResultDto(string Username, string DisplayName, IReadOnlyList<string> Roles);
