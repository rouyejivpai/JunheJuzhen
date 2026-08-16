using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

/// <summary>
/// 字符串占位符替换工具类
/// 支持通过反射将 {{属性名}} 格式的占位符替换为目标对象的属性值
/// </summary>
public static class Replacer
{
    private static readonly Regex PlaceholderRegex = new Regex(@"\{\{(.+?)\}\}", RegexOptions.Compiled);
    
    /// <summary>
    /// 替换字符串中的占位符
    /// </summary>
    /// <param name="input">包含占位符的原始字符串</param>
    /// <param name="target">提供属性值的源对象</param>
    /// <param name="ignoreCase">是否忽略属性名大小写</param>
    /// <param name="throwOnMissing">遇到缺失属性时是否抛出异常</param>
    /// <returns>替换后的字符串</returns>
    public static string Replace(string input, object target, bool ignoreCase = true, bool throwOnMissing = false)
    {
        if (string.IsNullOrEmpty(input)) return input;
        if (target == null) return input;
        
        return PlaceholderRegex.Replace(input, match =>
        {
            string propertyName = match.Groups[1].Value.Trim();
            object propertyValue = GetPropertyValue(target, propertyName, ignoreCase);
            
            if (propertyValue == null)
            {
                if (throwOnMissing)
                    throw new ArgumentException($"未找到属性 '{propertyName}' 或属性值为 null");
                return match.Value; // 保留原占位符
            }
            
            return propertyValue.ToString();
        });
    }
    
    /// <summary>
    /// 带格式的替换（支持自定义格式化字符串）
    /// </summary>
    /// <param name="input">包含占位符的原始字符串</param>
    /// <param name="target">提供属性值的源对象</param>
    /// <param name="formatter">自定义格式化委托</param>
    /// <param name="ignoreCase">是否忽略属性名大小写</param>
    /// <param name="throwOnMissing">遇到缺失属性时是否抛出异常</param>
    /// <returns>替换后的字符串</returns>
    public static string ReplaceFormat(string input, object target, Func<object, string> formatter, 
        bool ignoreCase = true, bool throwOnMissing = false)
    {
        if (string.IsNullOrEmpty(input)) return input;
        if (target == null) return input;
        if (formatter == null) throw new ArgumentNullException(nameof(formatter));
        
        return PlaceholderRegex.Replace(input, match =>
        {
            string propertyName = match.Groups[1].Value.Trim();
            object propertyValue = GetPropertyValue(target, propertyName, ignoreCase);
            
            if (propertyValue == null)
            {
                if (throwOnMissing)
                    throw new ArgumentException($"未找到属性 '{propertyName}' 或属性值为 null");
                return match.Value;
            }
            
            return formatter(propertyValue);
        });
    }
    
    /// <summary>
    /// 批量替换（多个源对象，按顺序查找属性）
    /// </summary>
    /// <param name="input">包含占位符的原始字符串</param>
    /// <param name="targets">提供属性值的源对象列表（按顺序查找属性值）</param>
    /// <param name="ignoreCase">是否忽略属性名大小写</param>
    /// <param name="throwOnMissing">遇到缺失属性时是否抛出异常</param>
    /// <returns>替换后的字符串</returns>
    public static string ReplaceMultiple(string input, IEnumerable<object> targets, 
        bool ignoreCase = true, bool throwOnMissing = false)
    {
        if (string.IsNullOrEmpty(input)) return input;
        if (targets == null) return input;
        
        var targetList = new List<object>(targets);
        if (targetList.Count == 0) return input;
        
        return PlaceholderRegex.Replace(input, match =>
        {
            string propertyName = match.Groups[1].Value.Trim();
            
            foreach (var target in targetList)
            {
                if (target == null) continue;
                object propertyValue = GetPropertyValue(target, propertyName, ignoreCase);
                if (propertyValue != null)
                    return propertyValue.ToString();
            }
            
            if (throwOnMissing)
                throw new ArgumentException($"未找到属性 '{propertyName}'");
            return match.Value;
        });
    }
    
    /// <summary>
    /// 获取反射属性值
    /// </summary>
    private static object GetPropertyValue(object target, string propertyName, bool ignoreCase)
    {
        if (string.IsNullOrEmpty(propertyName)) return null;
        
        try
        {
            Type type = target.GetType();
            BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
            
            if (ignoreCase)
                flags |= BindingFlags.IgnoreCase;
            
            // 尝试查找属性
            PropertyInfo property = type.GetProperty(propertyName, flags | BindingFlags.GetProperty);
            if (property != null && property.CanRead)
                return property.GetValue(target);
            
            // 尝试查找字段
            FieldInfo field = type.GetField(propertyName, flags | BindingFlags.GetField);
            if (field != null)
                return field.GetValue(target);
            
            return null;
        }
        catch
        {
            return null;
        }
    }
}