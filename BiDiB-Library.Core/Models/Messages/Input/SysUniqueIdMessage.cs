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
    private const int FingerprintPairSize = 5;

    public SysUniqueIdMessage(byte[] messageBytes) : base(messageBytes, BiDiBMessage.MSG_SYS_UNIQUE_ID, 7)
    {
        UniqueId = new byte[7];
        Array.Copy(MessageParameters, 0, UniqueId, 0, 7);

        ClassId = [MessageParameters[0], MessageParameters[1]];
        VendorId = MessageParameters[2];
        ProducerId = [MessageParameters[3], MessageParameters[4], MessageParameters[5], MessageParameters[6]];

        MainFingerprint = 0;
        var bucketFingerprints = new Dictionary<NodeFingerprintBucketType, int>();

        if (MessageParameters.Length >= 11)
        {
            MainFingerprint = BitConverter.ToInt32(MessageParameters, 7);

            var index = 11;
            while (index + FingerprintPairSize <= MessageParameters.Length)
            {
                var bucket = (NodeFingerprintBucketType)MessageParameters[index];
                var hash = BitConverter.ToInt32(MessageParameters, index + 1);
                bucketFingerprints.Add(bucket, hash);
                index += FingerprintPairSize;
            }
        }

        BucketFingerprints = bucketFingerprints;
    }

    public int MainFingerprint { get; set; }

    public IReadOnlyDictionary<NodeFingerprintBucketType, int> BucketFingerprints { get; }

    public byte[] UniqueId { get; }

    public byte[] ProducerId { get; }

    public byte VendorId { get;  }

    public byte[] ClassId { get;  }

    public string VendorProducerId => $"V {VendorId:X2} P {ProducerId[0]:X2}{ProducerId[1]:X2}{ProducerId[2]:X2}{ProducerId[3]:X2}";

    public string HexUId => $"{ClassId[0]:X2}.{ClassId[1]:X2}.{VendorId:X2}.{ProducerId[0]:X2}.{ProducerId[1]:X2}.{ProducerId[2]:X2}.{ProducerId[3]:X2}";

    public override string ToString()
    {
        var fingerprintsString = BucketFingerprints.Count > 0
            ? $", Bs: {string.Join(", ", BucketFingerprints.Select(f => f.ToString()))}"
            : string.Empty;

        return $"{base.ToString()}, ID:{HexUId}, MF:{MainFingerprint}{fingerprintsString}";
    }
}