using System.Text.Json.Nodes;

// A single background consumer owns the JSON tree and processes WebView messages in order.
internal sealed class LibraryWriter(string file)
{
    private JsonArray library;
    private Task tail = Task.CompletedTask;
    public Task Pending => tail;

    public Task Enqueue(string message)
    {
        var previous = tail;
        return tail = Task.Run(async () =>
        {
            try { await previous.ConfigureAwait(false); }
            catch { /* The UI reports each failed write. Allow a later full save to recover. */ }
            var change = JsonNode.Parse(message);
            if (change is JsonArray snapshot)
                library = snapshot;
            else if (change is JsonObject patch && library != null)
            {
                var page = library[patch["project"].GetValue<int>()]["pages"][patch["page"].GetValue<int>()];
                foreach (var field in patch["changes"].AsObject())
                {
                    if (field.Key is not ("body" or "notes")) throw new InvalidDataException();
                    page[field.Key] = field.Value.GetValue<string>();
                }
            }
            else throw new InvalidDataException("Biblioteca indisponível.");

            using (var stream = File.Create(file + ".tmp"))
            using (var writer = new System.Text.Json.Utf8JsonWriter(stream,
                new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
                library.WriteTo(writer);
            if (File.Exists(file)) File.Replace(file + ".tmp", file, file + ".bak");
            else File.Move(file + ".tmp", file);
        });
    }
}
