using System.Collections.Concurrent;

namespace CajaMenu.States;

public static class DataStore
{
    // Estructura para almacenar tarjetas por CajaId
    public static ConcurrentDictionary<int, HashSet<string>> Tarjetas { get; set; } = new();

    // Estructura para almacenar confirmaciones por CajaId
    public static ConcurrentDictionary<int, HashSet<string>> Confirmaciones { get; set; } = new();
}