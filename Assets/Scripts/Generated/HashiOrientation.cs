using System.Collections.Generic;

// Las partidas guardan siempre coordenadas horizontales. La transposición solo afecta a la vista.
public static class HashiOrientation
{
    public static MapData DisplayMap(MapData source, bool portrait)
    {
        if (!portrait) return source;
        int[,] data = new int[source.Height(), source.Width()];
        for (int x = 0; x < source.Width(); x++)
            for (int y = 0; y < source.Height(); y++) data[y, x] = source.data[x, y];
        return new MapData(data, source.name);
    }

    // Transponer dos veces recupera las coordenadas originales.
    public static HashiSavedBridge ConvertBridge(HashiSavedBridge b, bool transpose)
    {
        return transpose ? new HashiSavedBridge(b.y1, b.x1, b.y2, b.x2, b.count)
                         : new HashiSavedBridge(b.x1, b.y1, b.x2, b.y2, b.count);
    }

    public static List<HashiSavedBridge> ConvertBridges(List<HashiSavedBridge> bridges, bool transpose)
    {
        var converted = new List<HashiSavedBridge>();
        foreach (var bridge in bridges) converted.Add(ConvertBridge(bridge, transpose));
        return converted;
    }

    // ShowHintError únicamente lee estos campos; no modificar la partida real.
    public static HashiProgress DisplayHint(HashiProgress p, bool transpose)
    {
        return new HashiProgress {
            hasHintError = p.hasHintError,
            hintX1 = transpose ? p.hintY1 : p.hintX1,
            hintY1 = transpose ? p.hintX1 : p.hintY1,
            hintX2 = transpose ? p.hintY2 : p.hintX2,
            hintY2 = transpose ? p.hintX2 : p.hintY2,
            hintCount = p.hintCount
        };
    }
}
