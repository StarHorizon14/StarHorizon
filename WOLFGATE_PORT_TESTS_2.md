# Тесты порта Wolfgate: прогон по одному

Обновлено: 2026-12-13 17:21. Каждый тест запускается отдельно, чтобы падение одного не портило следующий. ✅ прошёл, ❌ упал, ⬜ ещё не запускался. Сначала идут тесты ИИ.

| Раздел | Всего | ✅ | ❌ | ⬜ |
|---|---|---|---|---|
| Encounters (ИИ) | 104 | 103 | 1 | 0 |
| Modsuits | 42 | 42 | 0 | 0 |
| ShipPa | 26 | 26 | 0 | 0 |
| ShipPreview | 1 | 1 | 0 | 0 |
| ShipRepair | 1 | 1 | 0 | 0 |
| Shipyard | 12 | 12 | 0 | 0 |
| TractorBeam | 54 | 54 | 0 | 0 |
| Warheads | 7 | 7 | 0 | 0 |

## Encounters

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGEncounterTest.AdminOrdersSendAnExtorterAfterAChosenShip | 72 |  |
| ✅ | WGEncounterTest.EncounterWindowShowsThePickedEncounterAndItsOrders | 67 |  |
| ✅ | WGEncounterTest.EncounterCompletesWhileItsEscortStillFliesFormation | 75 |  |
| ✅ | WGEncounterTest.PersistentEncounterTakesNoShareOfTheCapOrBudget | 67 |  |
| ✅ | WGEncounterTest.TraderWithoutARadioOfficerCallsForHelpWhenItsPassengerIsHurt | 77 |  |
| ✅ | WGEncounterTest.ZonesIgnoreStationGrids | 67 |  |
| ✅ | WGEncounterTest.ZoneThreatIsNotAnAttackUntilTheShipFires | 68 |  |
| ✅ | WGEncounterTest.DecidedSideIsTheOneWithLivingCrew | 61 |  |
| ✅ | WGEncounterTest.EncounterBegunBesideAnotherIsNotCompletedAtOnce | 66 |  |
| ✅ | WGEncounterTest.StrandedShipsArriveWithoutFuelOrThrustersAndWait | 75 |  |
| ✅ | WGEncounterTest.AnnouncerSpeaksAndSidesShowTheirColors | 62 |  |
| ✅ | WGEncounterTest.BattleSurvivorsTurnOnTheNextEnemyAndHoldTheField | 72 |  |
| ✅ | WGEncounterTest.WarrantIsPostedOnTheBoardAndComesDownWhenTheEncounterEndsUnpaid | 61 |  |
| ✅ | WGEncounterTest.ExpiredEncounterWithdrawsItsCrewWarrant | 60 |  |
| ✅ | WGEncounterTest.AddingToTheWarrantUpdatesTheEntryInPlace | 63 |  |
| ✅ | WGEncounterTest.KillingTheFugitivePaysTheHelperAndClearsTheBoard | 65 |  |
| ✅ | WGEncounterTest.OnlyThoseBesideTheFallOrInTheFightArePaid | 67 |  |
| ✅ | WGEncounterTest.WarrantDoesNotExpireUnderThePlayersOnIt | 68 |  |
| ✅ | WGEncounterTest.AFighterWhoFellIsStillPaid | 67 |  |
| ✅ | WGEncounterTest.CrewWarrantIsTakenWhenTheShipIsGone | 65 |  |
| ✅ | WGEncounterTest.FleeingShipRunsFromAPlayerShipAndResumesItsWanderOnceClear | 62 |  |
| ✅ | WGEncounterTest.CargoNeverWallsOffARoute | 71 |  |
| ✅ | WGEncounterTest.DockingClampsHoldAShipUntilReleasedOrUnpowered | 58 |  |
| ✅ | WGEncounterTest.DockingClampsAlertEveryoneAboard | 63 |  |
| ✅ | WGEncounterTest.StealthShipsStayUnlabelledAndOffTheMarkers | 63 |  |
| ✅ | WGEncounterTest.ResolvedShipWaitsOutTheGraceAfterPlayersLeave | 66 |  |
| ✅ | WGEncounterTest.FoughtShipStaysThroughTheCombatGrace | 73 |  |
| ✅ | WGEncounterTest.DowningACrewmanCountsTowardTheReward | 64 |  |
| ✅ | WGEncounterTest.AttackedTraderRunsFromItsAttacker | 62 |  |
| ✅ | WGEncounterTest.CrewTurnOnAPlayerWhoKeepsAGunOut | 64 |  |
| ✅ | WGEncounterTest.CrewTurnOnAPlayerSeenTakingTheShipsThings | 67 |  |
| ✅ | WGEncounterTest.CrowdingCountsNearbyEncountersAndFights | 62 |  |
| ✅ | WGEncounterTest.ExtorterTakesItsTollAndLeavesThePayerAlone | 71 |  |
| ✅ | WGEncounterTest.ExtorterBoardsAShipThatRefuses | 71 |  |
| ✅ | WGEncounterTest.ExtorterBoardsAfterThreeUnansweredHails | 70 |  |
| ✅ | WGEncounterTest.ExtorterBoardsAShipThatCannotPay | 63 |  |
| ✅ | WGEncounterTest.ExtorterBoardsAShipThatHangsUp | 67 |  |
| ✅ | WGEncounterTest.ExtorterBoardsAShipThatDoesNotChoose | 72 |  |
| ✅ | WGEncounterTest.ExtorterRoamsAgainAfterItsRaid | 66 |  |
| ✅ | WGEncounterTest.ExtorterGivesUpAShipItCannotDockWith | 68 |  |
| ✅ | WGEncounterTest.ExtorterBoardsAShipItCannotRaise | 71 |  |
| ✅ | WGEncounterTest.ExtorterBoardsAShipThatCutsItsLine | 67 |  |
| ✅ | WGEncounterTest.ExtorterGivesUpAShipItCannotCatch | 67 |  |
| ✅ | WGEncounterTest.ExtortersLeaveEachOthersShipsAlone | 69 |  |
| ✅ | WGEncounterTest.TollGoesOnAWarrantWithNoBoard | 68 |  |
| ✅ | WGEncounterTest.HandsLeftBehindComeOffTheWarrantOnlyWhileTheShipIsCrewed | 73 |  |
| ✅ | WGEncounterTest.KillingAnExtortersCrewPaysTheBaseAndItsTolls | 67 |  |
| ✅ | WGEncounterTest.StrayRoundsFromAVesselFightingYourFightAreForgiven | 62 |  |
| ✅ | WGEncounterTest.PersistentShipStocksMoreFuelThanATransientOne | 69 |  |
| ✅ | WGEncounterTest.PersistentShipRestocksItsEmptiedStores | 69 |  |
| ✅ | WGEncounterTest.PersistentShipWithADryPlantRefuelsItself | 68 |  |
| ✅ | WGEncounterTest.PersistentShipWithoutAnEngineerRefuelsItself | 73 |  |
| ✅ | WGEncounterTest.EncounterRootStaysWhenItsLeadFliesOverIt | 60 |  |
| ✅ | WGEncounterTest.ZoneEngagesFreeMech | 61 |  |
| ✅ | WGEncounterTest.MechHitIsAnAttack | 61 |  |
| ✅ | WGEncounterTest.AdminEncountersStayUntilEnded | 63 |  |
| ✅ | WGEncounterTest.StationPatrolKeepsOffAnAvoidedNeighbour | 60 |  |
| ❌ | WGEncounterTest.ReactorIsFuelledChargedAndTrimmed | 70 | 1 из 1: Robust.Shared.Utility.DebugAssertException : Child entity газовая труба реактора (1283/n1283, ReactorGasPipe) was added to the parent's child set prior to being initialized? 1) SERVER: 9,335s [ERRO] system.transform: Tri |
| ✅ | WGEncounterTest.OnlyAShipDockedToAStationIsInSanctuary | 62 |  |
| ✅ | WGEncounterTest.HunterPassesOverAShipBerthedAtAStation | 64 |  |
| ✅ | WGEncounterTest.HunterDropsAPreyThatBerthsAtAStation | 63 |  |
| ✅ | WGEncounterTest.ExtorterReleasesAMarkThatBerthsAtAStation | 65 |  |
| ✅ | WGEncounterTest.ZonesIgnoreAShipBerthedAtAStation | 64 |  |
| ✅ | WGEncounterTest.SimulatedShipsSpawnWhenAPlayerComesNearAndGoBackWhenLeft | 65 |  |
| ✅ | WGEncounterTest.AJumpPlottedNearASimulatedShipSpawnsIt | 66 |  |
| ✅ | WGEncounterTest.UnwatchedSimulatedShipsFightItOutByARoll | 63 |  |
| ✅ | WGEncounterTest.SimulatedDockingCarriesOverWhenTheShipsSpawn | 66 |  |
| ✅ | WGEncounterTest.SimulatedExtortersRoamPickAMarkAndSpawnOnTheWay | 67 |  |
| ✅ | WGEncounterTest.AShipThatWasShotStaysReal | 69 |  |
| ✅ | WGEncounterTest.ASimulatedEscortKeepsPaceWithItsLead | 62 |  |
| ✅ | WGEncounterTest.AHeldShipFliesOnOnceSimulated | 65 |  |
| ✅ | WGEncounterTest.ASimulatedPatrolCirclesItsStation | 67 |  |
| ✅ | WGEncounterTest.AnEncounterEndedMidBuildLeavesNothingBehind | 64 |  |
| ✅ | WGEncounterTest.CrewsDoNotSeeStealthUntilItActsHostile | 68 |  |
| ✅ | WGEncounterTest.StealthedBoarderIsLeftAlone | 77 |  |
| ✅ | WGEncounterTest.CloakedShipInsideTheRingIsNotSeen | 70 |  |
| ✅ | WGEncounterTest.AttackOnAShipThatCloaksIsGivenUp | 71 |  |
| ✅ | WGEncounterTest.RoundStartEncounterTakesNothingFromTheBudget | 70 |  |
| ✅ | WGEncounterTest.ShipThatCannotDockLoitersThenMovesOn | 74 |  |
| ✅ | WGEncounterTest.FinishedShipWaitsForPlayersToLeaveAndLoadsNoWorld | 78 |  |
| ✅ | WGEncounterTest.EngineerRefuelsTheGeneratorFromStores | 67 |  |
| ✅ | WGEncounterTest.FighterWithoutAnEngineerRefuelsItself | 66 |  |
| ✅ | WGEncounterTest.FactionCrewCarryItsNamesAndAccent | 66 |  |
| ✅ | WGEncounterTest.DwellerHulkIsClaimedAndKept | 74 |  |
| ✅ | WGEncounterTest.EveryEncounterHullSpawnsAndTakesACrew | 68 |  |
| ✅ | WGEncounterTest.StrayingShipIsCalledBack | 78 |  |
| ✅ | WGEncounterTest.StrandedFrigateLosesAllItsThrustersAndIsRescuedByForwardThrust | 76 |  |
| ✅ | WGEncounterTest.TraderUnderWayHoldsPositionWhenHailedToStop | 70 |  |
| ✅ | WGEncounterTest.EncounterSpawnsCrewedShipsAndEndsCleanly | 68 |  |
| ✅ | WGEncounterTest.EncounterAdminControlsEncountersAndScheduler | 65 |  |
| ✅ | WGEncounterTest.EveryEncounterPrototypeSpawnsAndEnds | 66 |  |
| ✅ | WGEncounterTest.StorytellerKeepsToBudgetAndRevealsHiddenEncounters | 67 |  |
| ✅ | WGEncounterTest.ZonesWarnThenTreatIntrudersAsAttackers | 70 |  |
| ✅ | WGEncounterTest.EveryCrewProfileBodyAndLoadoutSpawns | 82 |  |
| ✅ | WGEncounterTest.HunterRaidsNearestPlayerShip | 68 |  |
| ✅ | WGEncounterTest.EncounterWaitsForAPlayerBeforeItBegins | 69 |  |
| ✅ | WGEncounterTest.WaitingBattleSidesHoldFireUntilItBegins | 68 |  |
| ✅ | WGEncounterTest.HotBattleHoldsBackUnpinnedSpawns | 65 |  |
| ✅ | WGEncounterTest.WanderingTraderSellsALimitedDiscountedStock | 64 |  |
| ✅ | WGEncounterTest.HittingOneSideAlliesAPlayerShipWithTheOther | 68 |  |
| ✅ | WGEncounterTest.KilledTraderLeavesABoxOfItsStock | 65 |  |
| ✅ | WGEncounterTest.EncounterWhoseCrewAreAllDeadIsOver | 69 |  |
| ✅ | WGEncounterVehicleInteriorTest.VehicleInteriorIsNotOpenSpaceTest | 60 |  |
| ✅ | WGTestShuttleTest.TestShuttleSpawnsWithItsCrew | 68 |  |

## Modsuits

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | ModSuitWindowTest.WindowLoads | 67 |  |
| ✅ | ModSuitWindowTest.ModulePowerColumnsAlignWithHeader | 65 |  |
| ✅ | ModsuitModuleTest.SuitDeploysSealsAndAcceptsModule | 66 |  |
| ✅ | ModsuitModuleTest.StandardSuitShipsReadyToUse | 64 |  |
| ✅ | ModsuitModuleTest.CoreAndCellAreItemSlots | 66 |  |
| ✅ | ModsuitModuleTest.CoreRejectsMediumAndHighPowerCages | 69 |  |
| ✅ | ModsuitModuleTest.RemovingStorageModuleDropsContentsAndRemovesStorage | 68 |  |
| ✅ | ModsuitModuleTest.EveryModSuitNamesItsParts | 69 |  |
| ✅ | ModsuitModuleTest.EveryPortedModuleHasAComponent | 64 |  |
| ✅ | ModsuitModuleTest.EveryModSuitStaysUnderItsSlowdownCap | 64 |  |
| ✅ | ModsuitModuleTest.SuitChargesInsideBorgCharger | 66 |  |
| ✅ | ModsuitModuleTest.SuitActivatesWithOnlyDeployedParts | 67 |  |
| ✅ | ModsuitModuleTest.EveryModSuitInstallsItsStartingModules | 64 |  |
| ✅ | ModsuitModuleTest.ModsuitShellExamineUsesLocalizedBuildSteps | 65 |  |
| ✅ | ModsuitModuleTest.NightVisionModuleShowsOverlay | 69 |  |
| ✅ | ModsuitModuleTest.ParamedicSuitGrantsHealingGauntlets | 67 |  |
| ✅ | ModsuitModuleTest.KinesisRejectsGrabsWhileIncapacitated | 65 |  |
| ✅ | ModsuitModuleTest.KinesisRejectsInvalidCursorCoordinates | 64 |  |
| ✅ | ModsuitModuleTest.KinesisHighlightTintsAndRestoresHeldSprite | 64 |  |
| ✅ | ModsuitModuleTest.ActionModulesInstallOnAWornSuit | 66 |  |
| ✅ | ModsuitModuleTest.EmpShieldProtectsTheSuitCell | 67 |  |
| ✅ | ModsuitModuleTest.AdvancedEmpWardProtectsContainedEquipment | 68 |  |
| ✅ | ModsuitModuleTest.EmptyCoreTurnsTheSuitOff | 69 |  |
| ✅ | ModsuitModuleTest.CoreScalesCellCapacityWhileInstalled | 69 |  |
| ✅ | ModsuitModuleTest.RestoredSuitModulesAreBuiltIn | 73 |  |
| ✅ | ModsuitModuleTest.VoidbootsModuleToggles | 74 |  |
| ✅ | ModsuitModuleTest.PowerCagesFitIntoACore | 71 |  |
| ✅ | ModsuitModuleTest.CoreSlotsExplainFailedInsertions | 69 |  |
| ✅ | ModsuitModuleTest.VoidbootsArePrintableButTheAegisShieldIsNot | 66 |  |
| ✅ | ModsuitModuleTest.ControllerModulesActivate | 70 |  |
| ✅ | ModsuitModuleTest.BalloonBlowerSpawnsBalloons | 71 |  |
| ✅ | ModsuitModuleTest.PepperShouldersUseTearGas | 67 |  |
| ✅ | ModsuitModuleTest.JointTorsionModulesStack | 68 |  |
| ✅ | ModsuitModuleTest.MagneticHarnessCatchesDroppedGun | 71 |  |
| ✅ | ModsuitModuleTest.ShootingAssistantSeesGunHolder | 69 |  |
| ✅ | ModsuitModuleTest.ResinMisterFoamLeavesOneWall | 69 |  |
| ✅ | ModsuitModuleTest.MicroreactorCoreRechargesItself | 67 |  |
| ✅ | ModsuitModuleTest.ModsuitHealthAnalyzerUsesInteractionRange | 65 |  |
| ✅ | ModsuitModuleTest.ModsuitTechnologiesDoNotOverlapOtherResearch | 63 |  |
| ✅ | ModsuitModuleTest.HardsuitBlocksModsuitDeploymentAndActivation | 66 |  |
| ✅ | ModsuitModuleTest.MagneticDeploymentHalvesActivationTime | 64 |  |
| ✅ | ModsuitModulesContentTest.ModulesAreFabricatedAndResearched | 63 |  |

## ShipPa

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | ShipDistressTest.DistressCallMarksAndLapses | 64 |  |
| ✅ | ShipPaFallbackTest.AirAlarmsStandInUntilASpeakerIsPlaced | 66 |  |
| ✅ | ShipPaFeedbackTest.DelayedInternetSoundFailureReachesRequestingPlayer | 70 |  |
| ✅ | ShipPaInternetSoundTest.ATrackHasOneTimelineAndClearsItself | 64 |  |
| ✅ | ShipPaInternetSoundTest.ManySpeakersShareOneServerBroadcast | 63 |  |
| ✅ | ShipPaListenerTest.ListenerHandoffsPowerLossPriorityAndReleaseStayBounded | 64 |  |
| ✅ | ShipPaListenerTest.ReplicatedTimelineWaitsForAssetAndReleaseCannotRestartIt | 66 |  |
| ✅ | ShipPaListenerTest.ScheduledAnnouncementIsPreparedWithoutConsumingItsOpening | 64 |  |
| ✅ | ShipPaListenerTest.CaptionsKeepUrgentTextButAllowEscalationAndGridChanges | 64 |  |
| ✅ | ShipPaPlaylistTest.FirstLinkStartsAtOnceAndTheRestQueueInOrder | 65 |  |
| ✅ | ShipPaPlaylistTest.TheNextLinkStartsWhenATrackEnds | 67 |  |
| ✅ | ShipPaPlaylistTest.SkipStartsTheNextLinkAndIsPaced | 66 |  |
| ✅ | ShipPaPlaylistTest.RemoveNamesAnEntryByIdAndClearKeepsThePlayingTrack | 66 |  |
| ✅ | ShipPaPlaylistTest.StopEndsTheTrackAndEmptiesTheQueue | 64 |  |
| ✅ | ShipPaPlaylistTest.TheQueueHoldsAtMostItsCap | 63 |  |
| ✅ | ShipPaPlaylistTest.TheRequestCooldownPacesNewTracksButNotTheQueue | 65 |  |
| ✅ | ShipPaPlaylistTest.ARefusedLinkIsDroppedAndTheQueueMovesOn | 67 |  |
| ✅ | ShipPaPlaylistTest.TheQueueWaitsWhileNoSpeakerWorks | 69 |  |
| ✅ | ShipPaPlaylistTest.BadRequestsChangeNothing | 68 |  |
| ✅ | ShipPaPlaylistTest.PlayerRequestsOffRefusesNewLinks | 68 |  |
| ✅ | ShipPaPlaylistTest.StoppingEveryInternetSoundEmptiesEveryShipsQueue | 66 |  |
| ✅ | ShipPaPlaylistTest.TheQueueWaitsWhileTheServerIsAtItsTrackCap | 66 |  |
| ✅ | ShipPaPlaylistTest.LinksThatFailToFetchLaterAreDroppedAndTheQueueMovesOn | 64 |  |
| ✅ | ShipPaStopTest.StopReleasesCooldownOnlyWhenTrackExists | 60 |  |
| ✅ | ShipPaTest.ShipPaLifecycleTest | 65 |  |
| ✅ | ShipPaVolumeTest.VolumeIsClampedToTheAllowedRange | 68 |  |

## ShipPreview

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGShipPreviewTest.PreviewedShipSpritesCanBeChanged | 70 |  |

## ShipRepair

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | HullSectionTest.ReattachTimeGrowsWithTheSectionAndIsCapped | 1 |  |

## Shipyard

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | AgentIdShipPurchaseTest.AgentIdBecomesOwnerKey | 74 |  |
| ✅ | AgentIdShipPurchaseTest.VoucherGetsNoRecord | 71 |  |
| ✅ | UsedShipContainedUnsavableTest.MechInACrateComesAlong | 72 |  |
| ✅ | UsedShipContainedUnsavableTest.MechInsideACarriedMechComesAlong | 73 |  |
| ✅ | VesselShipyardTest.VesselGameMapsKeyStationByVesselId | 72 |  |
| ✅ | VesselShipyardTest.VesselSeatsHoldOccupants | 395 | перепроверен на первой машине после исправления |
| ✅ | WGHullRetireTest.CopyLoadsUnpausedAndHullGoes | 70 |  |
| ✅ | WGHullRetireTest.EntityGoneMidCopyStillCopies | 79 |  |
| ✅ | WGHullRetireTest.UnwrittenEntityDeletedRestartsWithoutStripping | 447 |  |
| ✅ | WGHullRetireTest.RestartsRunningOutFailTheCopyWithoutStripping | 311 |  |
| ✅ | WGHullRetireTest.HullDeletedMeanwhileEndsTheCopy | 66 |  |
| ✅ | WGHullRetireTest.GhostStaysBehind | 2 | перепроверен на первой машине после исправления |

## TractorBeam

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | TractorBeamArcTest.SourceRotationDrivesTargetAlongArcWithReciprocalMomentumAndPowerCost | 67 |  |
| ✅ | TractorBeamArcTest.SidewaysTargetMotionTurnsArrestorAndConservesAngularMomentum | 71 |  |
| ✅ | TractorBeamArcTest.CapturedBearingFollowsSourcePoseAfterRotationStops | 66 |  |
| ✅ | TractorBeamAudioTest.BeamAssetsLoadAsFullLengthMonoClips | 64 |  |
| ✅ | TractorBeamAudioTest.EngagementAndDisengagementPlayOnceAcrossBothHulls | 66 |  |
| ✅ | TractorBeamAudioTest.CoordinatedBeamsShareOneHullLoopUntilTheLastBeamReleases | 65 |  |
| ✅ | TractorBeamAudioTest.PowerLossDuringGraceStopsAudioEvenWhileCaptureIsRetained | 65 |  |
| ✅ | TractorBeamAudioTest.RotationalResistanceCreaksOnBothShipsWithCooldownAndIdleStaysQuiet | 64 |  |
| ✅ | TractorBeamAutoCatchTest.CatchesGridsInTheInnerZoneAndLocksThem | 66 |  |
| ✅ | TractorBeamCollectionAccelerationTest.LooseObjectsAndNormalMobsReceiveAmplifiedFieldPull | 67 |  |
| ✅ | TractorBeamCollectionAccelerationTest.CaughtObjectsKeepAcceleratingBeyondTheOldCollectionSpeed | 67 |  |
| ✅ | TractorBeamCollectionAccelerationTest.UnpoweredCollectionDoesNotAccelerateAnAlreadyIncomingObject | 65 |  |
| ✅ | TractorBeamCollectionAccelerationTest.SustainedCollectionSharesTheDishForceBudgetAndConservesMomentum | 64 |  |
| ✅ | TractorBeamCollectionTest.TargetFanCannotCollectDebrisOrGridsOutsideDishOperatingSector | 65 |  |
| ✅ | TractorBeamCollectionTest.ActiveConeCollectsOnlyLooseDebrisInsideItsFiniteFan | 66 |  |
| ✅ | TractorBeamCollectionTest.ConeCollectsDynamicGridsWithoutSeparatelyPullingTheirContents | 67 |  |
| ✅ | TractorBeamCollectionTest.PrimaryAndCollectedBodiesShareOneForceAndPowerBudget | 66 |  |
| ✅ | TractorBeamCollectionTest.GracePeriodDoesNotLetAnUnpoweredDishCollectDebris | 67 |  |
| ✅ | TractorBeamCollectionTest.PullReelsThePrimaryTargetWhileHoldRetainsSeparation | 69 |  |
| ✅ | TractorBeamConsoleTest.ReleasedDishCannotRecaptureUntilCooldownExpires | 69 |  |
| ✅ | TractorBeamConsoleTest.ShieldsBlockAcquisitionButPreserveExistingCapturePinAndRangeControls | 62 |  |
| ✅ | TractorBeamConsoleTest.StoppedPinAvailabilityToleratesOnlySmallPowerAllocationLag | 67 |  |
| ✅ | TractorBeamConsoleTest.PinAvailabilityExplainsTheActualStopOrPowerRequirement | 69 |  |
| ✅ | TractorBeamConsoleTest.StoppedCaptureCanPinWithoutRecapturingPoseAndHoldExitsPin | 68 |  |
| ✅ | TractorBeamConsoleTest.PinRejectsTargetsThatAreNotCapturedStoppedAndFullyPowered | 69 |  |
| ✅ | TractorBeamConsoleTest.ConsoleSwitchesHoldAndPullWithoutRefreshingLockGrace | 64 |  |
| ✅ | TractorBeamConsoleTest.ConsoleLocksWithoutRatchetAndReleasesDuringCooldown | 65 |  |
| ✅ | TractorBeamConsoleTest.ConsoleRejectsInvalidCommands | 68 |  |
| ✅ | TractorBeamConsoleWindowTest.ReopeningRestoresCaptureAndKeepsCommandsVisibleAndRangeEditable | 70 |  |
| ✅ | TractorBeamConsoleWindowTest.DisabledPinKeepsTheServerReasonInItsTooltip | 69 |  |
| ✅ | TractorBeamDistanceLoadTest.StationaryDistanceConsumesPowerWithoutInventingMechanicalStrain | 69 |  |
| ✅ | TractorBeamDistanceLoadTest.EqualResistanceCostsMoreAndHasLessAvailableAuthorityAtLongRange | 71 |  |
| ✅ | TractorBeamDistanceLoadTest.UnfundedDistanceBaselineHasNoAuthorityAndHardwarePowerLossReleasesAfterGrace | 69 |  |
| ✅ | TractorBeamHoldRestraintTest.HoldResistsClosingVelocityAndPendingThrustWithPowerLimitedReaction | 71 |  |
| ✅ | TractorBeamHoldRestraintTest.HoldAndPullResistBothRotationDirectionsAndQueuedGyros | 70 |  |
| ✅ | TractorBeamHoldRestraintTest.HoldRestoresCapturedAngleAcrossWraparoundWithoutRecapturingDrift | 77 |  |
| ✅ | TractorBeamHoldRestraintTest.HoldRestoresOriginalDistanceAfterTargetDriftsCloser | 77 |  |
| ✅ | TractorBeamOverloadTest.SustainedOverloadBreaksCaptureButBriefSpikesRecover | 79 |  |
| ✅ | TractorBeamRangeTest.SetRangeReelsExistingHoldOrPinAtConfiguredSpeedThenHoldsWithoutRecapturing | 74 |  |
| ✅ | TractorBeamRangeTest.InvalidRangeCommandsCannotAcquireOrChangeCapture | 71 |  |
| ✅ | TractorBeamSmallDishTest.SmallDishRestrainsWithinItsPowerBudgetAndReleasesBeyondItsShorterRange | 72 |  |
| ✅ | TractorBeamSmallDishTest.PoweredSmallDishHoldsSmallerCraftAgainstSustainedThrust | 72 |  |
| ✅ | TractorBeamStationKeepingTest.OnlyActivePoweredSourceRequestsActualShuttleBrakes | 73 |  |
| ✅ | TractorBeamStationKeepingTest.BrakingRequiresThrustInTheOpposingDirection | 73 |  |
| ✅ | TractorBeamStationKeepingTest.PilotOverridesTranslationAndRotationIndependently | 75 |  |
| ✅ | TractorBeamStationKeepingTest.SustainedPinnedResistanceNeedsRealCounterthrust | 70 |  |
| ✅ | TractorBeamStationKeepingTest.LateStationKeepingReplacesManualBrakingWithoutDoublingThrust | 73 |  |
| ✅ | TractorBeamTest.PinCountersQueuedThrustAndTorqueChargesPowerAndSlipsDuringBrownout | 76 |  |
| ✅ | TractorBeamTest.SidewaysRestraintPreservesLockBearingAndSharesPowerBudget | 74 |  |
| ✅ | TractorBeamTest.CoordinatedShipsCombineAuthorityWithoutCreatingMomentum | 76 |  |
| ✅ | TractorBeamTest.PoweredBeamConservesMomentumAndRespondsToResistance | 73 |  |
| ✅ | TractorBeamTest.InvalidLocksReleaseAndResetPower | 77 |  |
| ✅ | TractorCaptureWarningTest.HiddenAttackerIdentityStaysAnonymousWithoutSuppressingCaptureWarning | 78 |  |
| ✅ | TractorCaptureWarningTest.VictimHelmNamesDistinctActiveArrestorsAndClearsOnReleasePowerLossAndDeletion | 72 |  |

## Warheads

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGWarheadTest.CountdownDetonatesAndLeavesFallout | 72 |  |
| ✅ | WGWarheadTest.DisarmStopsTheCountdown | 71 |  |
| ✅ | WGWarheadTest.TwoKeysFromTwoPeopleArm | 70 |  |
| ✅ | WGWarheadTest.DeleteGridPayloadRemovesTheGrid | 68 |  |
| ✅ | WGWarheadTest.EraseRadiusWipesGroundZero | 71 |  |
| ✅ | WGWarheadTest.BlastRadiusEstimateGrowsWithYield | 1 |  |
| ✅ | WGWarheadWiresTest.OneWireDisarmsTheOtherDetonates | 66 |  |
