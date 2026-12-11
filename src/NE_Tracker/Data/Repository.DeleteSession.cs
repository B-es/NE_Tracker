namespace NeTracker.Data;

public partial class Repository
{
    public void DeleteSession(long id)
    {
        var session = GetSession(id);
        if (session.Status == SessionStatus.Active)
            throw new ConflictException("Активную сессию нельзя удалить");
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM sessions WHERE id=$id;";
        command.Parameters.AddWithValue("$id", id);
        if (command.ExecuteNonQuery() != 1)
            throw new NotFoundException("Сессия не найдена");
    }
}
