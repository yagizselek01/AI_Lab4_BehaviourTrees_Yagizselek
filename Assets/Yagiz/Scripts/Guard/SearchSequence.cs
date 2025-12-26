using System;
using Unity.Behavior;
using UnityEngine;
using Composite = Unity.Behavior.Composite;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Search", story: "If [Target] valid and [HasLineOfSight] False and [TimeSinceLastSeen]", category: "Flow", id: "e75e67ba9b353c60caad470cac90db8a")]
public partial class SearchSequence : Composite
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<bool> HasLineOfSight;
    [SerializeReference] public BlackboardVariable<float> TimeSinceLastSeen;
    [SerializeReference] public Node OutputPort;
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Target != null && HasLineOfSight == false && TimeSinceLastSeen < 10f)
        {
            StartNode(Children[0]);
            return Status.Running;
        }
        else
        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

