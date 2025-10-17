using Unity.Entities;
using UnityEngine;

public class InputDataAuthoring : MonoBehaviour
{
    private class Baker : Baker<InputDataAuthoring>
    {
        public override void Bake(InputDataAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new InputData());
        }
    }
}

public struct InputData : IComponentData
{
    public float Horizontal;
    public float Vertical;
    public bool MouseLeft;
}