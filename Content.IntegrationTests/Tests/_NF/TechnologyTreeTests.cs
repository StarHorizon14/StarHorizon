using System.Collections.Generic;
using System.Linq;
using Content.Shared._NF.Research.Prototypes;
using Content.Shared.Research.Prototypes;
using Robust.Shared.Maths;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._NF;

[TestFixture]
public sealed class TechnologyTreeTests
{
    [Test]
    public async Task CheckTechTreeConsistency()
    {
        await using var pair = await PoolManager.GetServerClient();
        var server = pair.Server;

        var protoManager = server.ResolveDependency<IPrototypeManager>();

        Dictionary<Vector2i, string> techNamesByPosition = new();

        await server.WaitPost(() =>
        {
            var blueprintablePrototypes = protoManager.EnumeratePrototypes<BlueprintPrototype>()
                .SelectMany(it => it.Packs)
                .SelectMany(it => protoManager.TryIndex(it, out var proto) ? proto.Recipes : [])
                .ToHashSet();

            // StarHorizon: lathes take researched recipes from the server as well, so a blueprint is not the only way.
            var latheSystem = server.System<Content.Server.Lathe.LatheSystem>();
            var printable = pair.GetPrototypesWithComponent<Content.Shared.Lathe.LatheComponent>()
                .SelectMany(it => latheSystem.GetAllPossibleRecipes(it.Item2))
                .ToHashSet();
            printable.UnionWith(blueprintablePrototypes);

            Assert.Multiple(() =>
            {
                foreach (var tech in protoManager.EnumeratePrototypes<TechnologyPrototype>())
                {
                    Assert.That(techNamesByPosition.TryGetValue(tech.Position, out var techName), Is.False, $"Tech {tech.ID} has a duplicate position {tech.Position} with {techName}.");
                    techNamesByPosition[tech.Position] = tech.ID;

                    foreach (var recipe in tech.RecipeUnlocks)
                    {
                        Assert.That(protoManager.TryIndex(recipe, out var proto), Is.True, $"Technology {tech.ID} unlocks recipe {recipe} which does not exist.");
                        Assert.That(printable, Contains.Item(recipe), $"Technology {tech.ID} unlocks recipe {recipe} which neither a lathe nor a blueprint can print."); // StarHorizon: was blueprints alone
                    }

                    foreach (var prereq in tech.TechnologyPrerequisites)
                    {
                        Assert.That(protoManager.TryIndex(prereq, out var proto), Is.True, $"Technology {tech.ID} has {prereq} as a pre-requisite, but {prereq} is not a valid technology.");
                    }
                }
            });
        });
        await server.WaitRunTicks(1);
        await pair.CleanReturnAsync();
    }
}
