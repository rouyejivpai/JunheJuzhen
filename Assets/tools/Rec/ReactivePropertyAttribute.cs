// ReactivePropertyAttribute.cs
using System;

namespace AutoNotify
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ReactivePropertyAttribute : Attribute { }
}