using System;
using System.Reflection;

namespace BetterMortarManning.Reflection;

public class ReflectedProperty<TInstance, TValue>(string propertyName)
{
    private PropertyInfo? _propertyInfo;
    private PropertyInfo PropertyInfo => _propertyInfo ??= 
        typeof(TInstance).GetProperty(propertyName, BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new MissingMemberException(typeof(TInstance).FullName, propertyName);
        
    public TValue Get(TInstance instance) => 
        (TValue)(PropertyInfo.GetValue(instance) ?? throw new InvalidOperationException());
}