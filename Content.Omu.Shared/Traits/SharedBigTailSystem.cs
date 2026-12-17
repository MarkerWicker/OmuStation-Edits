namespace Content.Omu.Shared.Traits;

/// <summary>
///     Big tail.
/// </summary>
public abstract class SharedBigTailSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<BigtailComponent, ComponentStartup>(OnBigTailAdded);
    }

    protected virtual void OnBigTailAdded(Entity<BigtailComponent> uid, ref ComponentStartup args)
    {
    }

}
