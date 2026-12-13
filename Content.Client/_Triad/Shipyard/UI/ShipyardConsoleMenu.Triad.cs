using Content.Client._Triad.Shipyard.UI;

namespace Content.Client._NF.Shipyard.UI;

public sealed partial class ShipyardConsoleMenu
{
    /// <summary>Seconds of retrieve cooldown left as of the last state</summary>
    private int? _retrieveCooldownSeconds;

    private int? RetrieveCooldownLeft()
    {
        var left = _retrieveCooldownSeconds - (int)_sinceState;
        return left > 0 ? left : null;
    }

    private void DrawRetrieveButton()
    {
        var cooldown = RetrieveCooldownLeft();
        if (cooldown == null)
            _retrieveCooldownSeconds = null;

        RetrieveButton.Disabled = _retrieve.Active || _operationRunning || cooldown != null;
        RetrieveButton.Text = cooldown is { } left
            ? Loc.GetString("shipyard-console-retrieve-cooldown-button", ("time", DrydockText.Left(left)))
            : Loc.GetString("shipyard-console-retrieve-button");
        RetrieveButton.ToolTip = cooldown != null ? Loc.GetString("shipyard-console-retrieve-cooldown-tooltip") : null;
    }
}
