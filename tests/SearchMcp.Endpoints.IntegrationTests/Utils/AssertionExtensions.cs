using System.Security.Cryptography.X509Certificates;
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using AwesomeAssertions.Primitives;
using ModelContextProtocol.Protocol;

namespace SearchMcp.Endpoints.IntegrationTests;

internal static class AssertionExtensions
{
    extension(HttpResponseMessage subject)
    {
        public HttpResponseMessageAssertions Should() =>
            new HttpResponseMessageAssertions(subject, AssertionChain.GetOrCreate());
    }

    extension(ObjectAssertions objectAssertions)
    {
        public AndConstraint<ObjectAssertions> BeValidRpcJsonResponse(
            string expectedId,
            string expectedVersion = "2.0",
            string because = "",
            params object[] becauseArgs
        ) => objectAssertions.BeValidRpcJsonResponse(
            (object)expectedId,
            expectedVersion,
            because,
            becauseArgs
        );

        public AndConstraint<ObjectAssertions> BeValidRpcJsonResponse(
            long expectedId,
            string expectedVersion = "2.0",
            string because = "",
            params object[] becauseArgs
        ) => objectAssertions.BeValidRpcJsonResponse(
            (object)expectedId,
            expectedVersion,
            because,
            becauseArgs
        );

        private AndConstraint<ObjectAssertions> BeValidRpcJsonResponse(
            object expectedId,
            string expectedVersion = "2.0",
            string because = "",
            params object[] becauseArgs
        )
        {
            var assertionChain = objectAssertions
                .CurrentAssertionChain
                .ForCondition(
                    objectAssertions.Subject is JsonRpcResponse
                    {
                        Id.Id: { } responseId,
                    } rpcResponse
                    && responseId.Equals(expectedId)
                    && rpcResponse.JsonRpc == expectedVersion
                )
                .BecauseOf(because, becauseArgs)
                .WithDefaultIdentifier("object");

            if (objectAssertions.Subject is not JsonRpcResponse response)
            {
                assertionChain.FailWith(
                    "The object is not of type {}",
                    typeof(JsonRpcResponse).ToString()
                );

                return new AndConstraint<ObjectAssertions>(objectAssertions);
            }

            if (expectedId is "")
            {
                assertionChain.FailWith(
                    "Expected empty id and version {0}, but found id {1} and  version {2}.",
                    expectedVersion,
                    response.Id.Id,
                    response.JsonRpc
                );

                return new AndConstraint<ObjectAssertions>(objectAssertions);
            }

            assertionChain.FailWith(
                "Expected id {0} and version {1}, but found id {2} and  version {3}.",
                expectedId,
                expectedVersion,
                response.Id.Id,
                response.JsonRpc
            );

            return new AndConstraint<ObjectAssertions>(objectAssertions);
        }
    }
}