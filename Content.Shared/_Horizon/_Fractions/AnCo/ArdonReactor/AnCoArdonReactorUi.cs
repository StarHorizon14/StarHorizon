using Robust.Shared.Serialization;

namespace Content.Shared._Horizon._Fractions.AnCo.ArdonReactor;

[Serializable, NetSerializable]
public enum AnCoArdonReactorUiKey : byte
{
    Key,
}

[Serializable, NetSerializable]
public sealed class AnCoArdonReactorBoundUserInterfaceState : BoundUserInterfaceState
{
    public readonly AnCoReactorRod[] Rods;
    public readonly AnCoReactorState State;
    public readonly bool AutoMode;
    public readonly float IgnitionProgress;
    public readonly float Temperature;
    public readonly float WarningTemperature;
    public readonly float CriticalTemperature;
    public readonly float CriticalTimeLeft;
    public readonly bool HasCoolantContainer;
    public readonly float Coolant;
    public readonly float CoolantMax;
    public readonly float Output;
    public readonly float Load;

    public AnCoArdonReactorBoundUserInterfaceState(
        AnCoReactorRod[] rods,
        AnCoReactorState state,
        bool autoMode,
        float ignitionProgress,
        float temperature,
        float warningTemperature,
        float criticalTemperature,
        float criticalTimeLeft,
        bool hasCoolantContainer,
        float coolant,
        float coolantMax,
        float output,
        float load)
    {
        Rods = rods;
        State = state;
        AutoMode = autoMode;
        IgnitionProgress = ignitionProgress;
        Temperature = temperature;
        WarningTemperature = warningTemperature;
        CriticalTemperature = criticalTemperature;
        CriticalTimeLeft = criticalTimeLeft;
        HasCoolantContainer = hasCoolantContainer;
        Coolant = coolant;
        CoolantMax = coolantMax;
        Output = output;
        Load = load;
    }
}

[Serializable, NetSerializable]
public sealed class AnCoReactorSetSliderMessage : BoundUserInterfaceMessage
{
    public readonly int Rod;
    public readonly AnCoReactorSlider Slider;
    public readonly float Value;

    public AnCoReactorSetSliderMessage(int rod, AnCoReactorSlider slider, float value)
    {
        Rod = rod;
        Slider = slider;
        Value = value;
    }
}

[Serializable, NetSerializable]
public sealed class AnCoReactorStartMessage : BoundUserInterfaceMessage;

[Serializable, NetSerializable]
public sealed class AnCoReactorEmergencyShutdownMessage : BoundUserInterfaceMessage;

[Serializable, NetSerializable]
public sealed class AnCoReactorToggleAutoMessage : BoundUserInterfaceMessage;
