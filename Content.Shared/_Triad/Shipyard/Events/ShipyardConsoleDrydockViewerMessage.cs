// Triad: drydock tab.
using Content.Shared._NF.Shipyard.BUI;
using Robust.Shared.Serialization;

namespace Content.Shared._NF.Shipyard.Events;

/// <summary>
/// Triad: server -&gt; client, sent to one viewer only. Their drydock tab and balance, which the
/// shared console state must not carry since every client near the console receives it.
/// </summary>
[Serializable, NetSerializable]
public sealed class ShipyardConsoleDrydockViewerMessage : BoundUserInterfaceMessage
{
    public readonly DrydockTabState Drydock;

    public readonly int Balance;

    public ShipyardConsoleDrydockViewerMessage(DrydockTabState drydock, int balance)
    {
        Drydock = drydock;
        Balance = balance;
    }
}
