namespace org.bidib.Net.Core.Enumerations;

public enum DccaOptCode
{
    // BIDIB_DCCA_LOGON_ENABLE_ALL
    LogonEnableAll = 0x00,
    
    // BIDIB_DCCA_LOGON_ENABLE_LOCO
    LogonEnableLoco = 0x01,
    
    // BIDIB_DCCA_LOGON_ENABLE_ACC
    LogonEnableAcc = 0x02,
    
    // BIDIB_DCCA_LOGON_ENABLE_NOW
    LogonEnableNow = 0x03,

    // BIDIB_DCCA_LOGON_ASSIGN
    LogonAssign = 0x08,

    // BIDIB_DCCA_GET_TID
    GetTid = 0x0D,

    // BIDIB_DCCA_SET_TID
    SetTid = 0x0E,

    // BIDIB_DCCA_GET_DATA
    GetData = 0x0F,

    // BIDIB_DCCA_SELECT
    Select = 0x10,

    // BIDIB_DCCA_SELECT_SHORTINFO
    SelectReadShortInfo = 0xFF,

    // BIDIB_DCCA_SELECT_READ_BLOCK
    SelectReadBlock = 0xFE,

    // BIDIB_DCCA_SELECT_READ_BACKGROUND
    SelectReadBackground = 0xFD,

    // BIDIB_DCCA_SELECT_WRITE_BLOCK
    SelectWriteBlock = 0xFC,

    // BIDIB_DCCA_SELECT_SET_DEC_STATE
    SelectSetDecState = 0xFB,

    // BIDIB_DCCA_TID
    Tid = 0x20,

    // BIDIB_DCCA_LOGON_COLLISION
    LogonCollision = 0x80,

    // BIDIB_DCCA_LOGON_NEW_DID
    LogonNewDid = 0x81,

    // BIDIB_DCCA_DATA_SHORTINFO
    ShortInfo = 0x82,

    // BIDIB_DCCA_LOGON_ASSIGN_ACK
    LogonAssignAck = 0x83,

    // BIDIB_DCCA_SELECT_ACK_RB
    SelectAck = 0x8F,

    // BIDIB_DCCA_DATA
    Data = 0x90
}