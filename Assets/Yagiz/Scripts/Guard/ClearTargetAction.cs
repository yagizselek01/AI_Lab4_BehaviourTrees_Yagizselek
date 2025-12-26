using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;


namespace assets.Yagiz.Scripts.guard
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Clear Target", story: "Action sensing", category: "Action/Sensing", id: "cbbebd9c3ca14cfef43f88c4657c686c")]
    public class ClearTarget : Action
    {
        [SerializeReference]
        public BlackboardVariable<GameObject>
        Target;
        [SerializeReference]
        public BlackboardVariable<bool>
        HasLineOfSight;
        [SerializeReference]
        public BlackboardVariable<float>
        TimeSinceLastSeen;
        protected override Node.Status OnUpdate()
        {
            if (Target != null) Target.Value = null;
            if (HasLineOfSight != null) HasLineOfSight.Value = false;
            if (TimeSinceLastSeen != null) TimeSinceLastSeen.Value = 9999f;
            return Node.Status.Success;
        }
    }
}


