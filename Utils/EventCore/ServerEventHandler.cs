using System;
using System.Collections.Generic;
using System.Reflection;
using Utils.Attributes;
using Utils.Enums;

namespace Utils.EventCore
{
    /// <summary>
    /// Server Event handler for dealing with player actions and events on the server
    /// </summary>
    public class ServerEventHandler
    {
        private static Dictionary<ServerEventType, List<Delegate>> _eventHandlers;

        /// <summary>
        /// Constructor for creation of a new event handlers Dictionary
        /// </summary>
        public ServerEventHandler()
        {
            _eventHandlers = new Dictionary<ServerEventType, List<Delegate>>();
        }

        /// <summary>
        /// Method for registering the events via the ServerEvent Attribute and designated object marker
        /// </summary>
        /// <param name="obj"></param>
        /// <exception cref="ArgumentException"></exception>
        public void RegisterEvents(object obj)
        {
            var methods = obj.GetType().GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (var method in methods)
            {
                var attributes = method.GetCustomAttributes(typeof(ServerEventAttribute), false);
                foreach (ServerEventAttribute attribute in attributes)
                {
                    if (!_eventHandlers.ContainsKey(attribute.ServerEventType))
                        _eventHandlers[attribute.ServerEventType] = new List<Delegate>();

                    var parameters = method.GetParameters();
                    if (parameters.Length != 1) continue;

                    var parameterType = parameters[0].ParameterType;
                    var delegateType = typeof(Action<>).MakeGenericType(parameterType);
                    var action = Delegate.CreateDelegate(delegateType, obj, method);

                    _eventHandlers[attribute.ServerEventType].Add(action);
                }
            }
        }
        
        /// <summary>
        /// Unregisters event handlers from the provided object.
        /// </summary>
        public void UnregisterEvents(object obj)
        {
            var methods = obj.GetType().GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (var method in methods)
            {
                var attributes = method.GetCustomAttributes(typeof(ServerEventAttribute), false);
                foreach (ServerEventAttribute attribute in attributes)
                {
                    if (!_eventHandlers.ContainsKey(attribute.ServerEventType)) continue;

                    var parameters = method.GetParameters();
                    if (parameters.Length != 1) continue;

                    var parameterType = parameters[0].ParameterType;
                    var delegateType = typeof(Action<>).MakeGenericType(parameterType);
                    var action = Delegate.CreateDelegate(delegateType, obj, method);

                    _eventHandlers[attribute.ServerEventType].Remove(action);
                }
            }
        }

        /// <summary>
        /// Generic register point for passing event objects through
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public void RegisterEvents<T>() where T : new()
        {
            T eventHandlerInstance = new T();
            RegisterEvents(eventHandlerInstance);
        }

        /// <summary>
        /// Trigger for main server events to be called at certain points
        /// </summary>
        /// <param name="eventType"></param>
        /// <param name="eventData"></param>
        public void TriggerEvent(ServerEventType eventType, object eventData)
        {
            if (!_eventHandlers.TryGetValue(eventType, out var eventHandler)) return;
            foreach (var handler in eventHandler)
            {
                handler.DynamicInvoke(eventData);
            }
        }

        public Dictionary<ServerEventType, List<Delegate>> GetEvents()
        {
            return _eventHandlers;
        }
    }
}