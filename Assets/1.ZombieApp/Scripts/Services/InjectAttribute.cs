using System;

namespace ZombieApp.Services
{
    /// <summary>
    /// Атрибут для автоматичної ін'єкції залежностей в поля та властивості
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class InjectAttribute : Attribute
    {
    }
}
