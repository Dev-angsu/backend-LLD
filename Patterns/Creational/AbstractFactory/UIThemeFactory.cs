namespace DesignPatternsAPI.Patterns.Creational.AbstractFactory
{
    /// <summary>
    /// Abstract Factory Pattern: Provide an interface for creating families of related or dependent objects without specifying their concrete classes.
    /// Use Case: UI Component library building either a Mac-style or Windows-style UI without mixing them.
    /// </summary>

    // --- Abstract Products ---
    public interface IButton
    {
        string Render();
        string HandleClick();
    }

    public interface ICheckbox
    {
        string Render();
        bool IsChecked { get; }
    }

    // --- Concrete Products for Windows ---
    public class WindowsButton : IButton
    {
        public string Render() => "Rendering a Windows-style Button with sharp corners.";
        public string HandleClick() => "Windows Button clicked!";
    }

    public class WindowsCheckbox : ICheckbox
    {
        public string Render() => "Rendering a Windows-style Checkbox.";
        public bool IsChecked => false;
    }

    // --- Concrete Products for Mac ---
    public class MacButton : IButton
    {
        public string Render() => "Rendering a Mac-style Button with rounded corners.";
        public string HandleClick() => "Mac Button clicked!";
    }

    public class MacCheckbox : ICheckbox
    {
        public string Render() => "Rendering a Mac-style Checkbox.";
        public bool IsChecked => true;
    }

    // --- Abstract Factory ---
    public interface IUIFactory
    {
        IButton CreateButton();
        ICheckbox CreateCheckbox();
    }

    // --- Concrete Factories ---
    public class WindowsUIFactory : IUIFactory
    {
        public IButton CreateButton() => new WindowsButton();
        public ICheckbox CreateCheckbox() => new WindowsCheckbox();
    }

    public class MacUIFactory : IUIFactory
    {
        public IButton CreateButton() => new MacButton();
        public ICheckbox CreateCheckbox() => new MacCheckbox();
    }

    // --- Client / DTO ---
    // This demonstrates how the client uses the factory to build a UI Theme
    public class UIThemeResponse
    {
        public string ThemeName { get; set; } = string.Empty;
        public string ButtonHtml { get; set; } = string.Empty;
        public string ButtonAction { get; set; } = string.Empty;
        public string CheckboxHtml { get; set; } = string.Empty;
    }
}
