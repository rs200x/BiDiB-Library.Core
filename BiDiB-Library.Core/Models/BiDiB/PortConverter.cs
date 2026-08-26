using System;
using System.Collections.Generic;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

public class PortConverter : PolymorphicArrayConverter<Port, NodePortType>
{
    private static readonly Dictionary<NodePortType, Func<Port>> Factories = new()
    {
        [NodePortType.InputKey] = () => new InputKey(),
        [NodePortType.OutputAnalog] = () => new OutputAnalog(),
        [NodePortType.OutputBacklight] = () => new OutputBacklight(),
        [NodePortType.OutputLight] = () => new OutputLight(),
        [NodePortType.OutputMotor] = () => new OutputMotor(),
        [NodePortType.OutputServo] = () => new OutputServo(),
        [NodePortType.OutputSound] = () => new OutputSound(),
        [NodePortType.OutputSwitch] = () => new OutputSwitch(),
        [NodePortType.OutputSwitchPair] = () => new OutputSwitchPair(),
    };

    protected override Port CreateItem(NodePortType typeValue) =>
        Factories.TryGetValue(typeValue, out var factory) ? factory() : null;
}