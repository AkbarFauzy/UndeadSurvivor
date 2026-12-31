namespace Roguelike.Module.Stats
{
    // Result = (base + all Flat) * (1 + sum of Increased) * each More on its own.
    // Increased and More are percentages: 15 means 15%, -15 means 15% reduced or less.
    public enum ModifierType
    {
        Flat,
        Increased,
        More,
    }
}
