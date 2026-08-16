using System;
using System.Collections.Generic;
using Tools.Core;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Manager
{
    [Serializable]
    public struct GridTypeMap
    {
        public TypeEnum type;
        public GridTypeSO SO;
    }
    public class GridManager:MonoBehaviour
    {
        //地形类型映射表
        [SerializeField]public List<GridTypeMap> maps = new List<GridTypeMap>();
        private void Awake()
        {
            
            Services.Register(this);
        }

        public GridTypeSO GetGridTypeSO(TypeEnum type)
        {
            return maps.Find(x => x.type == type).SO;
        }
        
    }
}