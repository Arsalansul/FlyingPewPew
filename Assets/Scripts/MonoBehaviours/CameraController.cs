using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private EntityManager entityManager;

    void Start()
    {
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    }
    
    void LateUpdate()
    {
        
        var entityQuery = new EntityQueryBuilder(Allocator.Temp).WithAll<CameraFollow>().Build(entityManager);
        if (entityQuery.IsEmpty)
        {
            return;
        }
        var cameraFollowArray = entityQuery.ToComponentDataArray<CameraFollow>(Allocator.Temp);
        transform.position = cameraFollowArray[0].position;
    }
}