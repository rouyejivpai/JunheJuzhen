using System;

namespace Tools.Runtime.UI.ReactUI
{
    
        [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
        public class BindUIAttribute : Attribute
        {
            public string Key { get; }
            public BindUIAttribute(string key) { Key = key; }
        }

    
}