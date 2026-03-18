using System.Collections.Generic;

namespace DesignPatternsAPI.Patterns.Behavioral.Command
{
    // <summary>
    // Command Pattern: Encapsulates a request as an object, thereby letting you parameterize clients 
    // with different requests, queue or log requests, and support undoable operations.
    // 
    // Use Case: A Smart Home App. User taps "Turn on AC", which creates a "TurnOnACCommand" object.
    // This allows the app to queue the commands if offline, and easily implement a global "Undo" button.
    //
    // When to Use:
    // 1. Queuing and Execution Logging: When you need to parameterize objects with operations, queue operations, schedule their execution, or execute them remotely.
    // 2. Reversible Operations: Perfect for implementing Undo/Redo functionality in text editors or paint applications.
    // </summary>

    // 1. Command Interface
    public interface ICommand
    {
        string Execute();
        string Undo();
    }

    // 2. Receiver (The underlying smart device that actually does the work)
    public class SmartLight
    {
        public string TurnOn() => "Smart Light is now ON [💡]";
        public string TurnOff() => "Smart Light is now OFF [🌑]";
    }

    // 3. Concrete Commands
    public class TurnOnLightCommand : ICommand
    {
        private readonly SmartLight _light;
        public TurnOnLightCommand(SmartLight light) => _light = light;

        public string Execute() => _light.TurnOn();
        public string Undo() => _light.TurnOff();
    }

    public class TurnOffLightCommand : ICommand
    {
        private readonly SmartLight _light;
        public TurnOffLightCommand(SmartLight light) => _light = light;

        public string Execute() => _light.TurnOff();
        public string Undo() => _light.TurnOn();
    }

    // 4. Invoker (The Mobile App Controller)
    public class SmartHomeRemote
    {
        private readonly Stack<ICommand> _history = new Stack<ICommand>();

        public string SubmitCommand(ICommand command)
        {
            _history.Push(command);
            return command.Execute();
        }

        public string UndoLastCommand()
        {
            if (_history.Count > 0)
            {
                var cmd = _history.Pop();
                return cmd.Undo();
            }
            return "No commands to undo.";
        }
    }
}
