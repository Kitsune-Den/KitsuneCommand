namespace KitsunePackRelayLauncher
{
    // Error logging that works on every game version. V3.5 replaced
    // Log.Error(string) and Log.Exception(Exception) with overloads that take a
    // category and an SdtdErrorCodes, so a DLL built against either version cannot
    // run on the other: the old signature is gone and the new one is absent before
    // V3.5. UnityEngine.Debug goes through the game's Log.UnityLogCallback, which
    // did not change, so these land in the server log as ERR and EXC exactly as
    // before and one build serves V3.2, V3.4 and V3.5 alike.
    // Log.Out and Log.Warning are untouched by V3.5 and are still called directly.
    //
    // The UnityEngine calls sit in their own methods, marked NoInlining, because a
    // host that has no real Unity assemblies, which is any unit test run that builds
    // against the game's reference assemblies, cannot load UnityEngine.CoreModule for
    // execution. Keeping those calls out of the method that catches means the failure
    // happens where the catch can see it, rather than when this method itself is
    // compiled, and the line still reaches the log as a warning instead of taking the
    // caller down. In the game, where Unity is real, the catch never runs.
    static class KLog
    {
        public static void Error(string message)
        {
            try { UnityError(message); }
            catch (System.Exception) { global::Log.Warning(message); }
        }

        public static void Exception(System.Exception e)
        {
            try { UnityException(e); }
            catch (System.Exception) { global::Log.Warning(e.ToString()); }
        }

        [System.Runtime.CompilerServices.MethodImpl(
            System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static void UnityError(string message)
        {
            UnityEngine.Debug.LogError(message);
        }

        [System.Runtime.CompilerServices.MethodImpl(
            System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static void UnityException(System.Exception e)
        {
            UnityEngine.Debug.LogException(e);
        }
    }
}
