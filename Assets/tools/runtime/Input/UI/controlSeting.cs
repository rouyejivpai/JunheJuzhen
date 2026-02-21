using System;
using System.Collections;
using System.Collections.Generic;
using PlasticGui;
using Tools.Core;
using Tools.tools.Runtime.Input;
using UnityEngine;
using UniRx;
namespace Tools
{
    public class controlSeting : MonoBehaviour
    {
        public GameObject ActionPrefab;
        
        public InputService inputService;

        void Awake()
        {
            
        }

        private void Start()
        {
            inputService =Services.Get<InputService>() as InputService;
            Load();
        }

        void Load()
        {
            foreach (var ab in inputService.bindingsProfile.bindings)
            {
                var go = Instantiate(ActionPrefab, transform);
                go.transform.SetParent(transform);
                go.GetComponent<ActionUI>().binding = ab;
               
            }
        }
    }
}
