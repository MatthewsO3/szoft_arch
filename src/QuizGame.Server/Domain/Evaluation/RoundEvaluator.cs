namespace QuizGame.Server.Domain.Evaluation;

/// A player taking part in a round, in join order.
public sealed record Participant(Guid Id, string Name);

/// An accepted answer. <see cref="ElapsedMs"/> is server receive time minus round start.
public sealed record AnswerEntry(Guid PlayerId, char? Option, decimal? Number, long ElapsedMs, int Sequence);
