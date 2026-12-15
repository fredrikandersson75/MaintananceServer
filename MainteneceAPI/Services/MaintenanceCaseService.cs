using System.Collections.Concurrent;
using MainteneceAPI.Models;

namespace MainteneceAPI.Services;

// Start: dotnet run
// Start: dotnet run --launch-profile http

public sealed class MaintenanceCaseService : IMaintenanceCaseService
{
    private readonly ConcurrentDictionary<int, MaintenanceCaseResponse> _cases = new();
    private int _nextId = 1;

    public MaintenanceCaseService()
    {
        MaintenanceCaseResponse[] initialCases =
        [
            new(
                GetNextId(),
                "Laddare blinkar rött",
                new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.FromHours(1)),
                "Elbilsladdaren visar rött fel vid anslutning. Behöver felsökas och eventuellt repareras.",
                "Storgatan 12, Stockholm"),
            new(
                GetNextId(),
                "Laddare startar inte laddning",
                new DateTimeOffset(2026, 12, 22, 10, 30, 0, TimeSpan.FromHours(1)),
                "Elbilen ansluts men laddningen börjar inte. Kontrollera säkring, kommunikation och laddbox.",
                "Vägen 5, Göteborg"),
            new(
                GetNextId(),
                "Byta defekt laddbox",
                new DateTimeOffset(2026, 12, 23, 13, 0, 0, TimeSpan.FromHours(1)),
                "Laddboxen i garageentrén har förlorat strömförsörjningen och behöver bytas eller repareras.",
                "Parkgatan 8, Malmö"),
            new(
                GetNextId(),
                "Fel på laddningskabel",
                new DateTimeOffset(2026, 12, 18, 8, 15, 0, TimeSpan.FromHours(1)),
                "Laddningskabeln visar intermittent kontakt och laddningen avbryts ofta.",
                "Industrivägen 44, Uppsala"),
            new(
                GetNextId(),
                "Laddstation ansluter inte Wi-Fi",
                new DateTimeOffset(2027, 1, 5, 7, 30, 0, TimeSpan.FromHours(1)),
                "Laddstationen tappade nätverksanslutningen och kan inte rapportera laddstatus.",
                "Fabriksgatan 19, Örebro"),
            new(
                GetNextId(),
                "Felaktig effektbegränsning på laddare",
                new DateTimeOffset(2027, 1, 12, 9, 0, 0, TimeSpan.FromHours(1)),
                "Laddaren begränsar laddningen till för låg effekt trots tillgänglig kapacitet.",
                "Torgvägen 3, Västerås")
        ];

        foreach (var maintenanceCase in initialCases)
        {
            _cases[maintenanceCase.Id] = maintenanceCase;
        }
    }

    public Task<IReadOnlyList<MaintenanceCaseResponse>> GetAllAsync(
        string sort,
        string order,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IEnumerable<MaintenanceCaseResponse> cases = _cases.Values;
        cases = sort.ToLowerInvariant() switch
        {
            "name" => order == "desc"
                ? cases.OrderByDescending(caseItem => caseItem.Name)
                : cases.OrderBy(caseItem => caseItem.Name),
            "date" => order == "desc"
                ? cases.OrderByDescending(caseItem => caseItem.Date)
                : cases.OrderBy(caseItem => caseItem.Date),
            _ => cases.OrderBy(caseItem => caseItem.Id)
        };

        return Task.FromResult<IReadOnlyList<MaintenanceCaseResponse>>(cases.ToArray());
    }

    public Task<MaintenanceCaseResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _cases.TryGetValue(id, out var maintenanceCase);
        return Task.FromResult(maintenanceCase);
    }

    public Task<MaintenanceCaseResponse> CreateAsync(
        CreateMaintenanceCaseRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var maintenanceCase = new MaintenanceCaseResponse(
            GetNextId(),
            request.Name,
            request.Date,
            request.Description,
            request.Address);

        _cases[maintenanceCase.Id] = maintenanceCase;
        return Task.FromResult(maintenanceCase);
    }

    public Task<MaintenanceCaseResponse?> UpdateAsync(
        int id,
        UpdateMaintenanceCaseRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_cases.TryGetValue(id, out _))
        {
            return Task.FromResult<MaintenanceCaseResponse?>(null);
        }

        var maintenanceCase = new MaintenanceCaseResponse(
            id,
            request.Name,
            request.Date,
            request.Description,
            request.Address);

        _cases[id] = maintenanceCase;
        return Task.FromResult<MaintenanceCaseResponse?>(maintenanceCase);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_cases.TryRemove(id, out _));
    }

    private int GetNextId() => Interlocked.Increment(ref _nextId) - 1;
}
