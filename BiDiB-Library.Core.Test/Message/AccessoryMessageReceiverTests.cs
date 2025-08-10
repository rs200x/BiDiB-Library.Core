using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Message;
using org.bidib.Net.Core.Models;
using org.bidib.Net.Core.Models.BiDiB;
using org.bidib.Net.Core.Models.Messages.Input;
using org.bidib.Net.Core.Services.Interfaces;
using org.bidib.Net.Testing;

namespace org.bidib.Net.Core.Test.Message;

[TestClass, TestCategory(TestCategory.UnitTest)]
public class AccessoryMessageReceiverTests : TestClass<AccessoryMessageReceiver>
{
    private Mock<IBiDiBNodesFactory> nodesFactory;

    protected override void OnTestInitialize()
    {
        base.OnTestInitialize();

        nodesFactory = new Mock<IBiDiBNodesFactory>();

        Target = new AccessoryMessageReceiver(nodesFactory.Object);
    }

    [TestMethod]
    public void HandleAccessoryState_ShouldSetAccessory()
    {
        // arrange
        var messageBytes = GetBytes("0D-01-00-1D-B8-00-03-14-01-DB-01-69-02-14");
        var accessory = new Accessory { Number = 0 };
        var node = new BiDiBNode
        {
            Accessories = [accessory]
        };
        nodesFactory.Setup(x => x.GetNode(It.IsAny<byte[]>()))
            .Returns(node);

        // act
        Target.ProcessMessage(new AccessoryStateMessage(messageBytes));

        // assert
        accessory.Number.Should().Be(0);
        accessory.ActiveAspect.Should().Be(3);
        accessory.ExecutionState.Should().Be(AccessoryExecutionState.Running);
    }

    [TestMethod]
    public void HandleAccessoryState_ShouldNotUpdate_WhenNoNode()
    {
        // arrange
        var messageBytes = GetBytes("0D-01-00-1D-B8-00-03-14-01-DB-01-69-02-14");
        var accessory = new Accessory { Number = 0 };
        nodesFactory.Setup(x => x.GetNode(It.IsAny<byte[]>())).Returns((BiDiBNode)null);

        // act
        Target.ProcessMessage(new AccessoryStateMessage(messageBytes));

        // assert
        accessory.Number.Should().Be(0);
        accessory.ActiveAspect.Should().Be(0);
        accessory.ExecutionState.Should().Be(AccessoryExecutionState.Idle);
    }

    [TestMethod]
    public void HandleAccessoryState_ShouldNotUpdate_WhenNoMessage()
    {
        // arrange
        var messageBytes = GetBytes("0D-01-00-1D-B8-00-03-14-01-DB-01-69-02-14");
        var accessory = new Accessory { Number = 0 };
        var node = new BiDiBNode
        {
            Accessories = [accessory]
        };
        nodesFactory.Setup(x => x.GetNode(It.IsAny<byte[]>()))
            .Returns(node);

        // act
        Target.ProcessMessage(new BiDiBInputMessage(messageBytes));

        // assert
        accessory.Number.Should().Be(0);
        accessory.ActiveAspect.Should().Be(0);
        accessory.ExecutionState.Should().Be(AccessoryExecutionState.Idle);
    }

    [TestMethod]
    public void HandleAccessoryParaState_ShouldSetSwitchTimeParameter()
    {
        // arrange
        var messageBytes = GetBytes("07-01-00-39-B9-00-FE-DF");
        var accessory = new Accessory { Number = 0 };
        var node = new BiDiBNode
        {
            Accessories = [accessory]
        };
        nodesFactory.Setup(x => x.GetNode(It.IsAny<byte[]>()))
            .Returns(node);

        // act
        Target.ProcessMessage(new AccessoryParaMessage(messageBytes));

        // assert
        accessory.Number.Should().Be(0);
        accessory.SwitchTime.Should().Be(223);
        accessory.Parameters.Should().HaveCount(1);
        accessory.Parameters[AccessoryParameter.ACCESSORY_SWITCH_TIME].Should().BeEquivalentTo([223]);
    }

    [TestMethod]
    public void HandleAccessoryParaState_ShouldSetStartupParameter()
    {
        // arrange
        var messageBytes = GetBytes("07-01-00-38-B9-00-FC-CC");
        var accessory = new Accessory { Number = 0 };
        var node = new BiDiBNode
        {
            Accessories = [accessory]
        };
        nodesFactory.Setup(x => x.GetNode(It.IsAny<byte[]>()))
            .Returns(node);

        // act
        Target.ProcessMessage(new AccessoryParaMessage(messageBytes));

        // assert
        accessory.Number.Should().Be(0);
        accessory.StartupState.Should().Be(204);
        accessory.Parameters.Should().HaveCount(1);
        accessory.Parameters[AccessoryParameter.ACCESSORY_PARA_STARTUP].Should().BeEquivalentTo([204]);
    }

    [TestMethod]
    public void HandleAccessoryParaState_ShouldNotSetParameter_WhenNoNode()
    {
        // arrange
        var messageBytes = GetBytes("07-01-00-39-B9-00-FE-DF");
        var accessory = new Accessory { Number = 0 };

        nodesFactory.Setup(x => x.GetNode(It.IsAny<byte[]>()))
            .Returns((BiDiBNode)null);

        // act
        Target.ProcessMessage(new AccessoryParaMessage(messageBytes));

        // assert
        accessory.Number.Should().Be(0);
        accessory.Parameters.Should().HaveCount(0);
    }
    
    [TestMethod]
    public void HandleAccessoryParaState_ShouldNotSetParameter_WhenNoAccessory()
    {
        // arrange
        var messageBytes = GetBytes("07-01-00-39-B9-00-FE-DF");
        var accessory = new Accessory { Number = 1 };
        var node = new BiDiBNode
        {
            Accessories = [accessory]
        };

        nodesFactory.Setup(x => x.GetNode(It.IsAny<byte[]>()))
            .Returns(node);

        // act
        Target.ProcessMessage(new AccessoryParaMessage(messageBytes));

        // assert
        accessory.Number.Should().Be(1);
        accessory.Parameters.Should().HaveCount(0);
    }
    
    [TestMethod]
    public void HandleAccessoryParaState_ShouldNotSetParameter_WhenParaNotExist()
    {
        // arrange
        var messageBytes = GetBytes("06-01-00-39-B9-00-FF");
        var accessory = new Accessory { Number = 0 };
        var node = new BiDiBNode
        {
            Accessories = [accessory]
        };

        nodesFactory.Setup(x => x.GetNode(It.IsAny<byte[]>()))
            .Returns(node);

        // act
        Target.ProcessMessage(new AccessoryParaMessage(messageBytes));

        // assert
        accessory.Number.Should().Be(0);
        accessory.Parameters.Should().HaveCount(0);
    }
}