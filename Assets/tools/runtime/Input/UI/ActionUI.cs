using System.Collections;
using System.Collections.Generic;
using Tools.Runtime.Inputing.Rebinding;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Tools.Core;
using Tools.tools.Runtime.Input;
using UniRx;
namespace Tools
{
    public class ActionUI : MonoBehaviour
    {
        //引用
        public TMP_Text text;
        public Image primaryImage;
        public Image secondaryImage;
        
        public Sprite noneSprite;
        public InputActionId actionId =>_binding.action;
        private InputBindingsProfile.ActionBinding _binding;
        public InputBindingsProfile.ActionBinding binding
        {
            get => _binding;
            set
            {
                _binding = value;
                text.text = value.name;
                primaryImage.sprite = Services.Get<InputService>().keymap.GetSprite(value.primary);
                secondaryImage.sprite = Services.Get<InputService>().keymap.GetSprite(value.secondary);
            }
        }
        
       
        private void Awake()
        {
            //监听重绑定事件
            Services.Get<InputRebindListener>().rebindEvent += (id =>
            {
                if (id == actionId)
                {
                    load();

                }
            });
        }

        //加载绑定
        private void load()
        {
            binding = Services.Get<InputService>().bindingsProfile.GetBinding(actionId);
           
        }
        
        //请求重绑定主按键
        public void RebindPrimary()
        {
            Services.Get<InputRebindListener>().StartListening(actionId, true);
            primaryImage.sprite = noneSprite;

        }
        
        
        //请求重绑定副按键
        public void RebindSecond()
        {
            Services.Get<InputRebindListener>().StartListening(actionId, false);
            secondaryImage.sprite = noneSprite;
        }
    }
}
