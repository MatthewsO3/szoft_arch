namespace QuizGame.Host.Services;

/// Default <see cref="IApiClientFactory"/> creating <see cref="ApiClient"/> instances.
public sealed class ApiClientFactory : IApiClientFactory
{
    public ApiClient Create(string baseUrl) => new(baseUrl);
}
