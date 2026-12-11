using System;
using System.Collections.Generic;
using NeTracker.Data;

namespace NeTracker.Services;

public sealed class SessionService
{
    private readonly Repository _repository;
    public SessionService(Repository repository) => _repository = repository;

    public Session? ActiveSession() => _repository.GetActiveSession();
    public Session Start(DateTimeOffset? startedAt, string preState) =>
        _repository.CreateSession(startedAt ?? TimeUtil.NowLocal(), preState);
    public Session Finish(Session session, string note) =>
        _repository.FinishSession(session.Id, TimeUtil.NowLocal(), note);
    public Session FinishRecovered(Session session, string note = "") =>
        _repository.FinishSession(session.Id, TimeUtil.NowLocal(), note, recovered: true);
    public void Delete(long id) => _repository.DeleteSession(id);
    public List<SessionSummary> ListSessions() => _repository.ListSessions();
}
