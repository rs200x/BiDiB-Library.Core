namespace org.bidib.Net.Core.Enumerations;

// Identifies the config area a supplemental fingerprint (in MSG_SYS_UNIQUE_ID) belongs to.
public enum NodeFingerprintBucketType : byte
{
    Features = 0x01,        // MSG_FEATURE
    UserConfig = 0x02,      // MSG_VENDOR and MSG_STRING
    AccessoryConfig = 0x03, // MSG_ACCESSORY_PARA
    PortConfig = 0x04,      // MSG_LC_CONFIGX
    MacroConfig = 0x05      // MSG_LC_MACRO and MSG_LC_MACRO_PARA
}
