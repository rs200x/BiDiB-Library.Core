using System;
using System.IO;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using org.bidib.Net.Core.Models.BiDiB;
using org.bidib.Net.Testing;

namespace org.bidib.Net.Core.Test.Models;

[TestClass]
[TestCategory(TestCategory.UnitTest)]
public class PortConverterTests : TestClass<PortConverter>
{
    protected override void OnTestInitialize()
    {
        base.OnTestInitialize();
        Target = new PortConverter();
    }

    [TestMethod]
    public void CanConvert_ReturnsTrue() =>
        Target.CanConvert(typeof(Port[])).Should().BeTrue();

    [TestMethod]
    public void CanWrite_ReturnsFalse() =>
        Target.CanWrite.Should().BeFalse();

    [TestMethod]
    public void WriteJson_ThrowsNotSupportedException()
    {
        var action = () => Target.WriteJson(new JsonTextWriter(new StringWriter()), Array.Empty<Port>(), new JsonSerializer());
        action.Should().Throw<NotSupportedException>();
    }

    [TestMethod]
    public void ReadJson_NotStartArray_ReturnsEmptyArray()
    {
        var reader = new JsonTextReader(new StringReader("null"));
        reader.Read();
        var result = (Port[])Target.ReadJson(reader, typeof(Port[]), null, new JsonSerializer());
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void ReadJson_EmptyArray_ReturnsEmptyArray()
    {
        var result = Deserialize("[]");
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void ReadJson_ElementWithoutTypeProperty_IsSkipped()
    {
        var result = Deserialize("""[{"number": 1, "name": "no-type"}]""");
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void ReadJson_UnknownType_IsSkipped()
    {
        var result = Deserialize("""[{"type": 0}]"""); // NodePortType.Unknown
        result.Should().BeEmpty();
    }

    [TestMethod]
    [DataRow("""{"type": 1, "number": 3}""", typeof(InputKey))]
    [DataRow("""{"type": 2}""", typeof(OutputAnalog))]
    [DataRow("""{"type": 3, "dimmingDownSpeed": 5}""", typeof(OutputBacklight))]
    [DataRow("""{"type": 4, "brightnessOff": 10}""", typeof(OutputLight))]
    [DataRow("""{"type": 5}""", typeof(OutputMotor))]
    [DataRow("""{"type": 6, "lowerLimit": 10}""", typeof(OutputServo))]
    [DataRow("""{"type": 7}""", typeof(OutputSound))]
    [DataRow("""{"type": 8, "switchOffTime": 100}""", typeof(OutputSwitch))]
    [DataRow("""{"type": 9, "switchOffTime": 50}""", typeof(OutputSwitchPair))]
    public void ReadJson_KnownType_ReturnsCorrectSubtype(string element, Type expectedType)
    {
        var result = Deserialize($"[{element}]");
        result.Should().HaveCount(1);
        result[0].Should().BeOfType(expectedType);
    }

    [TestMethod]
    public void ReadJson_PopulatesProperties()
    {
        var result = Deserialize("""[{"type": 6, "number": 2, "name": "servo1", "lowerLimit": 10, "upperLimit": 90, "movingTime": 300}]""");
        result.Should().HaveCount(1);
        var servo = result[0].Should().BeOfType<OutputServo>().Subject;
        servo.Number.Should().Be(2);
        servo.Name.Should().Be("servo1");
        servo.LowerLimit.Should().Be(10);
        servo.UpperLimit.Should().Be(90);
        servo.MovingTime.Should().Be(300);
    }

    [TestMethod]
    public void ReadJson_MultipleElements_ReturnsAllItems()
    {
        var result = Deserialize("""[{"type": 5},{"type": 7},{"type": 8}]""");
        result.Should().HaveCount(3);
        result[0].Should().BeOfType<OutputMotor>();
        result[1].Should().BeOfType<OutputSound>();
        result[2].Should().BeOfType<OutputSwitch>();
    }

    [TestMethod]
    public void ReadJson_MixedKnownAndUnknown_SkipsUnknown()
    {
        var result = Deserialize("""[{"type": 5},{"type": 0},{"type": 7}]""");
        result.Should().HaveCount(2);
        result[0].Should().BeOfType<OutputMotor>();
        result[1].Should().BeOfType<OutputSound>();
    }

    private Port[] Deserialize(string json)
    {
        var reader = new JsonTextReader(new StringReader(json));
        reader.Read(); // advance to StartArray, matching what Newtonsoft.Json does before invoking converters
        return (Port[])Target.ReadJson(reader, typeof(Port[]), null, new JsonSerializer());
    }
}
