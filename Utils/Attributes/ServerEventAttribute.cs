using System;
using Utils.Enums;

namespace Utils.Attributes
{
    [AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = true)]
    public class ServerEventAttribute : Attribute
    {
        /// <summary>
        /// Represents the player event type
        /// </summary>
        public ServerEventType ServerEventType { get; }

        /// <summary>
        /// Attribute to mark a method as an event handler for specific player events
        /// </summary>
        /// <param name="serverEventType"></param>
        public ServerEventAttribute(ServerEventType serverEventType)
        {
            ServerEventType = serverEventType;
        }
    }
}