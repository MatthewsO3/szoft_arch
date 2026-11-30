namespace QuizGame.Contracts;

/// A question-bank category.
public sealed record CategoryDto(int Id, string Name);

/// Create/update payload for a category (POST/PUT /categories).
public sealed record CategoryUpsertRequest
{
    public string Name { get; init; } = "";
}

/// One multiple-choice option.
public sealed record OptionDto(Guid Id, char Label, string Text);

/// Full question as the game master sees it in the bank, including the correct answer.
/// NEVER sent to player clients before a round closes.
public sealed record QuestionDto
{
    public Guid Id { get; init; }
    public int CategoryId { get; init; }
    public QuestionType Type { get; init; }
    public string Text { get; init; } = "";
    public int Difficulty { get; init; }
    public int TimeLimitSeconds { get; init; }

    /// Multiple-choice options (2–4). Empty for estimation questions.
    public IReadOnlyList<OptionDto> Options { get; init; } = [];

    /// Label of the correct option (multiple choice only).
    public char? CorrectOption { get; init; }

    /// Correct numeric value (estimation only).
    public decimal? CorrectNumber { get; init; }

    /// Optional unit shown with estimation questions, e.g. "km".
    public string? Unit { get; init; }
}

/// Create/update payload for a question (validated by type).
public sealed record QuestionUpsertRequest
{
    public int CategoryId { get; init; }
    public QuestionType Type { get; init; }
    public string Text { get; init; } = "";
    public int Difficulty { get; init; } = 1;
    public int TimeLimitSeconds { get; init; } = 20;
    public IReadOnlyList<OptionUpsert> Options { get; init; } = [];
    public decimal? CorrectNumber { get; init; }
    public string? Unit { get; init; }
}

public sealed record OptionUpsert(char Label, string Text, bool IsCorrect);

/// One page of a filtered question list (GET /questions).
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
