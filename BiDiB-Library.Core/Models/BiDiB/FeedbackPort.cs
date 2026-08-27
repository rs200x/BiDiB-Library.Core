using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NJsonIgnore = Newtonsoft.Json.JsonIgnoreAttribute;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.BiDiB;

[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class FeedbackPort : ModelBase, IOccupanciesHost
{
    private bool isFree;
    private OccupancyInfo[] occupancies = [];
    private ushort timeOccupied;
    private int currentValue;
    private string name;

    [XmlAttribute("number")]
    [JsonProperty(Order = 2)]
    public int Number { get; set; }

    [XmlAttribute("name")]
    [JsonProperty(Order = 1)]
    public string Name
    {
        get => name;
        set => Set(() => Name, ref name, value);
    }

    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool IsFree
    {
        get => isFree;
        set { Set(() => IsFree, ref isFree, value); }
    }

    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public ushort TimeOccupied
    {
        get => timeOccupied;
        set => Set(() => TimeOccupied, ref timeOccupied, value);
    }

    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public OccupancyInfo[] Occupancies
    {
        get => occupancies;
        protected set { Set(() => Occupancies, ref occupancies, value); }
    }

    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool IsOccupied => Occupancies is { Length: > 0 };

    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public int CurrentValue
    {
        get => currentValue;
        set
        {
            Set(() => CurrentValue, ref currentValue, value);
            RaisePropertyChanged(()=>HasCurrentValue);
            RaisePropertyChanged(()=>HasOvercurrent);
        }
    }
    
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasCurrentValue => CurrentValue > 0;    
    
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasOvercurrent => CurrentValue == -2;

    public override string ToString()
    {
        return string.IsNullOrEmpty(Name) ? $"Port {Number}" : $"{Name} ({Number})";
    }

    #region IOccupancyProvider

    public OccupancyInfo GetOccupancy(ushort address)
    {
        return Occupancies != null ? Array.Find(Occupancies, x => x.Address == address) : null;
    }

    public ICollection<OccupancyInfo> GetOccupanciesByFilter(Func<OccupancyInfo, bool> filter)
    {
        return Occupancies?.Where(filter).ToList();
    }

    public virtual void AddOccupancy(OccupancyInfo occupancy)
    {
        if (occupancy == null) { return; }
        var currentOccupancies = Occupancies?.ToList() ?? [];
        currentOccupancies.Add(occupancy);
        Occupancies = currentOccupancies.ToArray();
        RaisePropertyChanged(() => IsOccupied);
    }

    public void RemoveOccupancy(OccupancyInfo occupancy)
    {
        if (occupancy == null) { return; }
        var currentOccupancies = Occupancies?.ToList() ?? [];
        currentOccupancies.Remove(occupancy);
        Occupancies = currentOccupancies.ToArray();
        RaisePropertyChanged(() => IsOccupied);
        occupancy.Dispose();
    }

    public void ClearOccupancies()
    {
        if (Occupancies != null)
        {
            foreach (var occupancy in Occupancies)
            {
                occupancy.Dispose();
            }

            Occupancies = null;
        }

        RaisePropertyChanged(() => IsOccupied);
    }

    #endregion
}