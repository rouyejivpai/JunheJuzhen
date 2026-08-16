using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using UnityEngine;

public class teachmogu : MonoBehaviour
{
    bool isClicked = false;
    // Start is called before the first frame update
    public void onclick()
    {
  
        Services.Get<TeachManager>().NextStep();
        //使自身不再可以被点击，并且变灰
        isClicked = true;
        
    }
}
