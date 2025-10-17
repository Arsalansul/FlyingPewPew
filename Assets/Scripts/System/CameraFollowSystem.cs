using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace System
{
    public partial struct CameraFollowSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var target = Entity.Null;
            
            foreach (var (cameraTarget, entity) in SystemAPI.Query<CameraTarget>().WithEntityAccess())
            {
                target = entity;
                break; 
            }
            if (target == Entity.Null)
            {
                return;
            }
            foreach (var (localTransform, cameraFollow, entity)
                     in SystemAPI.Query<RefRW<LocalTransform>, RefRW<CameraFollow>>().WithEntityAccess())
            {
                var targetLocalTransform = SystemAPI.GetComponent<LocalTransform>(target);
                var targetPosition = targetLocalTransform.Position + cameraFollow.ValueRO.offset;
                float3 moveDirection = targetPosition - localTransform.ValueRO.Position;
                if (math.lengthsq(moveDirection) <= UnitMoverSystem.ReachedTargetPositionDistanceSQ)
                {
                    return;
                }
                moveDirection = math.normalize(moveDirection);
                localTransform.ValueRW.Position += moveDirection * SystemAPI.Time.DeltaTime * cameraFollow.ValueRO.moveSpeed;
                cameraFollow.ValueRW.position = localTransform.ValueRO.Position;
            }
        }
    }
}