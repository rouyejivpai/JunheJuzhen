using System;

namespace Tools.Runtime.UI.ReactUI
{

    [AttributeUsage(AttributeTargets.Field)]
    public class UIBindAttribute : Attribute
    {
        public string Key { get; }
        public UIBindAttribute(string key) { Key = key; }
    }



}