namespace QuizGame.Contracts;

/// Canonical SignalR method and event names, shared by the server and the WPF client.
/// The JS player client mirrors these in <c>wwwroot/js/hubNames.js</c>; keep the two in
/// sync and documented in <c>docs/api-contract.md</c>.
public static class HubNames
{
    /// The single game hub route.
    public const string HubPath = "/hubs/game";

    /// Client → server method names.
    public static class Methods
    {
        public const string HostAttach = "HostAttach";
        public const string KickPlayer = "KickPlayer";
        public const string UpdateSettings = "UpdateSettings";
        public const string StartGame = "StartGame";
        public const string AdvancePhase = "AdvancePhase";
        public const string SendQuestion = "SendQuestion";
        public const string CloseRound = "CloseRound";
        public const string ConfirmDuel = "ConfirmDuel";
        public const string SubmitAnswer = "SubmitAnswer";
        public const string PickTerritory = "PickTerritory";
        public const string NominateTarget = "NominateTarget";
        public const string Rejoin = "Rejoin";
        public const string LeaveRoom = "LeaveRoom";
        public const string Ping = "Ping";
    }

    /// Server → client event names.
    public static class Events
    {
        public const string RoomState = "RoomState";
        public const string PlayerJoined = "PlayerJoined";
        public const string PlayerLeft = "PlayerLeft";
        public const string PlayerConnectionChanged = "PlayerConnectionChanged";
        public const string PhaseChanged = "PhaseChanged";
        public const string MapUpdated = "MapUpdated";
        public const string QuestionStarted = "QuestionStarted";
        public const string QuestionSelectionAvailabilityChanged = "QuestionSelectionAvailabilityChanged";
        public const string DuelAnnounced = "DuelAnnounced";
        public const string DuelNominated = "DuelNominated";
        public const string AnswerCountChanged = "AnswerCountChanged";
        public const string RoundClosed = "RoundClosed";
        public const string PickRequested = "PickRequested";
        public const string PickWaiting = "PickWaiting";
        public const string ClaimsUpdated = "ClaimsUpdated";
        public const string ScoreboardUpdated = "ScoreboardUpdated";
        public const string GameFinished = "GameFinished";
        public const string Kicked = "Kicked";
        public const string RoomClosed = "RoomClosed";
        public const string Error = "Error";
    }
}
