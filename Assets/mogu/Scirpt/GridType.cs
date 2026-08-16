using UnityEngine;

namespace Tools.Runtime.Gameplay
{
    public enum TypeEnum
    {
        swamp,
        common,
        None
    } 
    
    public class GridTypeSO:ScriptableObject
    {
        
        public virtual string Name { get; }
        public Sprite Sprite;
        public string description;
        public virtual void OnEnter(GridCell grid)
        {
            grid.GetComponent<SpriteRenderer>().sprite = Sprite;
        }

        public virtual void OnExit(GridCell grid)
        {
            
        }
        
        
        
    }
}