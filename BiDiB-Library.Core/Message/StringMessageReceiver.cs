using System;
using System.ComponentModel.Composition;
using System.Linq;
using Microsoft.Extensions.Logging;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Models;
using org.bidib.Net.Core.Models.Messages.Input;
using org.bidib.Net.Core.Services.Interfaces;
using StringMessage = org.bidib.Net.Core.Models.Messages.Input.StringMessage;

namespace org.bidib.Net.Core.Message;

[Export(typeof(IMessageReceiver))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class StringMessageReceiver : IMessageReceiver
{
    private readonly IBiDiBNodesFactory nodesFactory;
    private readonly ILogger<StringMessageReceiver> logger;

    [ImportingConstructor]
    public StringMessageReceiver(IBiDiBNodesFactory nodesFactory, ILogger<StringMessageReceiver> logger)
    {
        this.nodesFactory = nodesFactory;
        this.logger = logger;
    }

    public void ProcessMessage(BiDiBInputMessage message)
    {
        if (message == null) { return; }

        if (message.MessageType == BiDiBMessage.MSG_STRING)
        {
            HandleStringMessage(message as StringMessage);
        }
    }

    private void HandleStringMessage(StringMessage message)
    {
        if (message == null) { return; }

        var node = nodesFactory.GetNode(message.Address);
        if (node == null) { return; }

        switch (message.Namespace)
        {
            case StringNamespace.NodeInfo:
                {
                    HandleNs1StringMessage(message, node);
                    break;
                }

            case StringNamespace.ManufacturerNames:
            case StringNamespace.ObjectNames:
                {
                    HandleNs4StringMessage(message, node);
                    break;
                }
        }


    }

    private void HandleNs1StringMessage(StringMessage message, BiDiBNode node)
    {
        if (message.StringId == 0)
        {
            logger.LogDebug("Set product name '{StringValue}' to {FullAddress}/{HexUniqueId}", message.StringValue, node.FullAddress, node.HexUniqueId);
            node.ProductName = message.StringValue.Trim();
        }

        if (message.StringId == 1)
        {
            logger.LogDebug("Set user name '{StringValue}' to {FullAddress}/{HexUniqueId}", message.StringValue, node.FullAddress, node.HexUniqueId);
            node.UserName = message.StringValue.Trim();
        }
    }

    private void HandleNs4StringMessage(StringMessage message, BiDiBNode node)
    {
        
        switch (message.StringId)
        {
            case (byte)StringIdTarget.Accessory: {

                    var accessoryNumber = BitConverter.ToInt16(message.MessageParameters, 2);
                    var accessory = node.Accessories.FirstOrDefault(x=>x.Number == accessoryNumber);

                        if (accessory != null)
                        {
                            logger.LogDebug("Set name '{StringValue}' to accessory {Number} at {FullAddress}/{HexUniqueId}", message.StringValue, accessoryNumber, node.FullAddress, node.HexUniqueId);
                            accessory?.Name = message.StringValue;
                        }                       
                    
                    
                    break;
                }
        }
    }
}