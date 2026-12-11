namespace NeTracker.Data;

public partial class Repository
{
    public Attempt GetAttempt(long id)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM attempts WHERE id=$id;";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read()) throw new NotFoundException("Попытка не найдена");
        return ReadAttempt(reader);
    }
}
