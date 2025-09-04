using System.Collections.Generic;
using Utils.Enums;

namespace Interfaces
{
    public interface IPlugin
    {
        string Name { get; }
        string Description { get; }
        string Author { get; }
        string Version { get; }

        void OnEnable();
        void OnDisable();
        void OnEvent<T>(ServerEventType eventType, T eventArgs);
        
        IEnumerable<object> GetEventHandlers();
        IEnumerable<ICommand> GetCommands();
    }
}