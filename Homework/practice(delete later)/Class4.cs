using System;
using System.Collections.Generic;
using System.Text;

namespace d;
public interface IDevice
{
    string Model { get; }
    int BatteryLevel { get; }
    void Charge(int amount);
}
