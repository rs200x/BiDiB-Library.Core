namespace org.bidib.Net.Core.Enumerations;

public enum StringNamespace
{
    NodeInfo = 0x00,  // general information about the node as a whole
    DebugStream = 0x01,  // text terminal and debug logging
    TextDisplay = 0x02,  // texts to output on displays via accessory commands
    NodeStorage = 0x03,   // read/write text to storage on node
    ObjectNames = 0x04,  // names of objects (accessories, macros, etc.) on the node
}