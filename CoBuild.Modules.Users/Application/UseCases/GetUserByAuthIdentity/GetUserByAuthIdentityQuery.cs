namespace CoBuild.Modules.Users.Application.UseCases.GetUserByAuthIdentity;

public sealed record GetUserByAuthIdentityQuery(string AuthProvider, string AuthProviderId);