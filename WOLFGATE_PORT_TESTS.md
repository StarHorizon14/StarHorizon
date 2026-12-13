# Тесты порта Wolfgate: прогон по одному

Обновлено: 2026-12-13 22:33. Каждый тест запускается отдельно, чтобы падение одного не портило следующий. ✅ прошёл, ❌ упал, ⬜ ещё не запускался. Сначала идут тесты ИИ.

| Раздел | Всего | ✅ | ❌ | ⬜ |
|---|---|---|---|---|
| NpcCrew (ИИ) | 162 | 162 | 0 | 0 |
| NpcVehicleCrew (ИИ) | 10 | 10 | 0 | 0 |
| NpcIntents (ИИ) | 9 | 9 | 0 | 0 |
| NpcNav (ИИ) | 1 | 1 | 0 | 0 |
| NpcDialogue (ИИ) | 5 | 5 | 0 | 0 |
| NpcFacing (ИИ) | 2 | 2 | 0 | 0 |
| CrewBarks (ИИ) | 3 | 3 | 0 | 0 |
| Cleaning (ИИ) | 3 | 3 | 0 | 0 |
| Cowardice (ИИ) | 2 | 2 | 0 | 0 |
| HullBond (ИИ) | 3 | 3 | 0 | 0 |
| BattleLoad (ИИ) | 2 | 2 | 0 | 0 |
| Hailing (ИИ) | 9 | 9 | 0 | 0 |
| Traders (ИИ) | 15 | 15 | 0 | 0 |
| ShipCommand (ИИ) | 19 | 19 | 0 | 0 |
| BoardingAction (ИИ) | 14 | 14 | 0 | 0 |
| AiCamp (ИИ) | 2 | 2 | 0 | 0 |
| PlanetControl (ИИ) | 1 | 1 | 0 | 0 |
| AdminObserver | 17 | 17 | 0 | 0 |
| Cyborgs | 15 | 10 | 0 | 5 |
| Tether | 32 | 0 | 0 | 32 |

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

## Cyborgs

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ✅ | BorgPdaTest.BorgPdaHasVagrantAppsAndChatsTest | 1 |  |
| ✅ | BorgPdaTest.BorgOpensPdaOnClientTest | 155 |  |
| ✅ | BorgPdaTest.BorgPdaSlotsTakeNothingTest | 173 |  |
| ✅ | BorgPowerTest.DrinksIntoSlottedCellTest | 141 |  |
| ✅ | BorgRadioKeysTest.BorgKeysAddChannelsTest | 114 |  |
| ✅ | BorgRadioKeysTest.AiReturnRestoresCyborgChannelsTest | 185 |  |
| ✅ | BorgShipAccessTest.CrewDoorAdmitsStowedCardTest | 214 |  |
| ✅ | BorgShipPurchaseTest.BuysWithIssuedCardTest | 178 |  |
| ✅ | BorgShipPurchaseTest.TraderTakesIssuedCardTest | 160 |  |
| ✅ | WGAiChatRecipientsTest.DeletedDroneTest | 182 |  |
| ⬜ | WGAiChatRecipientsTest.DeletedDroneGridTest | | |
| ⬜ | WGAiChatRecipientsTest.DeletedHologramTest | | |
| ⬜ | WGBorgRescueTest.NearbyPatientGetsBuckleVerbWithoutHandsAndCanBeUnbuckled | | |
| ⬜ | WGBorgRescueTest.MovingPatientCancelsBorgBuckleDoAfter | | |
| ⬜ | WGBorgRescueTest.PatientDrawDepthFollowsBorgFacingAndRestoresOnUnbuckle | | |

## Tether

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | HarpoonTest.ManningGrantsAndRemovesTheControls | | |
| ⬜ | HarpoonTest.StraightShotEmbedsAndTiesOffToBothGrids | | |
| ⬜ | HarpoonTest.ClearsItsOwnMachinesAndStrikesAnotherShips | | |
| ⬜ | HarpoonTest.ShallowShotGlancesOff | | |
| ⬜ | HarpoonTest.ShotBesideASeamBites | | |
| ⬜ | HarpoonTest.LooseHarpoonsHurtNobody | | |
| ⬜ | HarpoonTest.LooseHarpoonStaysInsideTheHull | | |
| ⬜ | HarpoonTest.WinchStopsWhenTheHullsTouch | | |
| ⬜ | HarpoonTest.ArcFollowsHowTheTurretIsTurned | | |
| ⬜ | HarpoonTest.TurretRefusesHandCoils | | |
| ⬜ | PowerCordTest.CordCarriesPowerBetweenHullsUntilItParts | | |
| ⬜ | PowerCordTest.CoilClicksBoltClampsOntoPoweredTiles | | |
| ⬜ | PowerCordTest.CordRefusesTheWrongVoltage | | |
| ⬜ | PowerCordTest.CancellingTheFirstClickLeavesNoClampBehind | | |
| ⬜ | RopeMathTest.SlackRopeAppliesNothingAndDampingNeverPulls | | |
| ⬜ | RopeMathTest.StrainReportsTheHardLimitTravel | | |
| ⬜ | RopeMathTest.ResamplingKeepsTheChainsShape | | |
| ⬜ | RopeMathTest.SparksHoldTheirPaceAndSpacing | | |
| ⬜ | RopeMathTest.BendStiffnessOpensUpAFold | | |
| ⬜ | RopeMathTest.StiffRopeOnALightBodyCannotExplode | | |
| ⬜ | RopeMathTest.EffectiveMassAccountsForAnchorArms | | |
| ⬜ | RopeMathTest.VerletChainStaysFiniteAndRespectsItsMaximumLength | | |
| ⬜ | RopeMathTest.TeleportingAnEndRequestsAReseed | | |
| ⬜ | RopeTest.HardLimitHoldsAndDragsThePartnerGrid | | |
| ⬜ | RopeTest.SlackRopeAppliesNoForce | | |
| ⬜ | RopeTest.BreakForceSnapsTheRope | | |
| ⬜ | RopeTest.DeletingAnEndRemovesTheRope | | |
| ⬜ | RopeTest.CoilConsumesUnitsAndRefundsThemOnUntie | | |
| ⬜ | RopeTest.UntyingALongRopeRefundsEveryUnitAcrossStacks | | |
| ⬜ | TetherContentTest.AllContentPrototypesSpawnWithoutError | | |
| ⬜ | TetherContentTest.InstallerPlacesAnEyeAndConsumesMaterial | | |
| ⬜ | TetherContentTest.EachRealRopeTypeTiesBetweenTwoAnchorEyesOnOneGrid | | |
