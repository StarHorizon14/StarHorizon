// LuaWorld/LuaCorp - This file is licensed under AGPLv3
// Copyright (c) 2026 LuaWorld/LuaCorp
// See AGPLv3.txt for details.

using Content.Server.Shuttles;
using Content.Server.Shuttles.Components;
using Content.Shared._NF.CCVar;
using Content.Shared._NF.Shipyard.Components;
using Content.Shared._NF.Shipyard.Prototypes;
using Robust.Shared.Utility;
using System.Diagnostics.CodeAnalysis;

namespace Content.Server._NF.Shipyard.Systems;
public sealed partial class ShipyardSystem
{
    /// <summary>
    /// Mod for TryPurchaseShuttle
    /// </summary>
    /// <param name="consoleUid"></param>
    /// <param name="stationUid"></param>
    /// <param name="shuttlePath"></param>
    /// <param name="shuttleEntityUid"></param>
    /// <param name="atmos">Horizon: атмосфера, выбранная в консоли; null - атмосфера из карты шаттла</param>
    /// <returns></returns>
    public bool TryPurchaseShuttleToDock(EntityUid consoleUid, EntityUid stationUid, ResPath shuttlePath, [NotNullWhen(true)] out EntityUid? shuttleEntityUid, ShuttleAtmospherePrototype? atmos = null) // Horizon: atmos
    {
        shuttleEntityUid = null;
        if (!TryComp<ShipyardConsoleComponent>(consoleUid, out var console)) return false;
        if (console.SelectedDockPort.HasValue)
        {
            var selectedDockEntity = GetEntity(console.SelectedDockPort.Value);
            if (TryComp<DockingComponent>(selectedDockEntity, out var dockComp))
            {
                if (dockComp.Docked) return TryPurchaseShuttle(stationUid, shuttlePath, out shuttleEntityUid, atmos);
                var dockXform = Transform(selectedDockEntity);
                var targetGridUid = dockXform.GridUid;
                if (targetGridUid != null)
                {
                    if (TryAddShuttle(shuttlePath, out var shuttleGrid) && TryComp<ShuttleComponent>(shuttleGrid.Value, out var shuttleComponent))
                    {
                        var config = _docking.GetDockingConfigForGridDock( shuttleGrid.Value, targetGridUid.Value, selectedDockEntity, priorityTag: null, dockType: dockComp.DockType);
                        if (config != null)
                        {
                            // Horizon: эта ветка не проходит через TryPurchaseShuttle, атмосферу ставим здесь
                            if (atmos != null && _configManager.GetCVar(NFCCVars.ShipyardCustomAtmos))
                                SetShuttleAtmosphere(shuttleGrid.Value, atmos);
                            _shuttle.FTLDock((shuttleGrid.Value, Transform(shuttleGrid.Value)), config);
                            shuttleEntityUid = shuttleGrid.Value;
                            return true;
                        }
                        else { QueueDel(shuttleGrid.Value); }
                    }
                }
            }
        }
        // Fallback
        return TryPurchaseShuttle(stationUid, shuttlePath, out shuttleEntityUid, atmos);
    }
}

