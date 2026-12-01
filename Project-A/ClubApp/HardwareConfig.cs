namespace ClubApp;

// Апаратна конфігурація робочого місця.
// Створюється всередині Workstation і не існує окремо від нього (композиція).
public class HardwareConfig
{
    public const int MinRamGb = 4;
    public const int MaxRamGb = 256;
    public const int MinMonitorHz = 60;
    public const int MaxMonitorHz = 500;

    private string cpu;
    private string gpu;
    private int ramGb;
    private int monitorHz;

    // cpu, gpu — непорожні рядки (ArgumentException);
    // ramGb — 4..256, monitorHz — 60..500 (ArgumentOutOfRangeException)
    public HardwareConfig(string cpu, string gpu, int ramGb, int monitorHz)
    {
        throw new NotImplementedException();
    }

    public string Cpu
    {
        get => throw new NotImplementedException();
        private set => throw new NotImplementedException();
    }

    public string Gpu
    {
        get => throw new NotImplementedException();
        private set => throw new NotImplementedException();
    }

    public int RamGb
    {
        get => throw new NotImplementedException();
        private set => throw new NotImplementedException();
    }

    public int MonitorHz
    {
        get => throw new NotImplementedException();
        private set => throw new NotImplementedException();
    }

    // Оцінка продуктивності: RamGb * 2 + MonitorHz / 10
    public int GetPerformanceScore()
    {
        throw new NotImplementedException();
    }

    // Збільшити оперативну пам'ять до newRamGb (більше за поточну і не більше 256, інакше ArgumentOutOfRangeException)
    public void UpgradeRam(int newRamGb)
    {
        throw new NotImplementedException();
    }

    // Формат: "CPU / GPU / 32 GB RAM / 240 Hz"
    public override string ToString()
    {
        throw new NotImplementedException();
    }
}
