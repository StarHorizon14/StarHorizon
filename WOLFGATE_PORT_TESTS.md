# Тесты порта Wolfgate

Обновлено: 2026-12-14. Все тесты `_WG` в одном файле, каждый запускается отдельно. ✅ прошёл, ❌ упал, ⬜ ещё не запускался. Сначала идут тесты ИИ.

Запуск из корня репозитория: собрать `dotnet build Content.IntegrationTests/Content.IntegrationTests.csproj -c Debug -p:WarningLevel=0`, затем `python -u Tools/wolfgate_tests/onebyone.py [Модуль ...]`. Без модулей идут все тесты без результата; `--rerun-failed` повторяет упавшие. На Linux нужна `libfreetype6`. Пока идёт прогон, проект не пересобирать.

| Раздел | Всего | ✅ | ❌ | ⬜ |
|---|---|---|---|---|
| NpcCrew (ИИ) | 167 | 167 | 0 | 0 |
| NpcVehicleCrew (ИИ) | 10 | 10 | 0 | 0 |
| NpcIntents (ИИ) | 9 | 9 | 0 | 0 |
| NpcNav (ИИ) | 1 | 1 | 0 | 0 |
| NpcDialogue (ИИ) | 5 | 5 | 0 | 0 |
| NpcFacing (ИИ) | 2 | 2 | 0 | 0 |
| CrewBarks (ИИ) | 3 | 3 | 0 | 0 |
| Cleaning (ИИ) | 3 | 3 | 0 | 0 |
| Cowardice (ИИ) | 5 | 5 | 0 | 0 |
| HullBond (ИИ) | 3 | 3 | 0 | 0 |
| BattleLoad (ИИ) | 2 | 2 | 0 | 0 |
| Hailing (ИИ) | 9 | 9 | 0 | 0 |
| Traders (ИИ) | 15 | 15 | 0 | 0 |
| ShipCommand (ИИ) | 19 | 19 | 0 | 0 |
| BoardingAction (ИИ) | 14 | 14 | 0 | 0 |
| Encounters (ИИ) | 117 | 117 | 0 | 0 |
| AiCamp (ИИ) | 2 | 2 | 0 | 0 |
| PlanetControl (ИИ) | 1 | 1 | 0 | 0 |
| Strangers (ИИ) | 15 | 15 | 0 | 0 |
| Dormancy (ИИ) | 1 | 1 | 0 | 0 |
| ShipSquatters (ИИ) | 1 | 1 | 0 | 0 |
| AdminObserver | 17 | 17 | 0 | 0 |
| Boombox | 2 | 2 | 0 | 0 |
| Cockpit | 4 | 4 | 0 | 0 |
| Companies | 4 | 4 | 0 | 0 |
| Cyborgs | 15 | 15 | 0 | 0 |
| DoomArcade | 8 | 8 | 0 | 0 |
| Drones | 1 | 1 | 0 | 0 |
| GameHub | 10 | 10 | 0 | 0 |
| Modsuits | 42 | 42 | 0 | 0 |
| NanoChat | 7 | 7 | 0 | 0 |
| ProfileSaves | 1 | 1 | 0 | 0 |
| ShipAccess | 25 | 25 | 0 | 0 |
| ShipCombat | 2 | 2 | 0 | 0 |
| ShipMissiles | 2 | 2 | 0 | 0 |
| ShipPa | 26 | 26 | 0 | 0 |
| Shuttles | 1 | 1 | 0 | 0 |
| ShipPreview | 1 | 1 | 0 | 0 |
| ShipRepair | 1 | 1 | 0 | 0 |
| Shipyard | 12 | 12 | 0 | 0 |
| Tether | 32 | 32 | 0 | 0 |
| TractorBeam | 54 | 54 | 0 | 0 |
| Warheads | 7 | 7 | 0 | 0 |
| **Всего** | **673** | **673** | **0** | **0** |

## NpcCrew

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGCrewTest.EveryCrewRoleIsCovered | 44 |  |
| ✅ | WGCrewTest.RoleSpawnsAndFights | 62 |  |
| ✅ | WGCrewTest.EngineerFuelsAndStartsTheGenerator | 53 |  |
| ✅ | WGBodyToolTest.DraggedBodyIsNotAToolTest | 46 |  |
| ✅ | WGCrewBartenderTest.SpeechIsReadForTheDrinksItNames | 45 |  |
| ✅ | WGCrewBartenderTest.NothingToPourFromIsRefused | 49 |  |
| ✅ | WGCrewLifeTest.RevivedCrewGetBackToWork | 58 |  |
| ✅ | WGCrewLifeTest.StrippedCrewDressAgain | 50 |  |
| ✅ | WGCrewLifeTest.JanitorsBinSpentPens | 50 |  |
| ✅ | WGCrewLifeTest.VerminAreNoBoardersAndBorersAlwaysAre | 95 |  |
| ✅ | WGCrewLifeTest.JanitorsHuntMice | 45 |  |
| ✅ | WGCrewLifeTest.GeneralQuartersSendsCrewToStations | 56 |  |
| ✅ | WGCrewPostRangeTest.NewPostUsesArrivalRangeUntilReached | 51 |  |
| ✅ | WGCrewSidestepPruneTest.PruneKeepsActiveWaypointsAndDropsStaleOnes | 49 |  |
| ✅ | WGCrewTest.QueuedFlightObjectiveCompletes | 81 |  |
| ✅ | WGCrewTest.QueuedDockThenUndockCompletes | 52 |  |
| ✅ | WGCrewTest.QueuedFetchObjectiveBringsItemHome | 56 |  |
| ✅ | WGCrewTest.QueuedRepairRebuildsWall | 49 |  |
| ✅ | WGCrewTest.QueuedRepairMendsDamage | 50 |  |
| ✅ | WGCrewTest.ArenaCommandSpawnsCrewedShips | 49 |  |
| ✅ | WGCrewTest.OffPostCrewFightBackOnlyAgainstTheirAttacker | 43 |  |
| ✅ | WGCrewTest.HitscanAttackersAreRegisteredThroughTheirGun | 43 |  |
| ✅ | WGCrewTest.UnseenHostileIsHuntedByAPartySizedBySkill | 47 |  |
| ✅ | WGCrewTest.DownedPilotHandsTheHelmToACrewmate | 44 |  |
| ✅ | WGCrewTest.OverdueTravelOrderReportsTargetLost | 49 |  |
| ✅ | WGCrewTest.ReleasedHelmRestoresDampening | 66 |  |
| ✅ | WGCrewTest.LooterTakesValuablesAndLeavesClutter | 49 |  |
| ✅ | WGCrewTest.LootCompletesWhenTheRaidCannotGoOn | 51 |  |
| ✅ | WGCrewTest.LootIsStowedClearOfTheAirlock | 53 |  |
| ✅ | WGCrewTest.EveryFreeHandLootsAtOnce | 196 |  |
| ✅ | WGCrewTest.EngineerFuelsUraniumGenerators (4 случая) | — | проходил в копии дерева, 4/4 |
| ✅ | WGCrewTest.AttackOnOneCrewmanIsAnsweredByTheCrewsFighters | 46 |  |
| ✅ | WGCrewTest.WarnedStrangerWhoStaysIsTakenOn | 45 |  |
| ✅ | WGCrewTest.DeadBoarderNoLongerCountsAboardThePrey | 45 |  |
| ✅ | WGCrewTest.CrewIgnoresAiEquipmentAsBoarders | 96 |  |
| ✅ | WGCrewTest.CrewDetectsPhysicalBoarders | 48 |  |
| ✅ | WGCrewTest.CaptainRestoresHeldStationAfterEvasiveOrbit | 145 |  |
| ✅ | WGCrewTest.CaptainEvasionContinuationPreservesTimedQueue | 160 |  |
| ✅ | WGCrewTest.CaptainResumesAutomaticDeparture | 158 |  |
| ✅ | WGCrewTest.ChefCooksMissingDishFromStores | 131 |  |
| ✅ | WGCrewTest.ChefPantryRestockIsBounded | 87 |  |
| ✅ | WGCrewTest.CrewOrbitQueueUsesTargetCenter | 73 |  |
| ✅ | WGCrewTest.CrewCircleEditorDefaultsPreserveEdits | 75 |  |
| ✅ | WGCrewTest.CrewProtectionEndsForAttackers | 73 |  |
| ✅ | WGCrewTest.CrewSameLabelOnAnotherShipIsNotAnAlly | 72 |  |
| ✅ | WGCrewTest.ShipDisabledNeedsSustainedIncapacity | 78 |  |
| ✅ | WGCrewTest.CrewShipThreatsExpirePerVessel | 79 |  |
| ✅ | WGCrewTest.DeterringCrewAnswersFireFromBeyondItsReach | 111 |  |
| ✅ | WGCrewTest.CrewAttackersShipIsAnEnemyVessel | 164 |  |
| ✅ | WGCrewTest.StrippingACrewmanIsAnAttack | 86 |  |
| ✅ | WGCrewTest.CarriedOffCorpsesOutliveTheirCrew | 85 |  |
| ✅ | WGCrewTest.GunnerSharesGunsAmongAttackers | 81 |  |
| ✅ | WGCrewTest.RammingIsAnAttackAndBumpingIsNot | 83 |  |
| ✅ | WGCrewTest.FormationPartnerFiringOnHullBecomesHostile | 91 |  |
| ✅ | WGCrewTest.HandheldShieldHitsAreNotShipAttacks | 113 |  |
| ✅ | WGCrewTest.CannonAttributionEndsWithItsGunner | 83 |  |
| ✅ | WGCrewTest.ExpiredRetaliationKeepsBoardingHostility | 86 |  |
| ✅ | WGCrewTest.CaptainEvadesShipAttack | 84 |  |
| ✅ | WGCrewTest.HullFireAlertsCrewAndRadio | 92 |  |
| ✅ | WGCrewTest.CaptainHoldsAndResumesCourse | 89 |  |
| ✅ | WGCrewTest.GunnerSitsAtConsole | 100 |  |
| ✅ | WGCrewTest.GunnerStandsWhenChairTaken | 125 |  |
| ✅ | WGCrewTest.PilotTakesSharedChairFromGunner | 90 |  |
| ✅ | WGCrewTest.PilotSitsAtHelm | 137 |  |
| ✅ | WGCrewTest.CrewSkipsFailedWorkTarget | 97 |  |
| ✅ | WGCrewTest.CrewAccessSetsUpShipsOnly | 151 |  |
| ✅ | WGCrewTest.CrewRadioSpeaksThroughOneOperator | 108 |  |
| ✅ | WGCrewTest.CrewUsesAccessBeforePrying | 101 |  |
| ✅ | WGCrewTest.CrewShipAccessFollowsItsCard | 137 |  |
| ✅ | WGCrewTest.CrewAccessSurvivesDeathAndCardSwaps | 109 |  |
| ✅ | WGCrewTest.CrewEscortSharesAttacksAcrossGroupsAndEvasiveOrders | 195 |  |
| ✅ | WGCrewTest.CrewEscortMembershipEndsWithExplicitOrders | 136 |  |
| ✅ | WGCrewTest.CrewEscortMembershipRequiresCurrentEscort | 114 |  |
| ✅ | WGCrewTest.CrewEscortRetaliatesAgainstSameFactionAndExpires | 80 |  |
| ✅ | WGCrewTest.CrewCannonShotsPreserveTheirOriginalController | 61 |  |
| ✅ | WGCrewTest.CrewSkipsRestrictedSnapshotStructures | 49 |  |
| ✅ | WGCrewTest.CrewRepairHonorsGridAndToolRestrictions | 125 |  |
| ✅ | WGCrewTest.EscortsKeepFormationWhenLeaderTurns | 73 |  |
| ✅ | WGCrewTest.CrewSetupWindowConstructs | 70 |  |
| ✅ | WGCrewTest.PilotDocksWithThrusters | 73 |  |
| ✅ | WGCrewTest.PilotRestoresCourseAfterCaptainDies | 87 |  |
| ✅ | WGCrewTest.CaptainHoldsWhenSavedTargetIsGone | 108 |  |
| ✅ | WGCrewTest.CaptainReactsToShipThreatAfterBoarderAlert | 73 |  |
| ✅ | WGCrewTest.AbsentCrewDelayUndockOnlyForAWhile | 75 |  |
| ✅ | WGCrewTest.HoldingShipFacesThreatsOnlyWhenTold | 87 |  |
| ✅ | WGCrewTest.HunterProfileSetsNoSpeedCap | 76 |  |
| ✅ | WGCrewTest.UncappedTravelBudgetCountsOnTheHullsTopSpeed | 87 |  |
| ✅ | WGCrewTest.HunterOutrunsACappedPilot | 78 |  |
| ✅ | WGCrewTest.CrewNavigationOrbitPhysicallyRespectsRangeAndSpeed | 156 |  |
| ✅ | WGCrewTest.CrewNavigationHoldSettlesAndRetainsAnchor | 145 |  |
| ✅ | WGCrewTest.CrewNavigationEscortAvoidsLeaderDuringTurn | 58 |  |
| ✅ | WGCrewTest.CrewNavigationSettingsValidateAndClone | 62 |  |
| ✅ | WGCrewTest.CrewNavigationSettingsRoundTripInSetupRequest | 73 |  |
| ✅ | WGCrewTest.CrewNavigationEditorRejectsInvalidSettings | 97 |  |
| ✅ | WGCrewTest.RemoteCrewRunsEditableQueue | 88 |  |
| ✅ | WGCrewTest.ForgivingProfileNeverTurnsOnItsOwn | 48 |  |
| ✅ | WGCrewTest.CrewGivesUpOnUnpryableDoor | 74 |  |
| ✅ | WGCrewTest.CrewChambersLoadedGun | 72 |  |
| ✅ | WGCrewTest.CrewReloadsOrSwitches | 49 |  |
| ✅ | WGCrewTest.WieldedRifleReloadsFromAPocket | 91 |  |
| ✅ | WGCrewTest.CrewReloadFromWebbing | 73 |  |
| ✅ | WGCrewTest.SpentChamberFallsBackToUnarmed | 85 |  |
| ✅ | WGCrewTest.EmptyCrewDoesNotScavengeOrChaseOffShip | 91 |  |
| ✅ | WGCrewTest.BoardersNeedSightAndWorkingRadio | 75 |  |
| ✅ | WGCrewTest.CrewActionSpeechIsRateLimited | 73 |  |
| ✅ | WGCrewTest.AirlessHullIsCrewedInVoidKits | 72 |  |
| ✅ | WGCrewTest.AttackingShipTurnsItsGunSideToTheTarget | 70 |  |
| ✅ | WGCrewTest.CrewEnrollsUnmanagedShip | 69 |  |
| ✅ | WGCrewTest.CrewCannotDamageFriendlyCrew | 70 |  |
| ✅ | WGCrewTest.CrewBoardingRules | 70 |  |
| ✅ | WGCrewTest.BrandishRuleDefersToTheShipsCommand | 72 |  |
| ✅ | WGCrewTest.CrewSpawnWithTheirSuitSensorsOff | 80 |  |
| ✅ | WGCrewTest.CrewNavigationProfilesStayIndependentAcrossShips | 145 |  |
| ✅ | WGCrewTest.CrewServerRejectsInvalidNavigationAtomically | 110 |  |
| ✅ | WGCrewTest.CrewLiveNavigationEditsPreserveOrders | 72 |  |
| ✅ | WGCrewTest.GunnerOperatesConsoleUntilLost | 78 |  |
| ✅ | WGCrewTest.CrewSetupValidatesAndSpawnsMission | 69 |  |
| ✅ | WGCrewTest.CrewSetupKitsOutPostsInUnsafeAir | 81 |  |
| ✅ | WGCrewTest.ArenaRefusesSecondRunAndClears | 77 |  |
| ✅ | WGCrewTest.CrewSetupPollingKeepsDropdownClicksAndFilterFocus | 45 |  |
| ✅ | WGCrewTest.CrewSetupCloseReleasesDropdownModalAndExternalPopupStillWorks | 49 |  |
| ✅ | WGCrewTest.CrewSetupPollingPreservesCrewAndDraftControls | 48 |  |
| ✅ | WGCrewTest.CrewSetupIgnoresStaleQueueAcknowledgement | 47 |  |
| ✅ | WGCrewTest.CrewSetupDeduplicatesPendingActions | 45 |  |
| ✅ | WGCrewTest.CrewSetupNewVesselClearsOldRoster | 44 |  |
| ✅ | WGCrewTest.CrewSetupNewestPlanWins | 48 |  |
| ✅ | WGCrewTest.CrewSetupPollingPreservesQueueDraft | 49 |  |
| ✅ | WGCrewTest.CrewSetupMissingShipClearsSelection | 47 |  |
| ✅ | WGCrewTest.CrewSetupNormalizesHiddenTaskParameters | 50 |  |
| ✅ | WGCrewTest.CrewSetupCreationIsIndependentOfManualOrders | 47 |  |
| ✅ | WGCrewTest.CrewSetupPollsFramesNotPredictionReplays | 45 |  |
| ✅ | WGCrewTest.CrewSetupPreservesServerVerbMenus | 47 |  |
| ✅ | WGCrewTest.ShipIsDisabledOnceItLosesThrustAndWeapons | 44 |  |
| ✅ | WGCrewTest.CrewShoveACrateOutOfTheirWay | 49 |  |
| ✅ | WGCrewTest.CrewSkillScalesAndReachesTheCrew | 45 |  |
| ✅ | WGCrewTest.GreenCrewTakeMoreDamageThanElite | 49 |  |
| ✅ | WGCrewTest.IdleCrewMaySleepUntilTheyHaveSomethingToDo | 46 |  |
| ✅ | WGCrewTest.StationCrewReturnAndLimitRetaliation | 51 |  |
| ✅ | WGCrewTest.SkillTableAndOffsetsClamp | 47 |  |
| ✅ | WGCrewTest.CrewReacquireAnExpectedTargetSooner | 43 |  |
| ✅ | WGCrewTest.RegularCrewBraceAndGreensDoNot | 42 |  |
| ✅ | WGCrewTest.GrenadeChecksAgainBeforeItLeavesTheHand | 43 |  |
| ✅ | WGCrewTest.WieldingRiflemanReadiesHisGrenade | 45 |  |
| ✅ | WGCrewTest.CrewCombatTargetRechecksAfterPlanning | 47 |  |
| ✅ | WGCrewTest.NearbyLookupIsReusedOnlyBriefly | 45 |  |
| ✅ | WGCrewTest.ProfileTitlesReplaceTheRolesOwn | 50 |  |
| ✅ | WGCrewTest.CrewReplacesLowOxygenTank | 48 |  |
| ✅ | WGCrewTest.CrewRebuildsSnapshot | 49 |  |
| ✅ | WGCrewTest.CrewRepairsWithRealTool | 48 |  |
| ✅ | WGCrewTest.CrewCarriesSuppliesHome | 48 |  |
| ✅ | WGCrewTest.CrewHolstersWhenNoLiveThreatRemains | 46 |  |
| ✅ | WGCrewTest.ShipThatLosesMostOfItsHullIsDisabled | 48 |  |
| ✅ | WGCrewTest.DeterringCrewChasesAShooterOnlyThreeTimesItsRange | 45 |  |
| ✅ | WGCrewTest.PilotPrefersAHelmSquareToTheHull | 44 |  |
| ✅ | WGCrewTest.DeckhandDrawsForHostileAndHolstersAfter | 55 |  |
| ✅ | WGCrewTest.PlannerPlansHelmRadioDockAndDeck | 47 |  |
| ✅ | WGCrewTest.PilotTakesHelmAndReleasesOnDeath | 45 |  |
| ✅ | WGCrewTest.PilotRetaliatesAfterBodyDamage | 50 |  |
| ✅ | WGCrewTest.DockPlanPutsStandoffOutsideTheTargetDock | 53 |  |
| ✅ | WGCrewTest.DockFallsBackToFtlDockWhenAllowed | 50 |  |
| ✅ | WGCrewTest.RadioOperatorReportsDocking | 49 |  |
| ✅ | WGCrewTest.RadioOperatorMaydayThenCaptainDownThenSilence | 48 |  |
| ✅ | WGCrewTest.CrewAlertScopeAndDecay | 61 |  |
| ✅ | WGCrewTest.CrewAlertRecruitsDistantDeckhandAndCleansUpDeparture | 60 |  |

## NpcVehicleCrew

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGVehicleCrewDrivingTest.DrivesRoundABendWithoutCircling | 102 |  |
| ✅ | WGVehicleCrewDrivingTest.DrivesRoundAWallInTheWay | 61 |  |
| ✅ | WGVehicleCrewDrivingTest.PatrolRollsThroughStraightWaypointsWithoutStopping | 62 |  |
| ✅ | WGVehicleCrewDrivingTest.PatrolRollsThroughABendWithoutStopping | 104 |  |
| ✅ | WGVehicleCrewPanelTest.ThePanelSpawnsOrdersAndClearsCrews | 128 |  |
| ✅ | WGVehicleCrewTest.SpawnSeatsStartsAndDrives | 124 |  |
| ✅ | WGVehicleCrewTest.PlayerAtTheWheelDrivesOverTheCrewsAutopilot | 139 |  |
| ✅ | WGVehicleCrewTest.GunnerShootsAHostileAndHoldsFireOnFriends | 127 |  |
| ✅ | WGVehicleCrewTest.BailsWhenTheFrameBreaks | 109 |  |
| ✅ | WGVehicleCrewTest.ADeadDriverStopsTheVehicle | 70 |  |

## NpcIntents

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | NpcIntentTest.MugDownsStopsTakesCashAndLeaves | 71 |  |
| ✅ | NpcIntentTest.HoldUpResolvesOnPayment | 64 |  |
| ✅ | NpcIntentTest.HoldUpRefusedBecomesAFight | 65 |  |
| ✅ | NpcIntentTest.LethalNeverSpares | 65 |  |
| ✅ | NpcIntentTest.CooldownStopsReEngaging | 68 |  |
| ✅ | NpcIntentTest.BoardersHoldFireUntilHit | 70 |  |
| ✅ | NpcIntentTest.MeetingSomeoneRollsAnEndpoint | 67 |  |
| ✅ | NpcIntentTest.WarnOffGivesTimeThenChasesThemOut | 70 |  |
| ✅ | NpcIntentTest.SetsAreSound | 71 |  |

## NpcNav

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | ThinObstacleNavmeshTest.ThinFixturesBlockTheirCells | 65 |  |

## NpcDialogue

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGNpcDialogueTest.WarnsOnceThenFinallyThenFallsSilent | 102 |  |
| ✅ | WGNpcDialogueTest.DesperateShipMakesNoDemandsAndPicksNoFight | 72 |  |
| ✅ | WGNpcDialogueTest.SurrenderStandsCrewDownAndBetrayalEndsIt | 73 |  |
| ✅ | WGNpcDialogueTest.BeatenShipRollsItsSurrenderOnce | 74 |  |
| ✅ | WGNpcDialogueTest.RadioBudgetDropsChorusAndCapsRoutine | 68 |  |

## NpcFacing

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | NpcFacingTest.NpcLooksTheWayItIsSentWalking | 69 |  |
| ✅ | NpcFacingTest.ZombieFacesThePlayerItWalksToAndHits | 78 |  |

## CrewBarks

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGCrewBarkTest.BossPunchDrawsThanks | 66 |  |
| ✅ | WGCrewBarkTest.StrangerPunchKeepsOldResponse | 72 |  |
| ✅ | WGCrewBarkTest.GreetingOncePerCooldown | 73 |  |

## Cleaning

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | DecalCleaningTest.SpaceCleanerTakesMappedGrime | 72 |  |
| ✅ | DecalCleaningTest.MopScrubsBareFloor | 68 |  |
| ✅ | DecalCleaningTest.CleanbotPicksDirtyTile | 68 |  |

## Cowardice

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | CowardiceTest.ATraderRunsTheWayHeDoesWhenHurtAndStillTradesAfter | 73 |  |
| ✅ | CowardiceTest.OnlyCiviliansHaveNerve | 101 |  |
| ✅ | CowardiceTest.ADrawnGunMakesACowardCowerUntilHeCalmsDown | 189 |  |
| ✅ | CowardiceTest.ABraveManIgnoresTheGunAndAnUnarmedPlayerIsNoThreat | 188 |  |
| ✅ | CowardiceTest.EnoughHitsBreakABeggarWhoWasFightingBack | 2 |  |

## HullBond

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | HullBondTest.FittingOnlyBoltsToItsHull | 109 |  |
| ✅ | HullBondTest.LooseHullFittingsBondElsewhere | 109 |  |
| ✅ | HullBondTest.UnboltedFittingBondsWhereFirstBolted | 65 |  |

## BattleLoad

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | BattleLoadTest.TinyFragmentsAreDeleted | 68 |  |
| ✅ | BattleLoadTest.FragmentSomeoneIsSteppingOntoStays | 66 |  |

## Hailing

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | HailingTest.AutomatedEndsHoldACallWithNoUi | 69 |  |
| ✅ | HailingTest.AutomatedRingNobodyAnswersEnds | 67 |  |
| ✅ | HailingTest.AutomatedCallerIsDeclinedAndAnswered | 68 |  |
| ✅ | HailingTest.OfferRules | 67 |  |
| ✅ | HailingTest.UnansweredHailsEnd | 75 |  |
| ✅ | HailingTest.CallsDropWhenAnEndGoesAway | 74 |  |
| ✅ | HailingTest.HailIsAnnouncedOverThePa | 72 |  |
| ✅ | HailingTest.TestShipHailsAnswersAndEchoes | 85 |  |
| ✅ | HailingTest.AdminHailsAsGod | 120 |  |

## Traders

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | TraderDamageTest.KillableTraderKeepsItsBody | 73 |  |
| ✅ | TraderDamageTest.HurtTraderRefusesItsAttacker | 66 |  |
| ✅ | TraderShipTest.DialogueArgumentsMatchConsoles | 66 |  |
| ✅ | TraderShipTest.HeldIdComesBack | 69 |  |
| ✅ | TraderShipTest.VoucherAndPendingBuyShip | 73 |  |
| ✅ | TraderShipTest.DealerRenamesAndUnassigns | 70 |  |
| ✅ | TraderShipTest.UsedShipRoundTrip | 69 |  |
| ✅ | TraderShipTest.DockedSaleReloads | 71 |  |
| ✅ | TraderStockTest.TravellingStockIsRealAndPriced | 66 |  |
| ✅ | TraderTest.SplitChangeAddsUp | 2 |  |
| ✅ | UsedShipListingReadyTest.ReadyFollowsTheWrite | 2 |  |
| ✅ | UsedShipListingReadyTest.MarketDropsAFailedWrite | 72 |  |
| ✅ | UsedShipRetaliationSaveTest.ShipWithAngryNpcStillSaves | 71 |  |
| ✅ | UsedShipUnsavableTest.BadComponentDoesNotLoseTheShip | 71 |  |
| ✅ | UsedShipUnsavableTest.NoComponentIsBuiltToFailASave | 66 |  |

## ShipCommand

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGBargainStackTest.MergingKeepsTheDiscount | 72 |  |
| ✅ | WGFtlUnrestrictedTest.MassLimitDoesNotHoldAnUnrestrictedGrid | 2 |  |
| ✅ | WGRecoveryPadTest.AdminOnlyByDefault | 124 |  |
| ✅ | WGRecoveryPadTest.RecallsTheDeadAndWarnsTheLiving | 72 |  |
| ✅ | WGRecoveryPadTest.RecallsOutOfNestedContainers | 68 |  |
| ✅ | WGShipBehaviourTest.ConsoleSetsTheCrewsStandingOrders | 73 |  |
| ✅ | WGShipBehaviourTest.DefendingTheDocksAnswersAShotAtADockedShip | 70 |  |
| ✅ | WGShipConsoleTest.EachStandingGetsItsShare | 68 |  |
| ✅ | WGShipCrewTest.CrewJudgeByZoneAndStanding | 72 |  |
| ✅ | WGShipCrewTest.CrewWalkTheirZones | 74 |  |
| ✅ | WGShipRosterTest.PostsStaffAndRestaff | 47 |  |
| ✅ | WGShipRosterTest.CountersStandDownAndHandOver | 1 |  |
| ✅ | WGShipServiceTest.RulesPriceEachCustomer | 45 |  |
| ✅ | WGShipZoneTest.ZoneSwitchRewritesItsDoors | 42 |  |
| ✅ | WGShipZoneTest.ListsAndBarredFollowAtOnce | 43 |  |
| ✅ | WGShipZoneTest.OfficersOperateButDoNotConfigure | 43 |  |
| ✅ | WGShipZoneTest.AdminsPassAndHoldTheConsole | 42 |  |
| ✅ | WGShipZoneTest.ListedAdminKeepsTheirStanding | 43 |  |
| ✅ | WGShipZoneTest.AccessTabLeavesZoneDoorsAlone | 43 |  |

## BoardingAction

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGBoardingActionTest.HeldShipCantJumpUntilEverythingLetsGo | 43 |  |
| ✅ | WGBoardingActionTest.DisruptionStopsASpoolAndTheShipCanJumpAfter | 42 |  |
| ✅ | WGBoardingActionTest.DartSinksIntoAMachineAndGoesWithIt | 43 |  |
| ✅ | WGBoardingActionTest.HackLandsInStagesAndEndsWithTheCable | 272 |  |
| ✅ | WGBoardingActionTest.CablePaysOutThenPartsPastItsLength | 43 |  |
| ✅ | WGBoardingActionTest.ShieldStopsTheDart | 44 |  |
| ✅ | WGBoardingActionTest.DartLeavesItsOwnShipsShield | 44 |  |
| ✅ | WGBoardingActionTest.ShotOffAProtectedGridLeavesNoHack | 43 |  |
| ✅ | WGBoardingActionTest.HelmSurvivesTheHolderBeingDeleted | 41 |  |
| ✅ | WGBoardingActionTest.BannerShowsEachRowOnlyWhenItApplies | 43 |  |
| ✅ | WGBoardingActionTest.ShipDockedToAProtectedGridCantBeHeld | 45 |  |
| ✅ | WGBoardingActionTest.DockedShipsShareTheGunLock | 45 |  |
| ✅ | WGBoardingActionTest.StationDoesntPassTheGunLockOn | 43 |  |
| ✅ | WGBoardingActionTest.LockdownStopsLedShotsAndNpcGunners | 44 |  |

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
| ✅ | WGEncounterTest.ReactorIsFuelledChargedAndTrimmed | 70 | перепроверен на первой машине после исправления |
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
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterFreightSmall") | 129 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterFreightMedium") | 21 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterFreightLarge") | 30 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterStrandedSmall") | 14 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterStrandedMedium") | 3 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterStrandedLarge") | 4 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterWanderingTrader") | 1 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterSurplusTrader") | 2 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterCuriosTrader") | 2 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterMedicTrader") | 2 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterShipwrightTrader") | 7 |  |
| ✅ | WGEncounterTest.PeacefulEncounterWorksOnItsHulls("WGEncounterFenceTrader") | 5 |  |
| ✅ | WGEncounterTest.HaulerCargoCanAllBeSpawned | 123 |  |

## AiCamp

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGAiCampTest.CampIsSpawnedRoundThePlayerOnAPlanet | 68 |  |
| ✅ | WGAiCampTest.CampOnADeckKeepsWhatStandsThere | 42 |  |

## PlanetControl

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | WGPlanetControlTest.TheCommandChangesAPlanetsSky | 49 |  |

## AdminObserver

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | AdminKitCatalogueTest.EveryEntrySpawnsAndTheDefaultKitIsListed | 43 |  |
| ✅ | AdminKitRoundTripTest.LayoutSurvivesANewObserver | 44 |  |
| ✅ | AdminKitRulesTest.OnlyTheCatalogueIsSavedAndGiven | 45 |  |
| ✅ | AdminObserverStoreTest.SavedDocumentSurvivesReconnect | 46 |  |
| ✅ | AvatarBodyTest.BodyIsInertAndGoesWithItsObserver | 54 |  |
| ✅ | AvatarBodyTest.LivingPlayerReceivesTheBodyOnlyWhileManifested | 44 |  |
| ✅ | AvatarBodyTest.HidingKeepsTheGhostColour | 47 |  |
| ✅ | AvatarOutfitTest.GearAndSavedLayoutBothDressTheBody | 44 |  |
| ✅ | AvatarOutfitTest.SpeechUsesTheCharactersNameAndVoice | 43 |  |
| ✅ | AvatarPrototypeRulesTest.OnlyRealPrototypesWithASpriteAreAvatars | 45 |  |
| ✅ | ManifestPermissionTest.OnlyAnAdminInAnObserverManifests | 51 |  |
| ✅ | ManifestPermissionTest.AccountNameStaysOutUnlessAskedFor | 53 |  |
| ✅ | ManifestSpeechTest.LivingPlayerHearsAManifestedObserver | 132 |  |
| ✅ | ManifestSpeechTest.ObserverChannelsFollowManifesting | 66 |  |
| ✅ | ManifestVisibilityTest.LivingPlayerSeesOnlyAManifestedObserver | 193 |  |
| ✅ | ObserverPanelRequestsTest.RequestsAreSavedForAnAdminAndRefusedOtherwise | 249 |  |
| ✅ | StaffMarkerFloorTest.MarkedEntitySaysSoEverywhere | 202 |  |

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

## Cyborgs

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | BorgPdaTest.BorgPdaHasVagrantAppsAndChatsTest | 82 |  |
| ✅ | BorgPdaTest.BorgOpensPdaOnClientTest | 62 |  |
| ✅ | BorgPdaTest.BorgPdaSlotsTakeNothingTest | 61 |  |
| ✅ | BorgPowerTest.DrinksIntoSlottedCellTest | 61 |  |
| ✅ | BorgRadioKeysTest.BorgKeysAddChannelsTest | 60 |  |
| ✅ | BorgRadioKeysTest.AiReturnRestoresCyborgChannelsTest | 59 |  |
| ✅ | BorgShipAccessTest.CrewDoorAdmitsStowedCardTest | 59 |  |
| ✅ | BorgShipPurchaseTest.BuysWithIssuedCardTest | 59 |  |
| ✅ | BorgShipPurchaseTest.TraderTakesIssuedCardTest | 62 |  |
| ✅ | WGAiChatRecipientsTest.DeletedDroneTest | 60 |  |
| ✅ | WGAiChatRecipientsTest.DeletedDroneGridTest | 61 |  |
| ✅ | WGAiChatRecipientsTest.DeletedHologramTest | 57 |  |
| ✅ | WGBorgRescueTest.NearbyPatientGetsBuckleVerbWithoutHandsAndCanBeUnbuckled | 61 |  |
| ✅ | WGBorgRescueTest.MovingPatientCancelsBorgBuckleDoAfter | 60 |  |
| ✅ | WGBorgRescueTest.PatientDrawDepthFollowsBorgFacingAndRestoresOnUnbuckle | 61 |  |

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

## Tether

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | HarpoonTest.ManningGrantsAndRemovesTheControls | 57 |  |
| ✅ | HarpoonTest.StraightShotEmbedsAndTiesOffToBothGrids | 59 |  |
| ✅ | HarpoonTest.ClearsItsOwnMachinesAndStrikesAnotherShips | 56 | исправлен и перепроверен на первой машине |
| ✅ | HarpoonTest.ShallowShotGlancesOff | 58 |  |
| ✅ | HarpoonTest.ShotBesideASeamBites | 65 |  |
| ✅ | HarpoonTest.LooseHarpoonsHurtNobody | 57 |  |
| ✅ | HarpoonTest.LooseHarpoonStaysInsideTheHull | 59 |  |
| ✅ | HarpoonTest.WinchStopsWhenTheHullsTouch | 57 |  |
| ✅ | HarpoonTest.ArcFollowsHowTheTurretIsTurned | 56 | исправлен и перепроверен на первой машине |
| ✅ | HarpoonTest.TurretRefusesHandCoils | 57 |  |
| ✅ | PowerCordTest.CordCarriesPowerBetweenHullsUntilItParts | 57 |  |
| ✅ | PowerCordTest.CoilClicksBoltClampsOntoPoweredTiles | 58 |  |
| ✅ | PowerCordTest.CordRefusesTheWrongVoltage | 60 |  |
| ✅ | PowerCordTest.CancellingTheFirstClickLeavesNoClampBehind | 55 |  |
| ✅ | RopeMathTest.SlackRopeAppliesNothingAndDampingNeverPulls | 1 |  |
| ✅ | RopeMathTest.StrainReportsTheHardLimitTravel | 1 |  |
| ✅ | RopeMathTest.ResamplingKeepsTheChainsShape | 1 |  |
| ✅ | RopeMathTest.SparksHoldTheirPaceAndSpacing | 1 |  |
| ✅ | RopeMathTest.BendStiffnessOpensUpAFold | 1 |  |
| ✅ | RopeMathTest.StiffRopeOnALightBodyCannotExplode | 1 |  |
| ✅ | RopeMathTest.EffectiveMassAccountsForAnchorArms | 1 |  |
| ✅ | RopeMathTest.VerletChainStaysFiniteAndRespectsItsMaximumLength | 1 |  |
| ✅ | RopeMathTest.TeleportingAnEndRequestsAReseed | 1 |  |
| ✅ | RopeTest.HardLimitHoldsAndDragsThePartnerGrid | 56 |  |
| ✅ | RopeTest.SlackRopeAppliesNoForce | 55 |  |
| ✅ | RopeTest.BreakForceSnapsTheRope | 57 |  |
| ✅ | RopeTest.DeletingAnEndRemovesTheRope | 56 |  |
| ✅ | RopeTest.CoilConsumesUnitsAndRefundsThemOnUntie | 56 |  |
| ✅ | RopeTest.UntyingALongRopeRefundsEveryUnitAcrossStacks | 55 |  |
| ✅ | TetherContentTest.AllContentPrototypesSpawnWithoutError | 56 |  |
| ✅ | TetherContentTest.InstallerPlacesAnEyeAndConsumesMaterial | 58 |  |
| ✅ | TetherContentTest.EachRealRopeTypeTiesBetweenTwoAnchorEyesOnOneGrid | 56 |  |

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

## Strangers

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | StrangerTest.APoliteNoLeavesTheDealerCalm(NotInterested) | 3 |  |
| ✅ | StrangerTest.ACamperSetsOffToMeetAVisitorAndTheRestStayPut | 4 |  |
| ✅ | StrangerTest.APoliteNoLeavesTheDealerCalm(TooRichForMe) | 2 |  |
| ✅ | StrangerTest.ARoamerWandersOff | 4 |  |
| ✅ | StrangerTest.ARoamerLingersBetweenLegs | 7 |  |
| ✅ | StrangerTest.RefusingACamperTurnsTheWholeCampHostile("WGStrangerMugger",1) | 3 |  |
| ✅ | StrangerTest.IgnoringTheDealerLeavesHimCalm | 6 |  |
| ✅ | StrangerTest.ShotWithAGunHeTurnsAndRemembers | 2 |  |
| ✅ | StrangerTest.RefusingACamperTurnsTheWholeCampHostile("WGStrangerDealer",2) | 3 |  |
| ✅ | StrangerTest.TheDealerHailsAndTurnsOnYouWhenThreatened | 2 |  |
| ✅ | StrangerTest.TheCamperWalksHomeAfterTheTalk | 3 |  |
| ✅ | StrangerTest.TheDealerSellsForCashInHand | 2 |  |
| ✅ | StrangerTest.TheSquatterAttacksOnSightAndDropsHisKey | 2 |  |
| ✅ | StrangerTest.TheStalkerTurnsUpAboardYourShip | 3 |  |
| ✅ | StrangerTest.WalkingIntoTheCampIsNotHostile | 3 |  |

## Dormancy

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | DormancyTest.OnlyBiomeMapsSleepAndOnlyFarFromPlayers | 3 |  |

## ShipSquatters

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | ShipSquatterTest.OnlyOnABiomeMapAndOnlyWhenTurnedOn | 3 |  |

## Shuttles

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | ShipTelemetryTest.HullGaugesShowTheServerSweep | 1 |  |
