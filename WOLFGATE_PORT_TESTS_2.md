# Тесты порта Wolfgate: прогон по одному

Обновлено: 2026-12-13 14:04. Каждый тест запускается отдельно, чтобы падение одного не портило следующий. ✅ прошёл, ❌ упал, ⬜ ещё не запускался. Сначала идут тесты ИИ.

| Раздел | Всего | ✅ | ❌ | ⬜ |
|---|---|---|---|---|
| Encounters (ИИ) | 115 | 88 | 27 | 0 |
| Boombox | 2 | 2 | 0 | 0 |
| Cockpit | 4 | 4 | 0 | 0 |
| Companies | 4 | 4 | 0 | 0 |
| DoomArcade | 8 | 8 | 0 | 0 |
| Drones | 1 | 1 | 0 | 0 |
| GameHub | 10 | 10 | 0 | 0 |
| Modsuits | 42 | 41 | 1 | 0 |
| NanoChat | 7 | 7 | 0 | 0 |
| ProfileSaves | 1 | 1 | 0 | 0 |
| ShipAccess | 25 | 25 | 0 | 0 |
| ShipCombat | 2 | 2 | 0 | 0 |
| ShipMissiles | 2 | 2 | 0 | 0 |
| ShipPa | 26 | 7 | 12 | 7 |
| ShipPreview | 1 | 0 | 0 | 1 |
| ShipRepair | 1 | 0 | 0 | 1 |
| Shipyard | 12 | 0 | 0 | 12 |
| TractorBeam | 54 | 0 | 0 | 54 |
| Warheads | 7 | 0 | 0 | 7 |

## Encounters

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ❌ | WGEncounterTest.AbductorHullsHaveACell | 88 | 1 из 1: Robust.Shared.Prototypes.UnknownPrototypeException : Unknown VesselPrototype prototype: Bastion |
| ❌ | WGEncounterTest.GrabbersStunCuffAndStrapSomeoneIn | 66 | 1 из 1: SERVER: 5,686s [ERRO] system.w_g_encounter: Encounter WGTestAbductor could not spawn ship 'abductor'. Exception: |
| ❌ | WGEncounterTest.HailPaidRansomHoldsTheShipForCollection | 69 | 1 из 1: SERVER: 6,167s [ERRO] system.w_g_encounter: Encounter WGTestAbductor could not spawn ship 'abductor'. Exception: |
| ❌ | WGEncounterTest.CrewSparingCrewedShipsHoldsFireOnThem | 70 | 1 из 1: Robust.Shared.Prototypes.UnknownPrototypeException : Unknown VesselPrototype prototype: Bastion |
| ❌ | WGEncounterTest.AbductorBatonsNeverRunFlat | 72 | 1 из 1: SERVER: 5,848s [ERRO] system.w_g_encounter: Encounter WGTestAbductor could not spawn ship 'abductor'. Exception: |
| ❌ | WGEncounterTest.AdminBoardOrderFliesAnAbductorToTheShip | 74 | 1 из 1: SERVER: 5,981s [ERRO] system.w_g_encounter: Encounter WGTestAbductor could not spawn ship 'abductor'. Exception: |
| ❌ | WGEncounterTest.PaidRansomSendsThePrisonerHome | 65 | 1 из 1: SERVER: 5,192s [ERRO] system.w_g_encounter: Encounter WGTestAbductor could not spawn ship 'abductor'. Exception: |
| ❌ | WGEncounterTest.UnpaidPrisonerIsHeldThenSentHome | 66 | 1 из 1: SERVER: 5,605s [ERRO] system.w_g_encounter: Encounter WGTestAbductor could not spawn ship 'abductor'. Exception: |
| ❌ | WGEncounterTest.DeadCrewLeaveTheCellDoorOpen | 66 | 1 из 1: SERVER: 5,548s [ERRO] system.w_g_encounter: Encounter WGTestAbductor could not spawn ship 'abductor'. Exception: |
| ✅ | WGEncounterTest.AdminOrdersSendAnExtorterAfterAChosenShip | 72 |  |
| ✅ | WGEncounterTest.EncounterWindowShowsThePickedEncounterAndItsOrders | 67 |  |
| ✅ | WGEncounterTest.EncounterCompletesWhileItsEscortStillFliesFormation | 75 |  |
| ✅ | WGEncounterTest.PersistentEncounterTakesNoShareOfTheCapOrBudget | 67 |  |
| ❌ | WGEncounterTest.TraderWithoutARadioOfficerCallsForHelpWhenItsPassengerIsHurt | 65 | 1 из 1: SERVER: 5,690s [ERRO] system.w_g_encounter: Encounter WGTestAuditTrader could not spawn ship 'trader'. Exception: |
| ✅ | WGEncounterTest.ZonesIgnoreStationGrids | 67 |  |
| ✅ | WGEncounterTest.ZoneThreatIsNotAnAttackUntilTheShipFires | 68 |  |
| ✅ | WGEncounterTest.DecidedSideIsTheOneWithLivingCrew | 61 |  |
| ✅ | WGEncounterTest.EncounterBegunBesideAnotherIsNotCompletedAtOnce | 66 |  |
| ❌ | WGEncounterTest.StrandedShipsArriveWithoutFuelOrThrustersAndWait | 68 | 1 из 1: Assert.That(found, Is.GreaterThan(0)) Expected: greater than 0 But was:  0 |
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
| ❌ | WGEncounterTest.EveryFugitiveTierPostsAWarrantAndClimbs | 58 | 1 из 1: Robust.Shared.Prototypes.UnknownPrototypeException : Unknown WGEncounterPrototype prototype: WGEncounterFugitivePetty |
| ❌ | WGEncounterTest.CargoNeverWallsOffARoute | 61 | 1 из 2: SERVER: 4,844s [ERRO] system.w_g_encounter: Encounter WGTestFuelHub could not spawn ship 'hub'. Exception: |
| ✅ | WGEncounterTest.DockingClampsHoldAShipUntilReleasedOrUnpowered | 58 |  |
| ✅ | WGEncounterTest.DockingClampsAlertEveryoneAboard | 63 |  |
| ✅ | WGEncounterTest.StealthShipsStayUnlabelledAndOffTheMarkers | 63 |  |
| ✅ | WGEncounterTest.ResolvedShipWaitsOutTheGraceAfterPlayersLeave | 66 |  |
| ❌ | WGEncounterTest.FoughtShipStaysThroughTheCombatGrace | 64 | 1 из 1: A player ship's hit is a fight. Assert.That(comp.Ships["lead"].LastFought, Is.EqualTo(timing.CurTime)) Expected: 00:00:01.1666655 But was:  null |
| ✅ | WGEncounterTest.DowningACrewmanCountsTowardTheReward | 64 |  |
| ✅ | WGEncounterTest.AttackedTraderRunsFromItsAttacker | 62 |  |
| ✅ | WGEncounterTest.CrewTurnOnAPlayerWhoKeepsAGunOut | 64 |  |
| ❌ | WGEncounterTest.CrewTurnOnAPlayerSeenTakingTheShipsThings | 64 | 1 из 1: The ship's things are marked as its crew's. Assert.That(item, Is.Not.EqualTo(EntityUid.Invalid)) Expected: not equal to 0 But was:  0 |
| ✅ | WGEncounterTest.CrowdingCountsNearbyEncountersAndFights | 62 |  |
| ❌ | WGEncounterTest.ExtorterTakesItsTollAndLeavesThePayerAlone | 68 | 1 из 1: The admin's line says what it is doing and what its warrant pays. Assert.That(detail, Does.StartWith("Active").And.Contain(system.ExtortStatus(scene.Ship)!).And.Contain("pool")) Expected: String starting with "Active" an |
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
| ❌ | WGEncounterTest.TollGoesOnAWarrantWithNoBoard | 64 | 1 из 1: SERVER: 6,846s [WARN] system.w_g_encounter_bounty: Encounter WGTestExtorter could not post its warrant: the bounty board is not up. It stands unposted. Exception: |
| ✅ | WGEncounterTest.HandsLeftBehindComeOffTheWarrantOnlyWhileTheShipIsCrewed | 73 |  |
| ✅ | WGEncounterTest.KillingAnExtortersCrewPaysTheBaseAndItsTolls | 67 |  |
| ✅ | WGEncounterTest.StrayRoundsFromAVesselFightingYourFightAreForgiven | 62 |  |
| ❌ | WGEncounterTest.PersistentShipStocksMoreFuelThanATransientOne | 58 | 1 из 1: SERVER: 4,834s [ERRO] system.w_g_encounter: Encounter WGTestFuelHub could not spawn ship 'hub'. Exception: |
| ❌ | WGEncounterTest.PersistentShipRestocksItsEmptiedStores | 59 | 1 из 1: It has an engineer. Assert.That(state.AutoRefuel, Is.False) Expected: False But was:  True |
| ❌ | WGEncounterTest.PersistentShipWithADryPlantRefuelsItself | 56 | 1 из 1: SERVER: 4,655s [ERRO] system.w_g_encounter: Encounter WGTestFuelHub could not spawn ship 'hub'. Exception: |
| ❌ | WGEncounterTest.PersistentShipWithoutAnEngineerRefuelsItself | 56 | 1 из 1: SERVER: 5,024s [ERRO] system.w_g_encounter: Encounter WGTestFuelHub could not spawn ship 'hub'. Exception: |
| ✅ | WGEncounterTest.EncounterRootStaysWhenItsLeadFliesOverIt | 60 |  |
| ✅ | WGEncounterTest.ZoneEngagesFreeMech | 61 |  |
| ✅ | WGEncounterTest.MechHitIsAnAttack | 61 |  |
| ✅ | WGEncounterTest.AdminEncountersStayUntilEnded | 63 |  |
| ✅ | WGEncounterTest.StationPatrolKeepsOffAnAvoidedNeighbour | 60 |  |
| ❌ | WGEncounterTest.ReactorIsFuelledChargedAndTrimmed | 65 | 1 из 1: Robust.Shared.Utility.DebugAssertException : Child entity газовая труба реактора (1132/n1132, ReactorGasPipe) was added to the parent's child set prior to being initialized? 1) SERVER: 7,503s [ERRO] system.transform: Tri |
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
| ❌ | WGEncounterTest.EngineerRefuelsTheGeneratorFromStores | 72 | 1 из 1: One engineer is posted by the plant. Assert.That(engineers, Is.EqualTo(1)) Expected: 1 But was:  0 |
| ❌ | WGEncounterTest.FighterWithoutAnEngineerRefuelsItself | 67 | 1 из 1: Assert.That(generator, Is.Not.EqualTo(default(EntityUid))) Expected: not equal to 0 But was:  0 |
| ❌ | WGEncounterTest.FactionCrewCarryItsNamesAndAccent | 66 | 1 из 1: A Union service card. Assert.That(SEntMan.GetComponent‹MetaDataComponent>(card.Value).EntityPrototype?.ID, Does.StartWith("USSP")) Expected: String starting with "USSP" But was:  "MercenaryIDCard" |
| ✅ | WGEncounterTest.DwellerHulkIsClaimedAndKept | 74 |  |
| ✅ | WGEncounterTest.EveryEncounterHullSpawnsAndTakesACrew | 68 |  |
| ✅ | WGEncounterTest.StrayingShipIsCalledBack | 78 |  |
| ❌ | WGEncounterTest.MixedLotCratesPackEveryRoll | 69 | 1 из 1: Assert.That(lots, Has.Count.GreaterThanOrEqualTo(8)) Expected: property Count greater than or equal to 8 But was:  0 |
| ❌ | WGEncounterTest.StrandedFrigateLosesAllItsThrustersAndIsRescuedByForwardThrust | 65 | 1 из 1: SERVER: 5,370s [ERRO] system.w_g_encounter: Encounter WGTestStoryStrandedFrigate could not spawn ship 'frigate'. Exception: |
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

## Boombox

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGBoomboxTest.BoomboxRefusesBadLinksAndToggles | 63 |  |
| ✅ | WGBoomboxTest.PlaylistLinksAndEntries | 1 |  |

## Cockpit

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGCockpitSeatTest.OrdinarySeatFamiliesRetainBuckleAndHelmRequirements | 65 |  |
| ✅ | WGCockpitSmokeTest.CockpitOpensEveryPageAndRestoresTheConsole | 66 |  |
| ✅ | WGCockpitSmokeTest.OpeningTheHelmWhileSeatedEntersTheCockpit | 67 |  |
| ✅ | WGCockpitSmokeTest.GunneryConsoleBuildsAndListsAWeapon | 65 |  |

## Companies

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGCompanyTest.ApplicationsOpenAccessAndLoadouts | 67 |  |
| ✅ | WGCompanyTest.MembersJoinAsTheirRank | 70 |  |
| ✅ | WGCompanyTest.PayrollPaysPlayedHoursAndTakesCuts | 67 |  |
| ✅ | WGCompanyTest.CompaniesPersistWithRanksAndMoney | 66 |  |

## DoomArcade

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | DoomArcadeTest.LevelRendersAndPlayerWalks | 65 |  |
| ✅ | DoomArcadeTest.Phase2LevelRendersAndPlayerWalks | 66 |  |
| ✅ | DoomArcadeTest.Phase2TitleLoopPlaysItsDemos | 67 |  |
| ✅ | DoomArcadeTest.EachGameKeepsItsOwnSaves | 67 |  |
| ✅ | DoomArcadeTest.SaveGamesOutliveTheSession | 65 |  |
| ✅ | DoomArcadeTest.LevelMusicStartsWithSoundEnabled | 74 |  |
| ✅ | DoomArcadeTest.MusicTrackRendersSound | 74 |  |
| ✅ | DoomArcadeTest.CabinetOpensWindow | 69 |  |

## Drones

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGDroneFireGuardTest.DroneSparesItsCarrierAndFaction | 70 |  |

## GameHub

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGGameHubTest.ScoreRewardsCompletionAndSpeed | 1 |  |
| ✅ | WGGameHubTest.DataDownloadsToClient | 71 |  |
| ✅ | WGGameHubTest.DataDownloadsOverTheNetwork | 116 |  |
| ✅ | WGGameHubTest.ManifestForDisconnectedClientIsDropped | 71 |  |
| ✅ | WGGameHubTest.FinishedLevelsPayPrizesAndReachLeaderboard | 66 |  |
| ✅ | WGGameHubTest.NearbyPlayersHearTheGame | 70 |  |
| ✅ | WGGameHubTest.NearbyGamesShareTheVolume | 1 |  |
| ✅ | WGGameHubTest.ARowOfCabinetsStaysWithinTheLimits | 69 |  |
| ✅ | WGGameHubTest.PdasGetTheGamehub | 66 |  |
| ✅ | WGGameHubTest.WolfgateSellsTheCabinet | 67 |  |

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
| ❌ | ModsuitModuleTest.NightVisionModuleShowsOverlay | 64 | 1 из 1: SERVER: 6,643s [WARN] system.pvs: Client integration_1 requested full state on tick 23. Last Acked: 541. Curtick: 542. Exception: |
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

## NanoChat

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | NanoChatEffectTest.EffectsAndDrunkTyping | 62 |  |
| ✅ | NanoChatGroupTest.RoomsAddKickAndLeave | 65 |  |
| ✅ | NanoChatGroupTest.CompanyGroupFollowsMembership | 64 |  |
| ✅ | NanoChatGroupTest.CompanyGroupHasNoMemberLimit | 64 |  |
| ✅ | NanoChatTest.CardsGetDistinctNumbers | 68 |  |
| ✅ | NanoChatTest.MessageNeedsSignalAndIsRateLimited | 64 |  |
| ✅ | NanoChatTest.GhostsSeeMessagesUnlessSubtle | 64 |  |

## ProfileSaves

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | TraitResaveTest.ResavingKeepsTraits | 68 |  |

## ShipAccess

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | ShipAccessAiTest.ShipAiOpensItsOwnLockedDoorsTest | 65 |  |
| ✅ | ShipAccessCodeTest.DoorCodeOpensAndMissesLockOut | 64 |  |
| ✅ | ShipAccessCodeTest.ShipCodeOpensCodeDoorsWithoutTheirOwn | 68 |  |
| ✅ | ShipAccessCodeTest.CodeKeepsTheNormalDoorChecks | 66 |  |
| ✅ | ShipAccessCodeTest.CodesAreNeverNetworked | 1 |  |
| ✅ | ShipAccessCrewTest.CrewModeAndDoorRuleFollowMembershipWithoutGrantingOwnership | 74 |  |
| ✅ | ShipAccessCrewTest.ConsoleRequiresOwnerAndValidCrewForCrewSettings | 70 |  |
| ✅ | ShipAccessDeadStationKeyTest.CardFromADeletedStationHasNoKey | 67 |  |
| ✅ | ShipAccessDoorRuleTest.RulesDecideAtTheDoor | 66 |  |
| ✅ | ShipAccessDoorRuleTest.SetAllGivesEveryDoorOneRule | 64 |  |
| ✅ | ShipAccessDoorRuleTest.SealingAnOpenDoorBoltsItOnceShut | 62 |  |
| ✅ | ShipAccessDoorRuleTest.RuleTakesOverReaderOnUnlockedShip | 65 |  |
| ✅ | ShipAccessDoorRuleTest.ResaleClearsCodesRulesAndSeals | 64 |  |
| ✅ | ShipAccessTest.OwnerAddsHeldCardWithoutItsHolder | 66 |  |
| ✅ | ShipAccessTest.DeedAndListedCardsGateLockedDoors | 70 |  |
| ✅ | ShipAccessTest.AdminGhostOpensLockedShipDoors | 68 |  |
| ✅ | ShipAccessTest.RefusalDeniesLikeAnAirlockAndHackingBypasses | 66 |  |
| ✅ | ShipAccessTest.LockableButtonsFollowTheShipLock | 64 |  |
| ✅ | ShipAccessTest.PurchaseWithoutOwnerKeyStaysUnlocked | 67 |  |
| ✅ | ShipAccessTest.OwnerKeysFollowTheDeed | 66 |  |
| ✅ | ShipAccessTest.ScreenLoadsAndShowsEmptyState | 62 |  |
| ✅ | ShipAccessTest.ClientPredictsLockedDoorsLikeTheServer | 63 |  |
| ✅ | ShipAccessTest.ClientSeesTheDeedAndGetsTheEditableTab | 66 |  |
| ✅ | ShipAccessTest.NoticesAreNotClippedAtTheHelmSizes | 64 |  |
| ✅ | ShipAccessTest.WrappedLabelBreaksToItsWidth | 63 |  |

## ShipCombat

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGTurretTraverseTest.GunHoldsFireUntilLaid | 65 |  |
| ✅ | WGTurretTraverseTest.GunStopsAtTheEdgeOfItsFiringArc | 62 |  |

## ShipMissiles

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGMissileFlightTest.LaunchesAndLeads | 63 |  |
| ✅ | WGMissileFlightTest.SoftLaunchTakesTheBearing | 63 |  |

## ShipPa

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | ShipDistressTest.DistressCallMarksAndLapses | 64 |  |
| ✅ | ShipPaFallbackTest.AirAlarmsStandInUntilASpeakerIsPlaced | 66 |  |
| ❌ | ShipPaFeedbackTest.DelayedInternetSoundFailureReachesRequestingPlayer | 65 | 1 из 1: The accepted request should remain tracked until its fetch fails. Assert.That(internet.IsPlayingOn(grid), Is.True) Expected: True But was:  False |
| ✅ | ShipPaInternetSoundTest.ATrackHasOneTimelineAndClearsItself | 64 |  |
| ✅ | ShipPaInternetSoundTest.ManySpeakersShareOneServerBroadcast | 63 |  |
| ✅ | ShipPaListenerTest.ListenerHandoffsPowerLossPriorityAndReleaseStayBounded | 64 |  |
| ❌ | ShipPaListenerTest.ReplicatedTimelineWaitsForAssetAndReleaseCannotRestartIt | 67 | 1 из 1: Assert.That(Voices(em), Is.Empty) Expected: ‹empty> But was:  ‹ ‹Content.Shared._WG.ShipPa.ShipPaAudioComponent> > |
| ✅ | ShipPaListenerTest.ScheduledAnnouncementIsPreparedWithoutConsumingItsOpening | 64 |  |
| ✅ | ShipPaListenerTest.CaptionsKeepUrgentTextButAllowEscalationAndGridChanges | 64 |  |
| ❌ | ShipPaPlaylistTest.FirstLinkStartsAtOnceAndTheRestQueueInOrder | 70 | 1 из 1: Nothing was playing, so the first link should start at once. Assert.That(internet.IsPlayingOn(grid), Is.True) Expected: True But was:  False |
| ❌ | ShipPaPlaylistTest.TheNextLinkStartsWhenATrackEnds | 66 | 1 из 1: The queue should carry straight on. Assert.That(internet.IsPlayingOn(grid), Is.True) Expected: True But was:  False |
| ❌ | ShipPaPlaylistTest.SkipStartsTheNextLinkAndIsPaced | 69 | 1 из 1: System.Collections.Generic.KeyNotFoundException : Entity 2 does not have a component of type Content.Shared._WG.ShipPa.ShipPaPlaylistComponent |
| ❌ | ShipPaPlaylistTest.RemoveNamesAnEntryByIdAndClearKeepsThePlayingTrack | 69 | 1 из 1: System.Collections.Generic.KeyNotFoundException : Entity 2 does not have a component of type Content.Shared._WG.ShipPa.ShipPaPlaylistComponent |
| ❌ | ShipPaPlaylistTest.StopEndsTheTrackAndEmptiesTheQueue | 69 | 1 из 1: Stopping releases the request cooldown. Assert.That(alert.NextInternetSound, Is.EqualTo(TimeSpan.Zero)) Expected: 00:00:00 But was:  00:01:02.1999978 |
| ❌ | ShipPaPlaylistTest.TheQueueHoldsAtMostItsCap | 68 | 1 из 1: System.Collections.Generic.KeyNotFoundException : Entity 2 does not have a component of type Content.Shared._WG.ShipPa.ShipPaPlaylistComponent |
| ❌ | ShipPaPlaylistTest.TheRequestCooldownPacesNewTracksButNotTheQueue | 67 | 1 из 1: Starting a track starts the cooldown. Assert.That(alert.NextInternetSound, Is.GreaterThan(timing.CurTime)) Expected: greater than 00:00:02.1999978 But was:  00:00:00 |
| ❌ | ShipPaPlaylistTest.ARefusedLinkIsDroppedAndTheQueueMovesOn | 67 | 1 из 1: System.Collections.Generic.KeyNotFoundException : Entity 2 does not have a component of type Content.Shared._WG.ShipPa.ShipPaPlaylistComponent |
| ❌ | ShipPaPlaylistTest.TheQueueWaitsWhileNoSpeakerWorks | 67 | 1 из 1: System.Collections.Generic.KeyNotFoundException : Entity 2 does not have a component of type Content.Shared._WG.ShipPa.ShipPaPlaylistComponent |
| ❌ | ShipPaPlaylistTest.BadRequestsChangeNothing | 63 | 1 из 1: System.Collections.Generic.KeyNotFoundException : Entity 2 does not have a component of type Content.Shared._WG.ShipPa.ShipPaPlaylistComponent |
| ⬜ | ShipPaPlaylistTest.PlayerRequestsOffRefusesNewLinks | | |
| ⬜ | ShipPaPlaylistTest.StoppingEveryInternetSoundEmptiesEveryShipsQueue | | |
| ⬜ | ShipPaPlaylistTest.TheQueueWaitsWhileTheServerIsAtItsTrackCap | | |
| ⬜ | ShipPaPlaylistTest.LinksThatFailToFetchLaterAreDroppedAndTheQueueMovesOn | | |
| ⬜ | ShipPaStopTest.StopReleasesCooldownOnlyWhenTrackExists | | |
| ⬜ | ShipPaTest.ShipPaLifecycleTest | | |
| ⬜ | ShipPaVolumeTest.VolumeIsClampedToTheAllowedRange | | |

## ShipPreview

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | WGShipPreviewTest.PreviewedShipSpritesCanBeChanged | | |

## ShipRepair

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | HullSectionTest.ReattachTimeGrowsWithTheSectionAndIsCapped | | |

## Shipyard

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | AgentIdShipPurchaseTest.AgentIdBecomesOwnerKey | | |
| ⬜ | AgentIdShipPurchaseTest.VoucherGetsNoRecord | | |
| ⬜ | UsedShipContainedUnsavableTest.MechInACrateComesAlong | | |
| ⬜ | UsedShipContainedUnsavableTest.MechInsideACarriedMechComesAlong | | |
| ⬜ | VesselShipyardTest.VesselGameMapsKeyStationByVesselId | | |
| ⬜ | VesselShipyardTest.VesselSeatsHoldOccupants | | |
| ⬜ | WGHullRetireTest.CopyLoadsUnpausedAndHullGoes | | |
| ⬜ | WGHullRetireTest.EntityGoneMidCopyStillCopies | | |
| ⬜ | WGHullRetireTest.UnwrittenEntityDeletedRestartsWithoutStripping | | |
| ⬜ | WGHullRetireTest.RestartsRunningOutFailTheCopyWithoutStripping | | |
| ⬜ | WGHullRetireTest.HullDeletedMeanwhileEndsTheCopy | | |
| ⬜ | WGHullRetireTest.GhostStaysBehind | | |

## TractorBeam

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | TractorBeamArcTest.SourceRotationDrivesTargetAlongArcWithReciprocalMomentumAndPowerCost | | |
| ⬜ | TractorBeamArcTest.SidewaysTargetMotionTurnsArrestorAndConservesAngularMomentum | | |
| ⬜ | TractorBeamArcTest.CapturedBearingFollowsSourcePoseAfterRotationStops | | |
| ⬜ | TractorBeamAudioTest.BeamAssetsLoadAsFullLengthMonoClips | | |
| ⬜ | TractorBeamAudioTest.EngagementAndDisengagementPlayOnceAcrossBothHulls | | |
| ⬜ | TractorBeamAudioTest.CoordinatedBeamsShareOneHullLoopUntilTheLastBeamReleases | | |
| ⬜ | TractorBeamAudioTest.PowerLossDuringGraceStopsAudioEvenWhileCaptureIsRetained | | |
| ⬜ | TractorBeamAudioTest.RotationalResistanceCreaksOnBothShipsWithCooldownAndIdleStaysQuiet | | |
| ⬜ | TractorBeamAutoCatchTest.CatchesGridsInTheInnerZoneAndLocksThem | | |
| ⬜ | TractorBeamCollectionAccelerationTest.LooseObjectsAndNormalMobsReceiveAmplifiedFieldPull | | |
| ⬜ | TractorBeamCollectionAccelerationTest.CaughtObjectsKeepAcceleratingBeyondTheOldCollectionSpeed | | |
| ⬜ | TractorBeamCollectionAccelerationTest.UnpoweredCollectionDoesNotAccelerateAnAlreadyIncomingObject | | |
| ⬜ | TractorBeamCollectionAccelerationTest.SustainedCollectionSharesTheDishForceBudgetAndConservesMomentum | | |
| ⬜ | TractorBeamCollectionTest.TargetFanCannotCollectDebrisOrGridsOutsideDishOperatingSector | | |
| ⬜ | TractorBeamCollectionTest.ActiveConeCollectsOnlyLooseDebrisInsideItsFiniteFan | | |
| ⬜ | TractorBeamCollectionTest.ConeCollectsDynamicGridsWithoutSeparatelyPullingTheirContents | | |
| ⬜ | TractorBeamCollectionTest.PrimaryAndCollectedBodiesShareOneForceAndPowerBudget | | |
| ⬜ | TractorBeamCollectionTest.GracePeriodDoesNotLetAnUnpoweredDishCollectDebris | | |
| ⬜ | TractorBeamCollectionTest.PullReelsThePrimaryTargetWhileHoldRetainsSeparation | | |
| ⬜ | TractorBeamConsoleTest.ReleasedDishCannotRecaptureUntilCooldownExpires | | |
| ⬜ | TractorBeamConsoleTest.ShieldsBlockAcquisitionButPreserveExistingCapturePinAndRangeControls | | |
| ⬜ | TractorBeamConsoleTest.StoppedPinAvailabilityToleratesOnlySmallPowerAllocationLag | | |
| ⬜ | TractorBeamConsoleTest.PinAvailabilityExplainsTheActualStopOrPowerRequirement | | |
| ⬜ | TractorBeamConsoleTest.StoppedCaptureCanPinWithoutRecapturingPoseAndHoldExitsPin | | |
| ⬜ | TractorBeamConsoleTest.PinRejectsTargetsThatAreNotCapturedStoppedAndFullyPowered | | |
| ⬜ | TractorBeamConsoleTest.ConsoleSwitchesHoldAndPullWithoutRefreshingLockGrace | | |
| ⬜ | TractorBeamConsoleTest.ConsoleLocksWithoutRatchetAndReleasesDuringCooldown | | |
| ⬜ | TractorBeamConsoleTest.ConsoleRejectsInvalidCommands | | |
| ⬜ | TractorBeamConsoleWindowTest.ReopeningRestoresCaptureAndKeepsCommandsVisibleAndRangeEditable | | |
| ⬜ | TractorBeamConsoleWindowTest.DisabledPinKeepsTheServerReasonInItsTooltip | | |
| ⬜ | TractorBeamDistanceLoadTest.StationaryDistanceConsumesPowerWithoutInventingMechanicalStrain | | |
| ⬜ | TractorBeamDistanceLoadTest.EqualResistanceCostsMoreAndHasLessAvailableAuthorityAtLongRange | | |
| ⬜ | TractorBeamDistanceLoadTest.UnfundedDistanceBaselineHasNoAuthorityAndHardwarePowerLossReleasesAfterGrace | | |
| ⬜ | TractorBeamHoldRestraintTest.HoldResistsClosingVelocityAndPendingThrustWithPowerLimitedReaction | | |
| ⬜ | TractorBeamHoldRestraintTest.HoldAndPullResistBothRotationDirectionsAndQueuedGyros | | |
| ⬜ | TractorBeamHoldRestraintTest.HoldRestoresCapturedAngleAcrossWraparoundWithoutRecapturingDrift | | |
| ⬜ | TractorBeamHoldRestraintTest.HoldRestoresOriginalDistanceAfterTargetDriftsCloser | | |
| ⬜ | TractorBeamOverloadTest.SustainedOverloadBreaksCaptureButBriefSpikesRecover | | |
| ⬜ | TractorBeamRangeTest.SetRangeReelsExistingHoldOrPinAtConfiguredSpeedThenHoldsWithoutRecapturing | | |
| ⬜ | TractorBeamRangeTest.InvalidRangeCommandsCannotAcquireOrChangeCapture | | |
| ⬜ | TractorBeamSmallDishTest.SmallDishRestrainsWithinItsPowerBudgetAndReleasesBeyondItsShorterRange | | |
| ⬜ | TractorBeamSmallDishTest.PoweredSmallDishHoldsSmallerCraftAgainstSustainedThrust | | |
| ⬜ | TractorBeamStationKeepingTest.OnlyActivePoweredSourceRequestsActualShuttleBrakes | | |
| ⬜ | TractorBeamStationKeepingTest.BrakingRequiresThrustInTheOpposingDirection | | |
| ⬜ | TractorBeamStationKeepingTest.PilotOverridesTranslationAndRotationIndependently | | |
| ⬜ | TractorBeamStationKeepingTest.SustainedPinnedResistanceNeedsRealCounterthrust | | |
| ⬜ | TractorBeamStationKeepingTest.LateStationKeepingReplacesManualBrakingWithoutDoublingThrust | | |
| ⬜ | TractorBeamTest.PinCountersQueuedThrustAndTorqueChargesPowerAndSlipsDuringBrownout | | |
| ⬜ | TractorBeamTest.SidewaysRestraintPreservesLockBearingAndSharesPowerBudget | | |
| ⬜ | TractorBeamTest.CoordinatedShipsCombineAuthorityWithoutCreatingMomentum | | |
| ⬜ | TractorBeamTest.PoweredBeamConservesMomentumAndRespondsToResistance | | |
| ⬜ | TractorBeamTest.InvalidLocksReleaseAndResetPower | | |
| ⬜ | TractorCaptureWarningTest.HiddenAttackerIdentityStaysAnonymousWithoutSuppressingCaptureWarning | | |
| ⬜ | TractorCaptureWarningTest.VictimHelmNamesDistinctActiveArrestorsAndClearsOnReleasePowerLossAndDeletion | | |

## Warheads

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | WGWarheadTest.CountdownDetonatesAndLeavesFallout | | |
| ⬜ | WGWarheadTest.DisarmStopsTheCountdown | | |
| ⬜ | WGWarheadTest.TwoKeysFromTwoPeopleArm | | |
| ⬜ | WGWarheadTest.DeleteGridPayloadRemovesTheGrid | | |
| ⬜ | WGWarheadTest.EraseRadiusWipesGroundZero | | |
| ⬜ | WGWarheadTest.BlastRadiusEstimateGrowsWithYield | | |
| ⬜ | WGWarheadWiresTest.OneWireDisarmsTheOtherDetonates | | |
