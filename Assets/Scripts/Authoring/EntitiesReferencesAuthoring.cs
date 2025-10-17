using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

public class EntitiesReferencesAuthoring : MonoBehaviour
{
    public List<GameObject> enemyPrefabs;
    public int UnitsLayer;
    
    public class Baker : Baker<EntitiesReferencesAuthoring>
    {
        public override void Bake(EntitiesReferencesAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new EntitiesReferences
            {
                enemyPrefab_0 = GetEntity(authoring.enemyPrefabs[0], TransformUsageFlags.Dynamic),
                enemyPrefab_1 = GetEntity(authoring.enemyPrefabs[1], TransformUsageFlags.Dynamic),
                UnitsLayer = authoring.UnitsLayer
            });
        }
    }
}

public struct EntitiesReferences : IComponentData
{
    public Entity enemyPrefab_0;
    public Entity enemyPrefab_1;
    public int UnitsLayer;
}