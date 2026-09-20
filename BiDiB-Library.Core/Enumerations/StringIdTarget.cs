namespace org.bidib.Net.Core.Enumerations;

public enum StringIdTarget
{
    Accessory = 0x00, 
    Aspect = 0x01, 
    Occupancy = 0x02, 
    Macro = 0x03, 
    Port = 0x04, 
    
    GetAll = 0xFE, // get all string IDs (string command)
    EOF = 0xFF // end of string IDs (string command)
}