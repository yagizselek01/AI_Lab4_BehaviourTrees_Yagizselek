using System;
using Unity.Behavior;
using UnityEngine;
using Composite = Unity.Behavior.Composite;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase", story: "If [HasLineOfSight] True", category: "Flow/Conditional", id: "4c1bc56ffdd4718dd0f63cac554543c5")]
public partial class ChaseSequence : Composite
{
    [SerializeReference] public BlackboardVariable<bool> HasLineOfSight;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (HasLineOfSight == true)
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

