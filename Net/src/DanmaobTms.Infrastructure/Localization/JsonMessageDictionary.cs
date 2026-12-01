using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Infrastructure.Localization;

public sealed class JsonMessageDictionary : IDisposable
{
    private const int ReloadDelayMilliseconds = 250;

    private readonly string _folder;
    private readonly ILogger<JsonMessageDictionary> _logger;
    private readonly ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> _messages = new ConcurrentDictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
    private readonly FileSystemWatcher? _watcher;

    public JsonMessageDictionary(IOptions<MessageLocalizationOptions> options, ILogger<JsonMessageDictionary> logger)
    {
        _folder = options.Value.ResolveFolder();
        _logger = logger;
        if (!Directory.Exists(_folder))
        {
            _logger.LogError("The message dictionary folder {Folder} does not exist", _folder);
            return;
        }

        foreach (string file in Directory.GetFiles(_folder, "*.json"))
        {
            Reload(Path.GetFileNameWithoutExtension(file));
        }

        _watcher = new FileSystemWatcher(_folder, "*.json");
        _watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size;
        _watcher.Changed += OnFileChanged;
        _watcher.Created += OnFileChanged;
        _watcher.Renamed += OnFileChanged;
        _watcher.EnableRaisingEvents = true;
    }

    public IReadOnlyDictionary<string, string>? GetMessages(string culture)
    {
        return _messages.TryGetValue(culture, out IReadOnlyDictionary<string, string>? messages) ? messages : null;
    }

    public bool Reload(string culture)
    {
        string file = Path.Combine(_folder, culture + ".json");
        try
        {
            Dictionary<string, string>? messages = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file));
            if (messages is null)
            {
                _logger.LogError("The message dictionary {File} is empty; the previous version is kept", file);
                return false;
            }

            _messages[culture] = messages;
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            _logger.LogError(exception, "The message dictionary {File} could not be loaded; the previous version is kept", file);
            return false;
        }
    }

    public void Dispose()
    {
        _watcher?.Dispose();
    }

    private async void OnFileChanged(object? sender, FileSystemEventArgs e)
    {
        await Task.Delay(ReloadDelayMilliseconds);
        Reload(Path.GetFileNameWithoutExtension(e.FullPath));
    }
}
