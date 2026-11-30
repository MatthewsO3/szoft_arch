namespace QuizGame.Host.ViewModels;

/// Non-null ComboBox option wrapper so WPF displays labels cleanly even when <typeparamref name="T"/> is nullable.
public sealed record FilterChoice<T>(string Label, T Value);
