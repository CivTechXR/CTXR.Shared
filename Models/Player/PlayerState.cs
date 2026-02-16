namespace CTXR.Shared.Models.Player
{
    /// <summary>
    /// Runtime player state (not persisted)
    /// </summary>
    public class PlayerState
    {
        public bool IsAlive { get; set; } = true;
        public float Health { get; set; } = 100.0f;
        public int CurrentDimension { get; set; } = 0;
        public bool IsInVehicle { get; set; } = false;
    }
}
