# Тесты порта Wolfgate: прогон по одному

Обновлено: 2026-12-13 16:04. Каждый тест запускается отдельно, чтобы падение одного не портило следующий. ✅ прошёл, ❌ упал, ⬜ ещё не запускался. Сначала идут тесты ИИ.

| Раздел | Всего | ✅ | ❌ | ⬜ |
|---|---|---|---|---|
| NpcCrew (ИИ) | 162 | 162 | 0 | 0 |
| NpcVehicleCrew (ИИ) | 10 | 0 | 0 | 10 |
| NpcIntents (ИИ) | 9 | 0 | 0 | 9 |
| NpcNav (ИИ) | 1 | 0 | 0 | 1 |
| NpcDialogue (ИИ) | 5 | 0 | 0 | 5 |
| NpcFacing (ИИ) | 2 | 0 | 0 | 2 |
| CrewBarks (ИИ) | 3 | 0 | 0 | 3 |
| Cleaning (ИИ) | 3 | 0 | 0 | 3 |
| Cowardice (ИИ) | 2 | 0 | 0 | 2 |
| HullBond (ИИ) | 3 | 0 | 0 | 3 |
| BattleLoad (ИИ) | 2 | 0 | 0 | 2 |
| Hailing (ИИ) | 9 | 0 | 0 | 9 |
| Traders (ИИ) | 15 | 0 | 0 | 15 |
| ShipCommand (ИИ) | 22 | 0 | 0 | 22 |
| BoardingAction (ИИ) | 14 | 0 | 0 | 14 |
| AiCamp (ИИ) | 2 | 0 | 0 | 2 |
| PlanetControl (ИИ) | 1 | 0 | 0 | 1 |
| AdminObserver | 17 | 0 | 0 | 17 |
| Cyborgs | 15 | 0 | 0 | 15 |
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
| ⬜ | WGVehicleCrewDrivingTest.DrivesRoundABendWithoutCircling | | |
| ⬜ | WGVehicleCrewDrivingTest.DrivesRoundAWallInTheWay | | |
| ⬜ | WGVehicleCrewDrivingTest.PatrolRollsThroughStraightWaypointsWithoutStopping | | |
| ⬜ | WGVehicleCrewDrivingTest.PatrolRollsThroughABendWithoutStopping | | |
| ⬜ | WGVehicleCrewPanelTest.ThePanelSpawnsOrdersAndClearsCrews | | |
| ⬜ | WGVehicleCrewTest.SpawnSeatsStartsAndDrives | | |
| ⬜ | WGVehicleCrewTest.PlayerAtTheWheelDrivesOverTheCrewsAutopilot | | |
| ⬜ | WGVehicleCrewTest.GunnerShootsAHostileAndHoldsFireOnFriends | | |
| ⬜ | WGVehicleCrewTest.BailsWhenTheFrameBreaks | | |
| ⬜ | WGVehicleCrewTest.ADeadDriverStopsTheVehicle | | |

## NpcIntents

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | NpcIntentTest.MugDownsStopsTakesCashAndLeaves | | |
| ⬜ | NpcIntentTest.HoldUpResolvesOnPayment | | |
| ⬜ | NpcIntentTest.HoldUpRefusedBecomesAFight | | |
| ⬜ | NpcIntentTest.LethalNeverSpares | | |
| ⬜ | NpcIntentTest.CooldownStopsReEngaging | | |
| ⬜ | NpcIntentTest.BoardersHoldFireUntilHit | | |
| ⬜ | NpcIntentTest.MeetingSomeoneRollsAnEndpoint | | |
| ⬜ | NpcIntentTest.WarnOffGivesTimeThenChasesThemOut | | |
| ⬜ | NpcIntentTest.SetsAreSound | | |

## NpcNav

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | ThinObstacleNavmeshTest.ThinFixturesBlockTheirCells | | |

## NpcDialogue

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | WGNpcDialogueTest.WarnsOnceThenFinallyThenFallsSilent | | |
| ⬜ | WGNpcDialogueTest.DesperateShipMakesNoDemandsAndPicksNoFight | | |
| ⬜ | WGNpcDialogueTest.SurrenderStandsCrewDownAndBetrayalEndsIt | | |
| ⬜ | WGNpcDialogueTest.BeatenShipRollsItsSurrenderOnce | | |
| ⬜ | WGNpcDialogueTest.RadioBudgetDropsChorusAndCapsRoutine | | |

## NpcFacing

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | NpcFacingTest.NpcLooksTheWayItIsSentWalking | | |
| ⬜ | NpcFacingTest.ZombieFacesThePlayerItWalksToAndHits | | |

## CrewBarks

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | WGCrewBarkTest.BossPunchDrawsThanks | | |
| ⬜ | WGCrewBarkTest.StrangerPunchKeepsOldResponse | | |
| ⬜ | WGCrewBarkTest.GreetingOncePerCooldown | | |

## Cleaning

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | DecalCleaningTest.SpaceCleanerTakesMappedGrime | | |
| ⬜ | DecalCleaningTest.MopScrubsBareFloor | | |
| ⬜ | DecalCleaningTest.CleanbotPicksDirtyTile | | |

## Cowardice

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | CowardiceTest.ATraderRunsTheWayHeDoesWhenHurtAndStillTradesAfter | | |
| ⬜ | CowardiceTest.OnlyCiviliansHaveNerve | | |

## HullBond

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | HullBondTest.FittingOnlyBoltsToItsHull | | |
| ⬜ | HullBondTest.LooseHullFittingsBondElsewhere | | |
| ⬜ | HullBondTest.UnboltedFittingBondsWhereFirstBolted | | |

## BattleLoad

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | BattleLoadTest.TinyFragmentsAreDeleted | | |
| ⬜ | BattleLoadTest.FragmentSomeoneIsSteppingOntoStays | | |

## Hailing

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | HailingTest.AutomatedEndsHoldACallWithNoUi | | |
| ⬜ | HailingTest.AutomatedRingNobodyAnswersEnds | | |
| ⬜ | HailingTest.AutomatedCallerIsDeclinedAndAnswered | | |
| ⬜ | HailingTest.OfferRules | | |
| ⬜ | HailingTest.UnansweredHailsEnd | | |
| ⬜ | HailingTest.CallsDropWhenAnEndGoesAway | | |
| ⬜ | HailingTest.HailIsAnnouncedOverThePa | | |
| ⬜ | HailingTest.TestShipHailsAnswersAndEchoes | | |
| ⬜ | HailingTest.AdminHailsAsGod | | |

## Traders

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | TraderDamageTest.KillableTraderKeepsItsBody | | |
| ⬜ | TraderDamageTest.HurtTraderRefusesItsAttacker | | |
| ⬜ | TraderShipTest.DialogueArgumentsMatchConsoles | | |
| ⬜ | TraderShipTest.HeldIdComesBack | | |
| ⬜ | TraderShipTest.VoucherAndPendingBuyShip | | |
| ⬜ | TraderShipTest.DealerRenamesAndUnassigns | | |
| ⬜ | TraderShipTest.UsedShipRoundTrip | | |
| ⬜ | TraderShipTest.DockedSaleReloads | | |
| ⬜ | TraderStockTest.TravellingStockIsRealAndPriced | | |
| ⬜ | TraderTest.SplitChangeAddsUp | | |
| ⬜ | UsedShipListingReadyTest.ReadyFollowsTheWrite | | |
| ⬜ | UsedShipListingReadyTest.MarketDropsAFailedWrite | | |
| ⬜ | UsedShipRetaliationSaveTest.ShipWithAngryNpcStillSaves | | |
| ⬜ | UsedShipUnsavableTest.BadComponentDoesNotLoseTheShip | | |
| ⬜ | UsedShipUnsavableTest.NoComponentIsBuiltToFailASave | | |

## ShipCommand

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | WGBargainStackTest.MergingKeepsTheDiscount | | |
| ⬜ | WGFtlUnrestrictedTest.MassLimitDoesNotHoldAnUnrestrictedGrid | | |
| ⬜ | WGRecoveryPadTest.AdminOnlyByDefault | | |
| ⬜ | WGRecoveryPadTest.RecallsTheDeadAndWarnsTheLiving | | |
| ⬜ | WGRecoveryPadTest.RecallsOutOfNestedContainers | | |
| ⬜ | WGShipBehaviourTest.ConsoleSetsTheCrewsStandingOrders | | |
| ⬜ | WGShipBehaviourTest.DefendingTheDocksAnswersAShotAtADockedShip | | |
| ⬜ | WGShipConsoleTest.EachStandingGetsItsShare | | |
| ⬜ | WGShipCrewTest.CrewJudgeByZoneAndStanding | | |
| ⬜ | WGShipCrewTest.CrewWalkTheirZones | | |
| ⬜ | WGShipJobsTest.JobsClosedRelieveAndHandBack | | |
| ⬜ | WGShipJobsTest.JobsNeverLiftABarOrLowerAStanding | | |
| ⬜ | WGShipPresetTest.PresetRoundTripOntoAFreshShip | | |
| ⬜ | WGShipRosterTest.PostsStaffAndRestaff | | |
| ⬜ | WGShipRosterTest.CountersStandDownAndHandOver | | |
| ⬜ | WGShipServiceTest.RulesPriceEachCustomer | | |
| ⬜ | WGShipZoneTest.ZoneSwitchRewritesItsDoors | | |
| ⬜ | WGShipZoneTest.ListsAndBarredFollowAtOnce | | |
| ⬜ | WGShipZoneTest.OfficersOperateButDoNotConfigure | | |
| ⬜ | WGShipZoneTest.AdminsPassAndHoldTheConsole | | |
| ⬜ | WGShipZoneTest.ListedAdminKeepsTheirStanding | | |
| ⬜ | WGShipZoneTest.AccessTabLeavesZoneDoorsAlone | | |

## BoardingAction

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | WGBoardingActionTest.HeldShipCantJumpUntilEverythingLetsGo | | |
| ⬜ | WGBoardingActionTest.DisruptionStopsASpoolAndTheShipCanJumpAfter | | |
| ⬜ | WGBoardingActionTest.DartSinksIntoAMachineAndGoesWithIt | | |
| ⬜ | WGBoardingActionTest.HackLandsInStagesAndEndsWithTheCable | | |
| ⬜ | WGBoardingActionTest.CablePaysOutThenPartsPastItsLength | | |
| ⬜ | WGBoardingActionTest.ShieldStopsTheDart | | |
| ⬜ | WGBoardingActionTest.DartLeavesItsOwnShipsShield | | |
| ⬜ | WGBoardingActionTest.ShotOffAProtectedGridLeavesNoHack | | |
| ⬜ | WGBoardingActionTest.HelmSurvivesTheHolderBeingDeleted | | |
| ⬜ | WGBoardingActionTest.BannerShowsEachRowOnlyWhenItApplies | | |
| ⬜ | WGBoardingActionTest.ShipDockedToAProtectedGridCantBeHeld | | |
| ⬜ | WGBoardingActionTest.DockedShipsShareTheGunLock | | |
| ⬜ | WGBoardingActionTest.StationDoesntPassTheGunLockOn | | |
| ⬜ | WGBoardingActionTest.LockdownStopsLedShotsAndNpcGunners | | |

## AiCamp

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | WGAiCampTest.CampIsSpawnedRoundThePlayerOnAPlanet | | |
| ⬜ | WGAiCampTest.CampOnADeckKeepsWhatStandsThere | | |

## PlanetControl

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | WGPlanetControlTest.TheCommandChangesAPlanetsSky | | |

## AdminObserver

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | AdminKitCatalogueTest.EveryEntrySpawnsAndTheDefaultKitIsListed | | |
| ⬜ | AdminKitRoundTripTest.LayoutSurvivesANewObserver | | |
| ⬜ | AdminKitRulesTest.OnlyTheCatalogueIsSavedAndGiven | | |
| ⬜ | AdminObserverStoreTest.SavedDocumentSurvivesReconnect | | |
| ⬜ | AvatarBodyTest.BodyIsInertAndGoesWithItsObserver | | |
| ⬜ | AvatarBodyTest.LivingPlayerReceivesTheBodyOnlyWhileManifested | | |
| ⬜ | AvatarBodyTest.HidingKeepsTheGhostColour | | |
| ⬜ | AvatarOutfitTest.GearAndSavedLayoutBothDressTheBody | | |
| ⬜ | AvatarOutfitTest.SpeechUsesTheCharactersNameAndVoice | | |
| ⬜ | AvatarPrototypeRulesTest.OnlyRealPrototypesWithASpriteAreAvatars | | |
| ⬜ | ManifestPermissionTest.OnlyAnAdminInAnObserverManifests | | |
| ⬜ | ManifestPermissionTest.AccountNameStaysOutUnlessAskedFor | | |
| ⬜ | ManifestSpeechTest.LivingPlayerHearsAManifestedObserver | | |
| ⬜ | ManifestSpeechTest.ObserverChannelsFollowManifesting | | |
| ⬜ | ManifestVisibilityTest.LivingPlayerSeesOnlyAManifestedObserver | | |
| ⬜ | ObserverPanelRequestsTest.RequestsAreSavedForAnAdminAndRefusedOtherwise | | |
| ⬜ | StaffMarkerFloorTest.MarkedEntitySaysSoEverywhere | | |

## Cyborgs

| | Тест | Время, с | Ошибка |
|---|---|---|---|
| ⬜ | BorgPdaTest.BorgPdaHasVagrantAppsAndChatsTest | | |
| ⬜ | BorgPdaTest.BorgOpensPdaOnClientTest | | |
| ⬜ | BorgPdaTest.BorgPdaSlotsTakeNothingTest | | |
| ⬜ | BorgPowerTest.DrinksIntoSlottedCellTest | | |
| ⬜ | BorgRadioKeysTest.BorgKeysAddChannelsTest | | |
| ⬜ | BorgRadioKeysTest.AiReturnRestoresCyborgChannelsTest | | |
| ⬜ | BorgShipAccessTest.CrewDoorAdmitsStowedCardTest | | |
| ⬜ | BorgShipPurchaseTest.BuysWithIssuedCardTest | | |
| ⬜ | BorgShipPurchaseTest.TraderTakesIssuedCardTest | | |
| ⬜ | WGAiChatRecipientsTest.DeletedDroneTest | | |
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
