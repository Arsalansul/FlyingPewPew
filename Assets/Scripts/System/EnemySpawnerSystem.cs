using System;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using Random = Unity.Mathematics.Random;

partial struct EnemySpawnerSystem : ISystem
{
    private Random random;
    
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        random = new Random((uint) DateTime.Now.Ticks);
    }
    
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var entityCommandBuffer = 
            SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
        
        foreach (var (localTransform, enemySpawner) in
                 SystemAPI.Query<RefRO<LocalTransform>, RefRW<EnemySpawner>>())
        {
            enemySpawner.ValueRW.timer -= SystemAPI.Time.DeltaTime;

            if (enemySpawner.ValueRW.timer > 0f)
            {
                continue;
            }
            
            enemySpawner.ValueRW.timer = enemySpawner.ValueRO.timerMax;
            var entitiesReferences = SystemAPI.GetSingleton<EntitiesReferences>();
            
            var enemyEntity = state.EntityManager.Instantiate(random.NextBool() ? 
                entitiesReferences.enemyPrefab_0 : 
                entitiesReferences.enemyPrefab_1);
            SystemAPI.SetComponent(enemyEntity, LocalTransform.FromPosition(localTransform.ValueRO.Position));

            var randomWalking = SystemAPI.GetComponent<RandomWalking>(enemyEntity);
            randomWalking.originPosition = localTransform.ValueRO.Position;
            randomWalking.targetPosition = localTransform.ValueRO.Position;
            randomWalking.random = new Random((uint) enemyEntity.Index);
            
            entityCommandBuffer.SetComponent(enemyEntity, randomWalking);
        }
    }
}
