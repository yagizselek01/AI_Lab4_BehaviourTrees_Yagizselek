
using assets.Yagiz.Scripts.guard;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Action = Unity.Behavior.Action;

namespace assets.yagiz.scripts.guard
{

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Update Perception", story: "Update Perspection", category: "Action/Sensing", id: "af451b27117df008d3737a57abe0d523")]
    public class UpdatePerception : Action
    {
        [SerializeReference]
        public BlackboardVariable<GameObject>
        Target;
        [SerializeReference]
        public BlackboardVariable<bool>
        HasLineOfSight;
        [SerializeReference]
        public BlackboardVariable<Vector3>
        LastKnownPosition;
        [SerializeReference]
        public BlackboardVariable<float>
        TimeSinceLastSeen;
        protected override Node.Status OnStart()
        {
            // Ensure we have sane defaults.
            if (TimeSinceLastSeen != null && TimeSinceLastSeen.Value
            < 0f)
                TimeSinceLastSeen.Value = 9999f;
            return Node.Status.Running;
        }
        protected override Node.Status OnUpdate()
        {   
            var sensors = GameObject != null ?
            GameObject.GetComponent<GuardSensors>() : null;
            if (sensors == null)
            {
                // No sensors attached -> treat as "can't see anything"
            if (HasLineOfSight != null) HasLineOfSight.Value = false;
                if (TimeSinceLastSeen != null)
                    TimeSinceLastSeen.Value += Time.deltaTime;
            }
            bool sensed = sensors.TrySenseTarget(
            out GameObject sensedTarget,
            out Vector3 sensedPos,
            out bool hasLOS
            );
            if (sensed && hasLOS)
            {
                if (Target != null) Target.Value = sensedTarget;
                if (HasLineOfSight != null) HasLineOfSight.Value =
                true;
                if (LastKnownPosition != null)
                    LastKnownPosition.Value = sensedPos;
                if (TimeSinceLastSeen != null)
                    TimeSinceLastSeen.Value = 0f;
            }
            else
            {
                // Keep Target as-is (we "remember" who we were chasing),
// but mark that we don't currently have LOS.
if (HasLineOfSight != null) HasLineOfSight.Value =
false;
                if (TimeSinceLastSeen != null)
                    TimeSinceLastSeen.Value += Time.deltaTime;
            }
            // This node is a fast "service-like" update; itfinishes immediately each tick.
return Node.Status.Success;
        }
    }
}