using Unity.Entities;
using UnityEngine;

public partial class InputDataSystem : SystemBase
{
    protected override void OnUpdate()
    {
        var playerInputEntity = SystemAPI.GetSingletonEntity<InputData>();
        
        var horizontal = Input.GetAxis("Horizontal");
        var vertical = Input.GetAxis("Vertical");
        var mouseLeftButton = Input.GetMouseButtonDown(0);
        var inputData = new InputData()
        {
            Horizontal = horizontal,
            Vertical = vertical,
            MouseLeft = mouseLeftButton,
        };

        EntityManager.SetComponentData(playerInputEntity, inputData);
    }
}