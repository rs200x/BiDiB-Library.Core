using System;
using System.ComponentModel.Composition;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Models.Messages.Input;
using org.bidib.Net.Core.Services.Interfaces;

namespace org.bidib.Net.Core.Message;

[Export(typeof(IMessageReceiver))]
[PartCreationPolicy(CreationPolicy.Shared)]
[method: ImportingConstructor]
public class AccessoryMessageReceiver(IBiDiBNodesFactory nodesFactory) : IMessageReceiver
{
    public void ProcessMessage(BiDiBInputMessage message)
    {
        if (message == null) { return; }

        if (message.MessageType == BiDiBMessage.MSG_ACCESSORY_STATE)
        {
            HandleAccessoryState(message as AccessoryStateMessage);
        }

        if (message.MessageType == BiDiBMessage.MSG_ACCESSORY_PARA)
        {
            HandleAccessoryParaState(message as AccessoryParaMessage);
        }
    }

    private void HandleAccessoryState(AccessoryStateMessage message)
    {
        if (message == null) { return; }

        var node = nodesFactory.GetNode(message.Address);

        var accessory = Array.Find( node?.Accessories ?? [], x => x.Number == message.Number);
        if (accessory == null) { return; }

        accessory.ExecutionState = message.ExecutionState;
        accessory.ActiveAspect = message.Aspect;
    }

    private void HandleAccessoryParaState(AccessoryParaMessage message)
    {
        if (message == null) { return; }

        var node = nodesFactory.GetNode(message.Address);

        var accessory = Array.Find(node?.Accessories ?? [], x => x.Number == message.Number);
        if (accessory == null || message.Parameter == AccessoryParameter.ACCESSORY_PARA_NOTEXIST) { return; }

        accessory.Parameters[message.Parameter] = message.Data;

        switch (message.Parameter)
        {
            case AccessoryParameter.ACCESSORY_SWITCH_TIME:
                accessory.SwitchTime = message.Data[0];
                break;
            case AccessoryParameter.ACCESSORY_PARA_STARTUP:
                accessory.StartupState = message.Data[0];
                break;
            case AccessoryParameter.ACCESSORY_PARA_USES_STRINGS:
            case AccessoryParameter.ACCESSORY_PARA_HAS_ESTOP:
            case AccessoryParameter.ACCESSORY_PARA_OPMODE:
            case AccessoryParameter.ACCESSORY_PARA_MACROMAP:
            case AccessoryParameter.ACCESSORY_PARA_NOTEXIST:
            default:
            {
                // no specific handling at the moment
                break;
            }
                
        }
    }
}