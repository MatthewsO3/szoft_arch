namespace QuizGame.Host.Services;

/// Creates typed REST API clients for a target server URL.
public interface IApiClientFactory
{
    ApiClient Create(string baseUrl);
}
