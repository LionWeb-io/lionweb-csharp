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

using Core;
using Core.Notification;
using Delta.Client;
using Message;
using Message.Event;
using Message.Query;

/// <summary>
/// Feeds externally provided events (<c>NNevent.json</c>) to a client
/// and compares the client's model to the expected model (<c>NNmodel.json</c>) after each step.
/// </summary>
[TestClass]
[Ignore("DynamicNode implementation has issues")]
public class ExternalClientTests : ExternalDeltaTestsBase
{
    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.V2023_1, ScenarioRole.Client)]
    public Task V2023_1(Scenario scenario) => Run(scenario, LionWebVersions.v2023_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.V2024_1, ScenarioRole.Client)]
    public Task V2024_1(Scenario scenario) => Run(scenario, LionWebVersions.v2024_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.V2026_1, ScenarioRole.Client)]
    public Task V2026_1(Scenario scenario) => Run(scenario, LionWebVersions.v2026_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.All, ScenarioRole.Client)]
    public Task All_V2023_1(Scenario scenario) => Run(scenario, LionWebVersions.v2023_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.All, ScenarioRole.Client)]
    public Task All_V2024_1(Scenario scenario) => Run(scenario, LionWebVersions.v2024_1);

    [TestMethod]
    [DynamicData(nameof(ListScenarios), ResourceFolder.All, ScenarioRole.Client)]
    public Task All_V2026_1(Scenario scenario) => Run(scenario, LionWebVersions.v2026_1);

    private async Task Run(Scenario scenario, LionWebVersions lionWebVersion)
    {
        var languages = ResolveLanguages(scenario.Folder.Directory(), lionWebVersion);

        var steps = scenario.Steps();

        var forest = DeserializeModel(steps.First().Single(), lionWebVersion, languages);

        var connector = new SignOnOnlyConnector();
        using var client = new LionWebTestClient(lionWebVersion, languages, "testClient", forest, connector, s => TestContext.WriteLine(s));
        await client.SignOn("repo");

        foreach (var step in steps.Skip(1))
        {
            var evt = DeserializeDelta<IDeltaEvent>(step.First(f => f.Name.Contains("event")), lionWebVersion);
            connector.SendToClient(evt).Wait(StepTimeout);

            var nextForest = DeserializeModel(step.First(f => f.Name.Contains("model")), lionWebVersion, languages);

            Assert.IsEmpty(client.Exceptions, $"Step {step.Key}: client reported errors:\n{string.Join("\n", client.Exceptions)}");
            AssertEqual(nextForest, forest, step.Key);
        }
    }

    /// Stands in for a repository: answers <see cref="SignOnRequest"/> so the client gets a participation id,
    /// and lets the test push events to the client. Any other message from the client is unexpected.
    private class SignOnOnlyConnector : IDeltaClientConnector
    {
        public event EventHandler<IDeltaContent>? ReceivedFromRepository;

        public Task SendToRepository(IDeltaContent content)
        {
            if (content is not SignOnRequest request)
                throw new InvalidOperationException($"Client unexpectedly sent {content.GetType().Name}");

            return SendToClient(new SignOnResponse("dummy", request.QueryId, []));
        }

        public IDeltaContent Convert(INotification notification) =>
            throw new InvalidOperationException($"Client unexpectedly produced {notification.GetType().Name}");

        public Task SendToClient(IDeltaContent content)
        {
            ReceivedFromRepository?.Invoke(this, content);
            return Task.CompletedTask;
        }
    }
}