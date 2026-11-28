// Estado temporal de navegación. La partida persistente se almacena por separado.
public static class HashiGeneratedSession
{
    public static HashiProgress Current;
    public static bool Active { get { return Current != null; } }
    public static void Exit() { Current = null; }
}
