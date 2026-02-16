namespace CTXR.Shared.Enums
{
    /// <summary>
    /// Player trust level for anti-grief system
    /// </summary>
    public enum TrustLevel
    {
        /// <summary>
        /// Banned from server
        /// </summary>
        Banned = -1,

        /// <summary>
        /// New player with restrictions
        /// </summary>
        New = 0,

        /// <summary>
        /// Trusted player with full access
        /// </summary>
        Trusted = 1,

        /// <summary>
        /// Verified player (Discord-linked)
        /// </summary>
        Verified = 2
    }
}
