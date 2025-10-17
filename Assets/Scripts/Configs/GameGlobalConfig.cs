using UnityEngine;
using Zenject;

namespace Configs
{
    [CreateAssetMenu(fileName = "GameGlobalConfig", menuName = "Configs/Game Global Config", order = 0)]
    public class GameGlobalConfig : ScriptableObjectInstaller
    {
        [SerializeField] private int unitsLayer;
        public int UnitsLayer => unitsLayer;
    }
}