using System;
using System.Runtime.InteropServices;
using FrooxEngine;

namespace AudioClient.Core;

public class DummySystemInfo : ISystemInfo
{
    public Platform Platform { get; }
    public Architecture Architecture { get; }
    public string UniqueDeviceIdentifier { get; } = null!;
    public bool IsAOT { get; }
    public string OperatingSystem { get; } = null!;
    public string CPU { get; } = "UNKNOWN";
    public string GPU { get; } = "UNKNOWN";
    public CPU_Vendor CPU_Vendor { get; } = CPU_Vendor.Unknown;
    public GPU_Vendor GPU_Vendor { get; } = GPU_Vendor.Unknown;
    public int? PhysicalCores { get; }
    public long MemoryBytes { get; } = -1;
    public long VRAMBytes { get; } = -1;
    public string XRDeviceName { get; } = null!;
    public string XRDeviceModel { get; } = null!;

    public DummySystemInfo()
    {
        Platform = Environment.OSVersion.Platform switch
        {
            PlatformID.Win32NT or PlatformID.Win32Windows or PlatformID.Win32S => Platform.Windows,
            PlatformID.MacOSX or PlatformID.Unix => Platform.Linux,
            _ => Platform.Other
        };
        Architecture = RuntimeInformation.ProcessArchitecture;
        OperatingSystem = Environment.OSVersion.ToString();
    }

    public void RegisterThread(string name) { }

    public void BeginSample(string name) { }

    public void EndSample() { }
}
