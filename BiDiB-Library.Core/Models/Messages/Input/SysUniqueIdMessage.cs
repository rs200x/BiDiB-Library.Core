using System;
using System.Collections.Generic;
using System.Linq;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.Messages.Input;

[InputMessage(BiDiBMessage.MSG_SYS_UNIQUE_ID)]
public class SysUniqueIdMessage : BiDiBInputMessage
{
    // Layout: 7 bytes UniqueId, optional 4 byte overall Fingerprint,
    // optional list of up to 8 HASH_PAIR (1 byte D_BUCKET + 4 byte hash each).
    private const int HashPairSize = 5;

    public SysUniqueIdMessage(byte[] messageBytes) : base(messageBytes, BiDiBMessage.MSG_SYS_UNIQUE_ID, 7)
    {
        UniqueId = new byte[7];
        Array.Copy(MessageParameters, 0, UniqueId, 0, 7);

        ClassId = [MessageParameters[0], MessageParameters[1]];
        VendorId = MessageParameters[2];
        ProducerId = [MessageParameters[3], MessageParameters[4], MessageParameters[5], MessageParameters[6]];

        MainHash = 0;
        var bucketHashes = new Dictionary<NodeHashBucketType, int>();

        if (MessageParameters.Length >= 11)
        {
            MainHash = BitConverter.ToInt32(MessageParameters, 7);

            var index = 11;
            while (index + HashPairSize <= MessageParameters.Length)
            {
                var bucket = (NodeHashBucketType)MessageParameters[index];
                var hash = BitConverter.ToInt32(MessageParameters, index + 1);
                bucketHashes.Add(bucket, hash);
                index += HashPairSize;
            }
        }

        BucketHashes = bucketHashes;
    }

    public int MainHash { get; set; }

    public IReadOnlyDictionary<NodeHashBucketType, int> BucketHashes { get; }

    public byte[] UniqueId { get; }

    public byte[] ProducerId { get; }

    public byte VendorId { get;  }

    public byte[] ClassId { get;  }

    public string VendorProducerId => $"V {VendorId:X2} P {ProducerId[0]:X2}{ProducerId[1]:X2}{ProducerId[2]:X2}{ProducerId[3]:X2}";

    public string HexUId => $"{ClassId[0]:X2}.{ClassId[1]:X2}.{VendorId:X2}.{ProducerId[0]:X2}.{ProducerId[1]:X2}.{ProducerId[2]:X2}.{ProducerId[3]:X2}";

    public override string ToString()
    {
        var fingerprintsString = BucketHashes.Count > 0
            ? $", Bs: {string.Join(", ", BucketHashes.Select(f => f.ToString()))}"
            : string.Empty;

        return $"{base.ToString()}, ID:{HexUId}, MH:{MainHash}{fingerprintsString}";
    }
}