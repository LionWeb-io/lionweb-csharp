// Copyright 2026 TRUMPF Laser SE and other contributors
//
// Licensed under the Apache License, Version 2.0 (the "License")
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// SPDX-FileCopyrightText: 2024 TRUMPF Laser SE and other contributors
// SPDX-License-Identifier: Apache-2.0

namespace LionWeb.Protocol.Delta.Test.External;

using Client;
using Core;
using Core.M1;
using Delta.Client;
using Delta.Repository;
using Message.Command;

/// <summary>
/// Sends externally provided commands (<c>NNcommand.json</c>) from a client to a repository
/// and compares both the repository's and another subscribed client's model to the expected model (<c>NNmodel.json</c>) after each step.
/// </summary>
[TestClass]
[Ignore("DynamicNode implementation has issues")]
public class ExternalRepositoryTests : ExternalDeltaTestsBase
{
    private const string _repositoryId = "repo";
    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.V2023_1, ScenarioRole.Repository)]
    public Task V2023_1(Scenario scenario) => Run(scenario, LionWebVersions.v2023_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.V2024_1, ScenarioRole.Repository)]
    public Task V2024_1(Scenario scenario) => Run(scenario, LionWebVersions.v2024_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.V2026_1, ScenarioRole.Repository)]
    public Task V2026_1(Scenario scenario) => Run(scenario, LionWebVersions.v2026_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.All, ScenarioRole.Repository)]
    public Task All_V2023_1(Scenario scenario) => Run(scenario, LionWebVersions.v2023_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.All, ScenarioRole.Repository)]
    public Task All_V2024_1(Scenario scenario) => Run(scenario, LionWebVersions.v2024_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.All, ScenarioRole.Repository)]
    public Task All_V2026_1(Scenario scenario) => Run(scenario, LionWebVersions.v2026_1);

    private async Task Run(Scenario scenario, LionWebVersions lionWebVersion)
    {
        var languages = ResolveLanguages(scenario.Folder.Directory(), lionWebVersion);

        var steps = scenario.Steps();

        var repositoryForest = new Forest();
        var repositoryConnector = new DeltaRepositoryConnector(lionWebVersion);
        using var repository = new LionWebTestRepository(lionWebVersion, languages, "testRepository", repositoryForest, repositoryConnector,
            s => TestContext.WriteLine(s));

        var receivingClientForest = new Forest();
        var receivingClientConnector = new TestDeltaClientConnector(lionWebVersion);
        using var receivingClient = new LionWebTestClient(lionWebVersion, languages, "receivingClient", receivingClientForest, receivingClientConnector,
            s => TestContext.WriteLine(s));
        receivingClientConnector.Connect("receivingClient", repositoryConnector);
        await receivingClient.SignOn(_repositoryId);
        await receivingClient.SubscribeToChangingPartitions(true, true);

        var sendingClientForest = new Forest();
        var sendingClientConnector = new TestDeltaClientConnector(lionWebVersion);
        using var sendingClient = new LionWebTestClient(lionWebVersion, languages, "sendingClient", sendingClientForest, sendingClientConnector,
            s => TestContext.WriteLine(s));
        sendingClientConnector.Connect("sendingClient", repositoryConnector);
        await sendingClient.SignOn(_repositoryId);
        await sendingClient.SubscribeToChangingPartitions(true, true);

        sendingClientForest.AddPartitions(DeserializeModel(steps.First().Single(), lionWebVersion, languages).Partitions);

        foreach (var step in steps.Skip(1))
        {
            var cmd = DeserializeDelta<IDeltaCommand>(step.First(f => f.Name.Contains("command")), lionWebVersion);
            await sendingClientConnector.SendToRepository(cmd);

            var nextForest = DeserializeModel(step.First(f => f.Name.Contains("model")), lionWebVersion, languages);

            AssertEqual(nextForest, repositoryForest, $"{step.Key} (repository)");
            AssertEqual(nextForest, receivingClientForest, $"{step.Key} (receiving client)");
        }
    }
}
