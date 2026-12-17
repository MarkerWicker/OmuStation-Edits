using Robust.Shared.Physics.Systems;

namespace Content.Omu.Shared.Traits;

public sealed class BigTailSystem : SharedBigTailSystem
{
    [Dependency] private readonly IEntityManager _entity = default!;
    [Dependency] private readonly SharedJointSystem _jointSystem = default!;

    private const String TailChunkProtoName = "BigtailChunk";

    public override void Initialize()
    {
        base.Initialize();
    }

    protected override void OnBigTailAdded(Entity<BigtailComponent> uid, ref ComponentStartup args)
    {
        if (uid.Comp.TailAlreadyAdded)
            return;

        EntityUid tailChunk = _entity.SpawnNextToOrDrop(TailChunkProtoName, uid);
        _jointSystem.CreateDistanceJoint(uid, tailChunk, minimumDistance: 0.005f); // todo: code good
        uid.Comp.TailAlreadyAdded = true;
    }

}