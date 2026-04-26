using System.Collections.Generic;
using Blade.Entities;
using Code.taeyun.EnemySystem;
using EPOOutline;
using UnityEngine;

namespace Code.HN.ETC
{
    public class EnemyOutliner : MonoBehaviour, IEntityComponent
    {
        [SerializeField] private Outlinable outlinable;
        [SerializeField] private List<Color> outlineColor;

        public void Initialize(Entity entity)
        {
            
        }

        public void SetColor(EnemyTier enemyTier)
        {
            outlinable.OutlineParameters.Color = outlineColor[(int)enemyTier - 1];
        }
    }
}