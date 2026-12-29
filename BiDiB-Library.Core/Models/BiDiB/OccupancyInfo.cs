using System;
using System.Timers;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

public sealed class OccupancyInfo : ModelBase, IDisposable
{
    private readonly Timer resetTimer;

    public OccupancyInfo()
    {
        resetTimer = new Timer(5000) { AutoReset = false };
        resetTimer.Elapsed += ResetTimer_Elapsed;
    }

    public ushort Address
    {
        get; set => Set(() => Address, ref field, value);
    }

    public int Speed
    {
        get; set => Set(() => Speed, ref field, value);
    }

    public DecoderDirection Direction
    {
        get; set => Set(() => Direction, ref field, value);
    }

    public int? Quality
    {
        get; set => Set(() => Quality, ref field, value);
    }

    public int? Temperature
    {
        get; set => Set(() => Temperature, ref field, value);
    }

    public int? Container1
    {
        get; set => Set(() => Container1, ref field, value);
    }

    public int? Container2
    {
        get; set => Set(() => Container2, ref field, value);
    }

    public int? Container3
    {
        get; set => Set(() => Container3, ref field, value);
    }

    public double? TrackVoltage
    {
        get;
        set => Set(() => TrackVoltage, ref field, value);
    }

    public DateTime LastUpdate
    {
        get;
        set => Set(() => LastUpdate, ref field, value);
    }

    public bool IsAlive
    {
        get;
        set => Set(()=>IsAlive, ref field, value);
    }

    protected override void OnPropertyChanged(string propertyName)
    {
        base.OnPropertyChanged(propertyName);

        if(propertyName is (nameof(LastUpdate)) or (nameof(IsAlive))) { return; }

        LastUpdate = DateTime.Now;
        IsAlive = true;
        resetTimer.Start();
    }

    private void ResetTimer_Elapsed(object sender, ElapsedEventArgs e)
    {
        resetTimer.Stop();
        IsAlive = false;
    }
        
    public void Dispose()
    {
        resetTimer.Stop();
        resetTimer.Elapsed -= ResetTimer_Elapsed;
        resetTimer.Dispose();
    }

    public override string ToString() => $"OccupancyInfo A:{Address}";
}