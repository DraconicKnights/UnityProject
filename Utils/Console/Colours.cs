namespace Utils.Console
{
    public abstract class Colours
    {
        // Define color constants
        public static string Red(string text) => $"<color=red>{text}</color>";
        public static string Yellow(string text) => $"<color=yellow>{text}</color>";
        public static string Green(string text) => $"<color=green>{text}</color>";
        public static string Blue(string text) => $"<color=blue>{text}</color>";
        
        public static string Error(string text) => $"<color=#FF0000>{text}</color>"; // Red
        public static string Warning(string text) => $"<color=#FFA500>{text}</color>"; // Amber
        public static string Info(string text) => $"<color=#00FF00>{text}</color>"; // Green
    }
}