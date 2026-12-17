using Robust.Shared.GameStates;

namespace Content.Omu.Shared.Traits;

/// <summary>
///     An entity with this component will be given a big tail.
/// </summary>
[RegisterComponent, NetworkedComponent]
// [Access(typeof(CyberneticMantleSystem), typeof(CyberneticBeastSystem))]
public sealed partial class BigtailComponent : Component
{
    public bool TailAlreadyAdded = false;
}