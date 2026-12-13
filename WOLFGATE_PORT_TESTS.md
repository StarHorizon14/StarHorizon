# Тесты порта Wolfgate: прогон по одному

Обновлено: 2026-12-13 12:30. Каждый тест запускается отдельно, чтобы падение одного не портило следующий. ✅ прошёл, ❌ упал, ⬜ ещё не запускался. Сначала идут тесты ИИ.

| Раздел | Всего | ✅ | ❌ | ⬜ |
|---|---|---|---|---|
| NpcCrew (ИИ) | 168 | 32 | 4 | 132 |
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
| ❌ | WGCrewLifeTest.VerminAreNoBoardersAndBorersAlwaysAre | 49 | 1 из 1: Robust.Shared.GameObjects.EntityCreationException : Attempted to spawn an entity with an invalid prototype: MobCorticalBorer |
| ✅ | WGCrewLifeTest.JanitorsHuntMice | 45 |  |
| ✅ | WGCrewLifeTest.GeneralQuartersSendsCrewToStations | 56 |  |
| ❌ | WGCrewLifeTest.HolodoorsCloseBehindYou | 48 | 1 из 1: Robust.Shared.GameObjects.EntityCreationException : Attempted to spawn an entity with an invalid prototype: WGHoloDoor |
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
| ❌ | WGCrewTest.ReleasedHelmRestoresDampening | 60 | 1 из 1: Assert.That(shuttles.NfGetInertiaDampeningMode(ship.Grid), Is.EqualTo(InertiaDampeningMode.Off)) Expected: Off But was:  Station |
| ✅ | WGCrewTest.LooterTakesValuablesAndLeavesClutter | 49 |  |
| ✅ | WGCrewTest.LootCompletesWhenTheRaidCannotGoOn | 51 |  |
| ✅ | WGCrewTest.LootIsStowedClearOfTheAirlock | 53 |  |
| ✅ | WGCrewTest.AttackOnOneCrewmanIsAnsweredByTheCrewsFighters | 46 |  |
| ✅ | WGCrewTest.WarnedStrangerWhoStaysIsTakenOn | 45 |  |
| ✅ | WGCrewTest.DeadBoarderNoLongerCountsAboardThePrey | 45 |  |
| ❌ | WGCrewTest.CrewIgnoresAiEquipmentAsBoarders | 44 | 1 из 1: Assert.That(ai.RemoteEntity, Is.Not.Null) Expected: not null But was:  null |
| ✅ | WGCrewTest.CrewDetectsPhysicalBoarders | 48 |  |
| ✅ | WGCrewTest.CaptainRestoresHeldStationAfterEvasiveOrbit | 145 |  |
| ⬜ | WGCrewTest.CaptainEvasionContinuationPreservesTimedQueue | | |
| ⬜ | WGCrewTest.CaptainResumesAutomaticDeparture | | |
| ⬜ | WGCrewTest.ChefCooksMissingDishFromStores | | |
| ⬜ | WGCrewTest.ChefPantryRestockIsBounded | | |
| ⬜ | WGCrewTest.CrewOrbitQueueUsesTargetCenter | | |
| ⬜ | WGCrewTest.CrewCircleEditorDefaultsPreserveEdits | | |
| ⬜ | WGCrewTest.CrewProtectionEndsForAttackers | | |
| ⬜ | WGCrewTest.CrewSameLabelOnAnotherShipIsNotAnAlly | | |
| ⬜ | WGCrewTest.ShipDisabledNeedsSustainedIncapacity | | |
| ⬜ | WGCrewTest.CrewShipThreatsExpirePerVessel | | |
| ⬜ | WGCrewTest.DeterringCrewAnswersFireFromBeyondItsReach | | |
| ⬜ | WGCrewTest.CrewAttackersShipIsAnEnemyVessel | | |
| ⬜ | WGCrewTest.StrippingACrewmanIsAnAttack | | |
| ⬜ | WGCrewTest.CarriedOffCorpsesOutliveTheirCrew | | |
| ⬜ | WGCrewTest.GunnerSharesGunsAmongAttackers | | |
| ⬜ | WGCrewTest.RammingIsAnAttackAndBumpingIsNot | | |
| ⬜ | WGCrewTest.FormationPartnerFiringOnHullBecomesHostile | | |
| ⬜ | WGCrewTest.HandheldShieldHitsAreNotShipAttacks | | |
| ⬜ | WGCrewTest.CannonAttributionEndsWithItsGunner | | |
| ⬜ | WGCrewTest.ExpiredRetaliationKeepsBoardingHostility | | |
| ⬜ | WGCrewTest.CaptainEvadesShipAttack | | |
| ⬜ | WGCrewTest.HullFireAlertsCrewAndRadio | | |
| ⬜ | WGCrewTest.CaptainHoldsAndResumesCourse | | |
| ⬜ | WGCrewTest.GunnerSitsAtConsole | | |
| ⬜ | WGCrewTest.GunnerStandsWhenChairTaken | | |
| ⬜ | WGCrewTest.PilotTakesSharedChairFromGunner | | |
| ⬜ | WGCrewTest.PilotSitsAtHelm | | |
| ⬜ | WGCrewTest.CrewSkipsFailedWorkTarget | | |
| ⬜ | WGCrewTest.CrewAccessSetsUpShipsOnly | | |
| ⬜ | WGCrewTest.CrewRadioSpeaksThroughOneOperator | | |
| ⬜ | WGCrewTest.CrewUsesAccessBeforePrying | | |
| ⬜ | WGCrewTest.CrewShipAccessFollowsItsCard | | |
| ⬜ | WGCrewTest.CrewAccessSurvivesDeathAndCardSwaps | | |
| ⬜ | WGCrewTest.CrewEscortSharesAttacksAcrossGroupsAndEvasiveOrders | | |
| ⬜ | WGCrewTest.CrewEscortMembershipEndsWithExplicitOrders | | |
| ⬜ | WGCrewTest.CrewEscortMembershipRequiresCurrentEscort | | |
| ⬜ | WGCrewTest.CrewEscortRetaliatesAgainstSameFactionAndExpires | | |
| ⬜ | WGCrewTest.CrewCannonShotsPreserveTheirOriginalController | | |
| ⬜ | WGCrewTest.CrewSkipsRestrictedSnapshotStructures | | |
| ⬜ | WGCrewTest.CrewRepairHonorsGridAndToolRestrictions | | |
| ⬜ | WGCrewTest.EscortsKeepFormationWhenLeaderTurns | | |
| ⬜ | WGCrewTest.DredgerDocksAtDrillsite | | |
| ⬜ | WGCrewTest.CrewSetupWindowConstructs | | |
| ⬜ | WGCrewTest.PilotDocksWithThrusters | | |
| ⬜ | WGCrewTest.PilotRestoresCourseAfterCaptainDies | | |
| ⬜ | WGCrewTest.CaptainHoldsWhenSavedTargetIsGone | | |
| ⬜ | WGCrewTest.CaptainReactsToShipThreatAfterBoarderAlert | | |
| ⬜ | WGCrewTest.AbsentCrewDelayUndockOnlyForAWhile | | |
| ⬜ | WGCrewTest.HoldingShipFacesThreatsOnlyWhenTold | | |
| ⬜ | WGCrewTest.PirateHullSwapsDurasteelForPlastitanium | | |
| ⬜ | WGCrewTest.BigHullSwapsAreSpreadOverTicks | | |
| ⬜ | WGCrewTest.HaulerHullKeepsItsDurasteel | | |
| ⬜ | WGCrewTest.PirateProfilesNeverFlyDurasteel | | |
| ⬜ | WGCrewTest.HunterProfileSetsNoSpeedCap | | |
| ⬜ | WGCrewTest.UncappedTravelBudgetCountsOnTheHullsTopSpeed | | |
| ⬜ | WGCrewTest.HunterOutrunsACappedPilot | | |
| ⬜ | WGCrewTest.CrewNavigationOrbitPhysicallyRespectsRangeAndSpeed | | |
| ⬜ | WGCrewTest.CrewNavigationHoldSettlesAndRetainsAnchor | | |
| ⬜ | WGCrewTest.CrewNavigationEscortAvoidsLeaderDuringTurn | | |
| ⬜ | WGCrewTest.CrewNavigationSettingsValidateAndClone | | |
| ⬜ | WGCrewTest.CrewNavigationSettingsRoundTripInSetupRequest | | |
| ⬜ | WGCrewTest.CrewNavigationEditorRejectsInvalidSettings | | |
| ⬜ | WGCrewTest.RemoteCrewRunsEditableQueue | | |
| ⬜ | WGCrewTest.ForgivingProfileNeverTurnsOnItsOwn | | |
| ⬜ | WGCrewTest.CrewGivesUpOnUnpryableDoor | | |
| ⬜ | WGCrewTest.CrewChambersLoadedGun | | |
| ⬜ | WGCrewTest.CrewReloadsOrSwitches | | |
| ⬜ | WGCrewTest.WieldedRifleReloadsFromAPocket | | |
| ⬜ | WGCrewTest.CrewReloadFromWebbing | | |
| ⬜ | WGCrewTest.SpentChamberFallsBackToUnarmed | | |
| ⬜ | WGCrewTest.EmptyCrewDoesNotScavengeOrChaseOffShip | | |
| ⬜ | WGCrewTest.BoardersNeedSightAndWorkingRadio | | |
| ⬜ | WGCrewTest.CrewActionSpeechIsRateLimited | | |
| ⬜ | WGCrewTest.AirlessHullIsCrewedInVoidKits | | |
| ⬜ | WGCrewTest.AttackingShipTurnsItsGunSideToTheTarget | | |
| ⬜ | WGCrewTest.CrewEnrollsUnmanagedShip | | |
| ⬜ | WGCrewTest.CrewCannotDamageFriendlyCrew | | |
| ⬜ | WGCrewTest.CrewBoardingRules | | |
| ⬜ | WGCrewTest.BrandishRuleDefersToTheShipsCommand | | |
| ⬜ | WGCrewTest.CrewSpawnWithTheirSuitSensorsOff | | |
| ⬜ | WGCrewTest.CrewNavigationProfilesStayIndependentAcrossShips | | |
| ⬜ | WGCrewTest.CrewServerRejectsInvalidNavigationAtomically | | |
| ⬜ | WGCrewTest.CrewLiveNavigationEditsPreserveOrders | | |
| ⬜ | WGCrewTest.GunnerOperatesConsoleUntilLost | | |
| ⬜ | WGCrewTest.CrewSetupValidatesAndSpawnsMission | | |
| ⬜ | WGCrewTest.CrewSetupKitsOutPostsInUnsafeAir | | |
| ⬜ | WGCrewTest.ArenaRefusesSecondRunAndClears | | |
| ⬜ | WGCrewTest.CrewSetupPollingKeepsDropdownClicksAndFilterFocus | | |
| ⬜ | WGCrewTest.CrewSetupCloseReleasesDropdownModalAndExternalPopupStillWorks | | |
| ⬜ | WGCrewTest.CrewSetupPollingPreservesCrewAndDraftControls | | |
| ⬜ | WGCrewTest.CrewSetupIgnoresStaleQueueAcknowledgement | | |
| ⬜ | WGCrewTest.CrewSetupDeduplicatesPendingActions | | |
| ⬜ | WGCrewTest.CrewSetupNewVesselClearsOldRoster | | |
| ⬜ | WGCrewTest.CrewSetupNewestPlanWins | | |
| ⬜ | WGCrewTest.CrewSetupPollingPreservesQueueDraft | | |
| ⬜ | WGCrewTest.CrewSetupMissingShipClearsSelection | | |
| ⬜ | WGCrewTest.CrewSetupNormalizesHiddenTaskParameters | | |
| ⬜ | WGCrewTest.CrewSetupCreationIsIndependentOfManualOrders | | |
| ⬜ | WGCrewTest.CrewSetupPollsFramesNotPredictionReplays | | |
| ⬜ | WGCrewTest.CrewSetupPreservesServerVerbMenus | | |
| ⬜ | WGCrewTest.ShipIsDisabledOnceItLosesThrustAndWeapons | | |
| ⬜ | WGCrewTest.CrewShoveACrateOutOfTheirWay | | |
| ⬜ | WGCrewTest.CrewSkillScalesAndReachesTheCrew | | |
| ⬜ | WGCrewTest.GreenCrewTakeMoreDamageThanElite | | |
| ⬜ | WGCrewTest.IdleCrewMaySleepUntilTheyHaveSomethingToDo | | |
| ⬜ | WGCrewTest.StationCrewReturnAndLimitRetaliation | | |
| ⬜ | WGCrewTest.SkillTableAndOffsetsClamp | | |
| ⬜ | WGCrewTest.CrewReacquireAnExpectedTargetSooner | | |
| ⬜ | WGCrewTest.RegularCrewBraceAndGreensDoNot | | |
| ⬜ | WGCrewTest.GrenadeChecksAgainBeforeItLeavesTheHand | | |
| ⬜ | WGCrewTest.WieldingRiflemanReadiesHisGrenade | | |
| ⬜ | WGCrewTest.CrewCombatTargetRechecksAfterPlanning | | |
| ⬜ | WGCrewTest.NearbyLookupIsReusedOnlyBriefly | | |
| ⬜ | WGCrewTest.ProfileTitlesReplaceTheRolesOwn | | |
| ⬜ | WGCrewTest.CrewReplacesLowOxygenTank | | |
| ⬜ | WGCrewTest.CrewRebuildsSnapshot | | |
| ⬜ | WGCrewTest.CrewRepairsWithRealTool | | |
| ⬜ | WGCrewTest.CrewCarriesSuppliesHome | | |
| ⬜ | WGCrewTest.CrewHolstersWhenNoLiveThreatRemains | | |
| ⬜ | WGCrewTest.ShipThatLosesMostOfItsHullIsDisabled | | |
| ⬜ | WGCrewTest.DeterringCrewChasesAShooterOnlyThreeTimesItsRange | | |
| ⬜ | WGCrewTest.PilotPrefersAHelmSquareToTheHull | | |
| ⬜ | WGCrewTest.DeckhandDrawsForHostileAndHolstersAfter | | |
| ⬜ | WGCrewTest.PlannerPlansHelmRadioDockAndDeck | | |
| ⬜ | WGCrewTest.PilotTakesHelmAndReleasesOnDeath | | |
| ⬜ | WGCrewTest.PilotRetaliatesAfterBodyDamage | | |
| ⬜ | WGCrewTest.DockPlanPutsStandoffOutsideTheTargetDock | | |
| ⬜ | WGCrewTest.DockFallsBackToFtlDockWhenAllowed | | |
| ⬜ | WGCrewTest.RadioOperatorReportsDocking | | |
| ⬜ | WGCrewTest.RadioOperatorMaydayThenCaptainDownThenSilence | | |
| ⬜ | WGCrewTest.CrewAlertScopeAndDecay | | |
| ⬜ | WGCrewTest.CrewAlertRecruitsDistantDeckhandAndCleansUpDeparture | | |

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
