using Content.Shared._WG.Wolfmed.Medical;
using Content.Shared.Chemistry.Reaction;
using Content.Shared.Body.Components;
using Content.Shared.Body.Events;
using Content.Shared.Body.Organ;
using Content.Shared.Chemistry.Components;
using Content.Shared.Chemistry.Components.SolutionManager;
using Content.Shared.Chemistry.EntitySystems;
using Robust.Shared.Containers;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Shared.Body.Systems
{
    public sealed partial class StomachSystem : EntitySystem
    {
        [Dependency] private IGameTiming _gameTiming = default!;
        [Dependency] private SharedSolutionContainerSystem _solutionContainerSystem = default!;

        [Dependency] private WolfmedOralAbsorptionSystem _wolfmedAbsorption = default!; // WOLFGATE(Wolfmed): playtest 1

        public const string DefaultSolutionName = "stomach";

        public override void Initialize()
        {
            SubscribeLocalEvent<StomachComponent, MapInitEvent>(OnMapInit);
            SubscribeLocalEvent<StomachComponent, EntityUnpausedEvent>(OnUnpaused);
            SubscribeLocalEvent<StomachComponent, EntRemovedFromContainerMessage>(OnEntRemoved);
            SubscribeLocalEvent<StomachComponent, ApplyMetabolicMultiplierEvent>(OnApplyMetabolicMultiplier);
            SubscribeLocalEvent<StomachComponent, SolutionRelayEvent<ReactionAttemptEvent>>(OnReactionAttempt); // WOLFGATE(Wolfmed): salted food and water must not form saline
        }

        // WOLFGATE(Wolfmed) START: salted food and water must not form saline
        private void OnReactionAttempt(Entity<StomachComponent> ent, ref SolutionRelayEvent<ReactionAttemptEvent> args)
        {
            if (args.Name == DefaultSolutionName && WolfmedOralAbsorptionSystem.BlockedInBody(args.Event.Reaction))
                args.Event.Cancelled = true;
        }
        // WOLFGATE END

        private void OnMapInit(Entity<StomachComponent> ent, ref MapInitEvent args)
        {
            ent.Comp.NextUpdate = _gameTiming.CurTime + ent.Comp.AdjustedUpdateInterval;
        }

        private void OnUnpaused(Entity<StomachComponent> ent, ref EntityUnpausedEvent args)
        {
            ent.Comp.NextUpdate += args.PausedTime;
        }

        private void OnEntRemoved(Entity<StomachComponent> ent, ref EntRemovedFromContainerMessage args)
        {
            // Make sure the removed entity was our contained solution
            if (ent.Comp.Solution is not { } solution || args.Entity != solution.Owner)
                return;

            // Cleared our cached reference to the solution entity
            ent.Comp.Solution = null;
        }

        public override void Update(float frameTime)
        {
            var query = EntityQueryEnumerator<StomachComponent, OrganComponent, SolutionContainerManagerComponent>();
            while (query.MoveNext(out var uid, out var stomach, out var organ, out var sol))
            {
                if (_gameTiming.CurTime < stomach.NextUpdate)
                    continue;

                stomach.NextUpdate += stomach.AdjustedUpdateInterval;

                // WOLFGATE(Dormancy): an NPC body no player is near on a planet skips its upkeep
                var wgUpkeep = new Content.Shared._WG.Dormancy.WGBodyUpkeepAttemptEvent(uid);
                RaiseLocalEvent(ref wgUpkeep);
                if (wgUpkeep.Cancelled)
                    continue;

                // Get our solutions
                if (!_solutionContainerSystem.ResolveSolution((uid, sol), DefaultSolutionName, ref stomach.Solution, out var stomachSolution))
                    continue;

                // WOLFGATE(Wolfmed): an empty stomach with nothing digesting has nothing to move.
                if (stomach.ReagentDeltas.Count == 0 && stomachSolution.Contents.Count == 0)
                    continue;

                if (organ.Body is not { } body || !_solutionContainerSystem.TryGetSolution(body, stomach.BodySolutionName, out var bodySolution))
                    continue;

                var transferSolution = new Solution();

                _wolfmedAbsorption.TrackUntracked(stomach, stomachSolution); // WOLFGATE(Wolfmed): reaction products were stuck in the stomach for good

                var queue = new RemQueue<StomachComponent.ReagentDelta>();
                foreach (var delta in stomach.ReagentDeltas)
                {
                    delta.Increment(stomach.AdjustedUpdateInterval);
                    if (delta.Lifetime > _wolfmedAbsorption.GetDigestionDelay(stomach, delta.ReagentQuantity.Reagent.Prototype)) // WOLFGATE(Wolfmed): playtest 1: painkillers absorb fast
                    {
                        if (stomachSolution.TryGetReagent(delta.ReagentQuantity.Reagent, out var reagent))
                        {
                            if (reagent.Quantity > delta.ReagentQuantity.Quantity)
                                reagent = new(reagent.Reagent, delta.ReagentQuantity.Quantity);

                            var wgGrade = stomachSolution.GetPurity(reagent.Reagent.Prototype); // WOLFGATE(WolfChem): read before the removal prunes it
                            stomachSolution.RemoveReagent(reagent);
                            // WOLFGATE(WolfChem) START: a digested reagent keeps its grade
                            // transferSolution.AddReagent(reagent);
                            transferSolution.AddReagent(reagent.Reagent, reagent.Quantity, wgGrade);
                            // WOLFGATE END
                        }

                        queue.Add(delta);
                    }
                }

                foreach (var item in queue)
                {
                    stomach.ReagentDeltas.Remove(item);
                }

                _solutionContainerSystem.UpdateChemicals(stomach.Solution.Value);

                // Transfer everything to the body solution!
                _solutionContainerSystem.TryAddSolution(bodySolution.Value, transferSolution);
            }
        }

        private void OnApplyMetabolicMultiplier(Entity<StomachComponent> ent, ref ApplyMetabolicMultiplierEvent args)
        {
            ent.Comp.UpdateIntervalMultiplier = args.Multiplier;
        }

        public bool CanTransferSolution(
            EntityUid uid,
            Solution solution,
            StomachComponent? stomach = null,
            SolutionContainerManagerComponent? solutions = null)
        {
            return Resolve(uid, ref stomach, ref solutions, logMissing: false)
                && _solutionContainerSystem.ResolveSolution((uid, solutions), DefaultSolutionName, ref stomach.Solution, out var stomachSolution)
                // TODO: For now no partial transfers. Potentially change by design
                && stomachSolution.CanAddSolution(solution);
        }

        public bool TryTransferSolution(
            EntityUid uid,
            Solution solution,
            StomachComponent? stomach = null,
            SolutionContainerManagerComponent? solutions = null)
        {
            if (!Resolve(uid, ref stomach, ref solutions, logMissing: false)
                || !_solutionContainerSystem.ResolveSolution((uid, solutions), DefaultSolutionName, ref stomach.Solution)
                || !CanTransferSolution(uid, solution, stomach, solutions))
            {
                return false;
            }

            _solutionContainerSystem.TryAddSolution(stomach.Solution.Value, solution);
            // Add each reagent to ReagentDeltas. Used to track how long each reagent has been in the stomach
            foreach (var reagent in solution.Contents)
            {
                stomach.ReagentDeltas.Add(new StomachComponent.ReagentDelta(reagent));
            }

            return true;
        }
    }
}
