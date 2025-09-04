using System;

namespace Utils.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class SingletonAttribute : Attribute
    {
        public Type SingletonType { get; }

        public SingletonAttribute(Type singletonType)
        {
            SingletonType = singletonType;
        }
    }
}