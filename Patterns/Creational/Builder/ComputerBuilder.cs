namespace DesignPatternsAPI.Patterns.Creational.Builder
{
    /// <summary>
    /// Builder Pattern: Separate the construction of a complex object from its representation.
    /// Use Case: Building different types of computers (Gaming PC, Office PC) step-by-step.
    /// </summary>

    // 1. The Complex Object
    public class Computer
    {
        public string SystemType { get; set; } = string.Empty;
        public string CPU { get; set; } = string.Empty;
        public string RAM { get; set; } = string.Empty;
        public string Storage { get; set; } = string.Empty;
        public string GPU { get; set; } = string.Empty;
        public bool HasRGB { get; set; }

        public string GetSpecs()
        {
            return $"[{SystemType}] CPU: {CPU}, RAM: {RAM}, Storage: {Storage}, GPU: {GPU}{(HasRGB ? ", RGB Enabled" : "")}";
        }
    }

    // 2. The Builder Interface
    public interface IComputerBuilder
    {
        void AddCPU();
        void AddRAM();
        void AddGPU();
        void AddStorage();
        void AddPeripherals();
        Computer GetComputer();
    }

    // 3. Concrete Builder 1 - Gaming PC
    public class GamingComputerBuilder : IComputerBuilder
    {
        private Computer _computer = new Computer { SystemType = "High-End Gaming PC" };

        public void AddCPU() => _computer.CPU = "Intel Core i9 14900K";
        public void AddRAM() => _computer.RAM = "64GB DDR5 XMP";
        public void AddStorage() => _computer.Storage = "4TB NVMe Gen5 SSD";
        public void AddGPU() => _computer.GPU = "Nvidia RTX 4090";
        public void AddPeripherals() => _computer.HasRGB = true;
        
        public Computer GetComputer() => _computer;
    }

    // 4. Concrete Builder 2 - Office PC
    public class OfficeComputerBuilder : IComputerBuilder
    {
        private Computer _computer = new Computer { SystemType = "Standard Office PC" };

        public void AddCPU() => _computer.CPU = "Intel Core i5 13400";
        public void AddRAM() => _computer.RAM = "16GB DDR4";
        public void AddStorage() => _computer.Storage = "512GB SSD";
        public void AddGPU() => _computer.GPU = "Integrated Intel UHD Graphics";
        public void AddPeripherals() => _computer.HasRGB = false;
        
        public Computer GetComputer() => _computer;
    }

    // 5. Director Class
    // The Director is responsible for executing the building steps in a specific sequence.
    public class ComputerDirector
    {
        private readonly IComputerBuilder _builder;

        public ComputerDirector(IComputerBuilder builder)
        {
            _builder = builder;
        }

        public void BuildStandardComputer()
        {
            _builder.AddCPU();
            _builder.AddRAM();
            _builder.AddStorage();
            _builder.AddGPU();
            _builder.AddPeripherals();
        }
    }
}
