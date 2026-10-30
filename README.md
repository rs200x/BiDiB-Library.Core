# BiDiB-Library.Core

Infrastructure library (`org.bidib.Net.Core`, NuGet `org.bidib.net.core`, .NET 10) for connecting your own tools to a [BiDiB](https://www.bidib.org) bus.

It takes care of
- opening the connection (serial port, serial over TCP, simulation; NetBiDiB via companion packages),
- framing, CRC, sequence numbers and message (de)serialization,
- the node logon handshake and building the node tree,
- converting raw bytes into typed message objects.

You work with `BiDiBNode` objects and `BiDiBInputMessage` / `BiDiBOutputMessage` classes, never with raw bytes.

## Build and test

Open `BiDiB-Library.Core.sln` with Visual Studio, VS Code or Rider, or from the root folder:

```
dotnet build --configuration Debug
dotnet test
```

Use `Release` for release builds.

## Getting started

### 1. Register the library

#### With Microsoft DI:

```csharp
var services = new ServiceCollection();
services.AddLogging();
services.AddBiDiBCore();          // registers IBiDiBInterface and all internal services
services.AddSingleton<IMessageReceiver, MyReceiver>(); // optional, see step 4
var provider = services.BuildServiceProvider();
```

#### With MEF (`System.ComponentModel.Composition`): 

all library services carry `[Export]` / `[ImportingConstructor]` attributes, so it is enough to add the library assembly to the catalog and provide an `ILoggerFactory` instance, which the library parts import.

```csharp
var catalog = new AggregateCatalog();
catalog.Catalogs.Add(new AssemblyCatalog(typeof(App).Assembly));          // your own parts
catalog.Catalogs.Add(new DirectoryCatalog(".", "org.bidib.*.dll"));      // finds org.bidib.Net.Core.dll (+ Simulation, NetBiDiB)
var container = new CompositionContainer(catalog);

container.ComposeExportedValue<ILoggerFactory>(loggerFactory);          // required by the library parts
container.ComposeParts();

var bidib = container.GetExportedValue<IBiDiBInterface>();
```

Alternatively add the assembly directly: `catalog.Catalogs.Add(new AssemblyCatalog(typeof(IBiDiBInterface).Assembly));`.

Your own receivers are picked up through MEF as well, `BiDiBInterface` imports all `IMessageReceiver` exports (`[ImportMany]`):

```csharp
[Export(typeof(IMessageReceiver))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class MyReceiver : IMessageReceiver { ... }
```

The Monitor's `ApplicationContainer` (Infrastructure) is a thin wrapper around such a `CompositionContainer` with `Resolve<T>()`, `ResolveAll<T>()` and `RegisterInstance<T>()`. It also exports `ILogger` / `ILogger<>` adapters for parts that import a typed logger. The newer Avalonia assembler uses MS DI (`AddBiDiBCore()`) instead.

### 2. Describe the connection

Connection settings are plain objects implementing one of the config interfaces. The library ships the interfaces only; implement the one you need.

| Interface | Extra properties | Connection type |
|---|---|---|
| `ISerialPortConfig` | `Comport`, `Baudrate` | `SerialPort` |
| `INetConfig` | `NetworkHostAddress`, `NetworkPortNumber` | `NetworkTcp`, `SerialOverTcp`, `NetBiDiB` |
| `ISimulationConfig` | `SimulationFilePath` | `SerialSimulation`, `NetworkSimulation` |

All derive from `IConnectionConfig` (`Id`, `Name`, `ApplicationName`, `ConnectionType`, `ConnectionStrategyType`).

```csharp
public class SerialConfig : ISerialPortConfig
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "My interface";
    public string ApplicationName { get; set; } = "MyBiDiBApp";
    public InterfaceConnectionType ConnectionType { get; set; } = InterfaceConnectionType.SerialPort;
    public ConnectionStrategyType ConnectionStrategyType { get; set; } = ConnectionStrategyType.Default;
    public string Comport { get; set; } = "COM3";
    public int Baudrate { get; set; } = 115200;
}
```

#### Connection strategies

`IConnectionConfig.ConnectionStrategyType` selects how `ConnectAsync` establishes the connection:

| Strategy | Behaviour | Resulting state | Use for |
|---|---|---|---|
| `Default` | Opens the connection, then runs the full startup: disables the bus (except for `SerialOverTcp`), reads the root node's magic (5 s timeout), resets and rebuilds the node tree, and enables the bus. If the interface does not answer, the connection is closed and the state is `Disconnected` with an error. If the transport only reaches a limited connection (`PartiallyConnected`, e.g. netBiDiB without full control), the startup is skipped. | `FullyConnected` (or `PartiallyConnected` / `Disconnected`) | Normal applications that monitor and control the bus. |
| `ConnectOnly` | Only opens the transport. No magic check, no node discovery, no bus enable/disable. Whatever state the transport reports (e.g. `Unpaired`, `PairingRequired`) is passed through. | As reported by the transport | Tools that only need the link itself and must not take over the bus, e.g. a simulated node (`BiDiB-SimNode`) acting as a bus participant. |

Errors in either strategy end in a `Disconnected` state with `ConnectionStateInfo.Error` set. The Monitor uses `Default` for its normal connect.

### 3. Initialize and connect

```csharp
var bidib = provider.GetRequiredService<IBiDiBInterface>();

bidib.ConnectionStatusChanged += (_, e) =>
    Console.WriteLine($"{e.StateInfo.InterfaceState} ({e.StateInfo.InterfaceType}) {e.StateInfo.Error}");
bidib.NodeAdded   += (_, e) => Console.WriteLine($"Node added:   {e.Node.FullAddress} {e.Node.HexUniqueId}");
bidib.NodeRemoved += (_, e) => Console.WriteLine($"Node removed: {e.Node.FullAddress}");

bidib.Initialize();                       // once, at startup
await bidib.ConnectAsync(new SerialConfig());
...
await bidib.DisconnectAsync();
bidib.Cleanup();                          // once, at shutdown
```

The Monitor does exactly this: `MonitorModuleController` calls `Initialize()` at startup, subscribes to the events, and `Cleanup()` on shutdown; `ConnectToInterfaceCommand` fills `ApplicationName` / `ConnectionStrategyType` and calls `ConnectAsync`.

### 4. Receive messages

Implement `IMessageReceiver` and register it. All received messages arrive as typed objects; filter on `MessageType` or pattern-match the class.

```csharp
public class MyReceiver : IMessageReceiver
{
    public void ProcessMessage(BiDiBInputMessage message)
    {
        switch (message)
        {
            case FeedbackOccupiedMessage occupied:
                Console.WriteLine($"Node {message.Address[0]} occupied: {occupied}");
                break;
            case CommandStationStateMessage state:
                Console.WriteLine($"Command station: {state}");
                break;
        }
    }
}

bidib.Register(new MyReceiver());   // or via DI, see step 1
// bidib.Unregister(receiver);
```

Keep receivers short and hand off long work. The Monitor registers a single `BiDiBMessageForwarder` that maps each `BiDiBMessage` type to an application event.

### 5. Send messages

Fire and forget:

```csharp
var node = bidib.Nodes.First(n => n.Address.Length > 1); // pick a node, e.g. filter by VendorProductId
bidib.SendMessage(new SysIdentifyMessage(node.Address, enabled: true));
bidib.SendMessage(new CommandStationSetStateMessage(CommandStationState.BIDIB_CS_STATE_GO, node.Address));
```

Request / response (blocks until a message of the expected type arrives or the timeout elapses):

```csharp
var response = bidib.SendMessage<CommandStationProgStateMessage>(progMessage);
var withTimeout = bidib.SendMessage<FeedbackCvMessage>(pomMessage, timeout: 2000, acceptFromAnySender: true);
```

Raw access is available through `SendMessage(BiDiBMessage type, byte[] address, params byte[] parameters)`.

### 6. Work with nodes

`bidib.Nodes` holds the discovered `BiDiBNode` objects, `bidib.Boosters` the `BiDiBBoosterNode`s. Nodes expose identity (`Address`, `FullAddress`, `HexUniqueId`, `VendorProductId`, `SoftwareVersionString`, `ProtocolVersionString`), features, ports, accessories and occupancy, and know how to query them:

```csharp
foreach (var n in bidib.Nodes)
{
    n.GetFeatures();
    n.GetAccessories();
    Console.WriteLine($"{n.FullUserName} {n.VendorProductId} v{n.SoftwareVersionString}");
}
bidib.RefreshNodes();   // rescan the bus
```

## Most important types

| Type | Namespace | Role |
|---|---|---|
| `IBiDiBInterface` / `BiDiBInterface` | `org.bidib.Net.Core` | Main entry point: connect, send, register receivers, node list and events |
| `DependencyExtensions.AddBiDiBCore()` | `org.bidib.Net.Core` | DI registration |
| `IConnectionConfig`, `ISerialPortConfig`, `INetConfig`, `ISimulationConfig` | `...Controllers.Interfaces` | Connection settings you implement |
| `InterfaceConnectionType`, `ConnectionStrategyType`, `InterfaceConnectionState` | `...Enumerations` | Transport, logon behaviour, connection state |
| `ConnectionStateInfo` | `...Models` | State payload of `ConnectionStatusChanged` (`IsConnected`, `Error`, ...) |
| `IMessageReceiver` | `...Message` | Callback contract for incoming messages |
| `BiDiBInputMessage` + subclasses (`SysMagicMessage`, `FeedbackOccupiedMessage`, `CommandStationStateMessage`, ...) | `...Models.Messages.Input` | Typed received messages, tagged with `[InputMessage(BiDiBMessage.X)]` |
| `BiDiBOutputMessage` + subclasses (`SysIdentifyMessage`, `CommandStationDriveMessage`, `AccessorySetMessage`, ...) | `...Models.Messages.Output` | Typed messages to send |
| `BiDiBMessage` | `...Models` | Enum of all BiDiB message ids |
| `BiDiBNode`, `BiDiBBoosterNode`, `Node` | `...Models` | A device on the bus with features, ports, accessories, occupancy |
| `BiDiBNodeAddedEventArgs` etc. | `...Services.EventArgs` | Event payloads for node add/remove and connection changes |
| `IConnectionService`, `IConnectionControllerFactory`, `IConnectionStrategy` | `...Services` | Internals: select the transport controller and logon strategy |
| `IBiDiBMessageProcessor`, `IBiDiBMessageExtractor`, `IMessageFactory` | `...Message` | Internals: framing, parsing, dispatch to receivers |
| `IJsonService`, `IXmlService`, `IIoService` | `...Services.Interfaces` | Helper services for product/vendor data files |

Model classes for BiDiB product definitions (`Product`, `Feature`, `Port`, `Macro`, vendor CVs, firmware, ...) live in `Models.BiDiB`, `Models.VendorCv` and `Models.NodeFirmware`.

## Related packages

- `BiDiB-Library.Simulation` - simulated interface from a file (`ISimulationConfig`)
- `BiDiB-Library.NetBiDiB` - netBiDiB client/server transport (`INetConfig`)

## Threading and lifetime notes

- `IBiDiBInterface` is a singleton; call `Initialize()` once and `Cleanup()` on shutdown.
- Events and `IMessageReceiver.ProcessMessage` are raised off the UI thread; marshal to your UI thread yourself.
- `SendMessage<T>` blocks; run it off the UI thread (the Monitor wraps calls in an async execution service).
- The interface is `IDisposable`.
