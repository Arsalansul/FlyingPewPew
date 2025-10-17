using Unity.Burst;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

partial struct UnitMoverSystem : ISystem
{
    public const float ReachedTargetPositionDistanceSQ = 0.1f;
    
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        UnitMoverJob unitMoverJob = new UnitMoverJob
        {
            deltaTime = SystemAPI.Time.DeltaTime
        };
        
        unitMoverJob.ScheduleParallel();
        // foreach (var (localTransform, unitMover, physicsVelocity) 
        //          in SystemAPI.Query<RefRW<LocalTransform>, RefRO<UnitMover>, RefRW<PhysicsVelocity>>())
        // {
        //     float3 moveDirection = unitMover.ValueRO.targetPosition - localTransform.ValueRO.Position;
        //     if (math.lengthsq(moveDirection) <= UnitMoverSystem.ReachedTargetPositionDistanceSQ)
        //     {
        //         physicsVelocity.ValueRW.Linear = float3.zero;
        //         physicsVelocity.ValueRW.Angular = float3.zero;
        //         return;
        //     }
        //     moveDirection = math.normalize(moveDirection);
        //     
        //     localTransform.ValueRW.Rotation = math.slerp(localTransform.ValueRO.Rotation, 
        //         quaternion.LookRotation(moveDirection, math.up()), 
        //         SystemAPI.Time.DeltaTime * unitMover.ValueRO.rotationSpeed);
        //     
        //     physicsVelocity.ValueRW.Linear = moveDirection * unitMover.ValueRO.moveSpeed;
        //     physicsVelocity.ValueRW.Angular = float3.zero;
        //     // localTransform.ValueRW.Position += moveDirection * SystemAPI.Time.DeltaTime * unitMover.ValueRO.moveSpeed;
        // }
    }
}

[BurstCompile]
public partial struct UnitMoverJob : IJobEntity
{
    public float deltaTime;
    public void Execute(ref LocalTransform localTransform, in UnitMover unitMover, ref PhysicsVelocity physicsVelocity)
    {
        float3 moveDirection = unitMover.targetPosition - localTransform.Position;
        
        if (math.lengthsq(moveDirection) <= UnitMoverSystem.ReachedTargetPositionDistanceSQ)
        {
            physicsVelocity.Linear = float3.zero;
            physicsVelocity.Angular = float3.zero;
            return;
        }
        moveDirection = math.normalize(moveDirection);
            
        localTransform.Rotation = math.slerp(localTransform.Rotation, 
            quaternion.LookRotation(moveDirection, math.up()), 
            deltaTime * unitMover.rotationSpeed);
            
        physicsVelocity.Linear = moveDirection * unitMover.moveSpeed;
        physicsVelocity.Angular = float3.zero;
        // localTransform.Position += moveDirection * deltaTime * unitMover.moveSpeed;
    }
}