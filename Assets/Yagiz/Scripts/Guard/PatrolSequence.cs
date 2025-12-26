using System;
using Unity.Behavior;
using UnityEngine;
using Composite = Unity.Behavior.Composite;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol", story: "If [HaslineOfsight] False", category: "Flow", id: "648b8261720c4e00ebc0df1ca133b331")]
public partial class PatrolSequence : Composite
{
    [SerializeReference] public BlackboardVariable<bool> HaslineOfsight;

    protected override Status OnStart()
    {
        if (HaslineOfsight == false)
        {
            StartNode(Children[0]);
            return Status.Running;
        }
        else
            return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (HaslineOfsight == true)
        {
            EndNode(Children[0]);
            return Status.Failure;
        }
        else
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

