using System.Net;
using AwesomeAssertions;
using AwesomeAssertions.Execution;
using AwesomeAssertions.Primitives;

namespace SearchMcp.Endpoints.IntegrationTests;

internal class HttpResponseMessageAssertions<TAssertions>(
    HttpResponseMessage subject,
    AssertionChain assertionChain
)
    : ReferenceTypeAssertions<HttpResponseMessage, TAssertions>(subject, assertionChain)
    where TAssertions : HttpResponseMessageAssertions<TAssertions>
{
    protected override string Identifier => "HttpResponseMessage";

    public AndConstraint<TAssertions> HaveStatusCode(
        HttpStatusCode expected,
        string because = "",
        params object[] becauseArgs
    )
    {
        CurrentAssertionChain
            .ForCondition(Subject.StatusCode == expected)
            .BecauseOf(because, becauseArgs)
            .WithDefaultIdentifier(Identifier)
            .FailWith(
                "Expected {context} to refer to {0}{reason}, but found {1}.",
                expected,
                Subject
            );

        return new AndConstraint<TAssertions>((TAssertions)this);
    }

    public AndConstraint<TAssertions> HaveOkStatus() => HaveStatusCode(HttpStatusCode.OK);

    public AndConstraint<TAssertions> BeSuccessful(
        string because = "",
        params object[] becauseArgs
    )
    {
        CurrentAssertionChain
            .ForCondition(
                ((int)Subject.StatusCode) >= 200 && ((int)Subject.StatusCode) < 300
            )
            .BecauseOf(because, becauseArgs)
            .WithDefaultIdentifier(Identifier)
            .FailWith(
                "Expected {context} to be successful (2xx){reason}, but found {0}.",
                Subject.StatusCode
            );
        return new AndConstraint<TAssertions>((TAssertions)this);
    }

    public AndConstraint<TAssertions> HaveHeader(
        string headerName,
        string? expectedValue = null,
        string because = "",
        params object[] becauseArgs
    )
    {
        var hasHeader = Subject.Headers.TryGetValues(headerName, out var values)
                        || (Subject.Content?.Headers.TryGetValues(headerName, out values)
                            ?? false);
        CurrentAssertionChain
            .ForCondition(hasHeader)
            .BecauseOf(because, becauseArgs)
            .WithDefaultIdentifier(Identifier)
            .FailWith(
                "Expected {context} to have header '{0}'{reason}, but it was not found.",
                headerName
            );
        
        if (expectedValue != null && hasHeader)
        {
            var valueFound = values.Any(v => v == expectedValue);
            CurrentAssertionChain
                .ForCondition(valueFound)
                .BecauseOf(because, becauseArgs)
                .WithDefaultIdentifier(Identifier)
                .FailWith(
                    "Expected {context} header '{0}' to have value '{1}'{reason}, but found {2}.",
                    headerName,
                    expectedValue,
                    string.Join(", ", values)
                );
        }

        return new AndConstraint<TAssertions>((TAssertions)this);
    }

    public AndConstraint<TAssertions> HaveContent(
        string expectedContent,
        string because = "",
        params object[] becauseArgs
    )
    {
        var content = Subject.Content?.ReadAsStringAsync().GetAwaiter().GetResult();
        CurrentAssertionChain
            .ForCondition(content == expectedContent)
            .BecauseOf(because, becauseArgs)
            .WithDefaultIdentifier(Identifier)
            .FailWith(
                "Expected {context} to have content '{0}'{reason}, but found '{1}'.",
                expectedContent,
                content
            );
        return new AndConstraint<TAssertions>((TAssertions)this);
    }

    public AndConstraint<TAssertions> HaveContentType(
        string expectedContentType,
        string because = "",
        params object[] becauseArgs
    )
    {
        var contentType = Subject.Content?.Headers.ContentType?.MediaType;
        CurrentAssertionChain
            .ForCondition(contentType == expectedContentType)
            .BecauseOf(because, becauseArgs)
            .WithDefaultIdentifier(Identifier)
            .FailWith(
                "Expected {context} to have Content-Type '{0}'{reason}, but found '{1}'.",
                expectedContentType,
                contentType
            );
        return new AndConstraint<TAssertions>((TAssertions)this);
    }

    // Optionally, you may want to mark the old method as obsolete for clarity:
    [Obsolete("Use HaveStatusCode instead.")]
    public AndConstraint<TAssertions> BeOfStatusCode(
        HttpStatusCode expected,
        string because = "",
        params object[] becauseArgs
    )
    {
        CurrentAssertionChain
            .ForCondition(Subject.StatusCode == expected)
            .BecauseOf(because, becauseArgs)
            .WithDefaultIdentifier(Identifier)
            .FailWith(
                "Expected {context} to refer to {0}{reason}, but found {1}.",
                expected,
                Subject
            );

        return new AndConstraint<TAssertions>((TAssertions)this);
    }

    [Obsolete("Use HaveOkStatus instead.")]
    public AndConstraint<TAssertions> BeStatusOk() => BeOfStatusCode(HttpStatusCode.OK);

    public AndConstraint<TAssertions> HaveStatusOk(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.OK, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusCreated(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.Created, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusAccepted(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.Accepted, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusNoContent(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.NoContent, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusBadRequest(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.BadRequest, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusUnauthorized(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.Unauthorized, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusForbidden(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.Forbidden, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusNotFound(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.NotFound, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusConflict(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.Conflict, because, becauseArgs);

    public AndConstraint<TAssertions> HaveStatusInternalServerError(
        string because = "",
        params object[] becauseArgs
    ) => HaveStatusCode(HttpStatusCode.InternalServerError, because, becauseArgs);
}

internal class HttpResponseMessageAssertions(
    HttpResponseMessage subject,
    AssertionChain assertionChain
) : HttpResponseMessageAssertions<HttpResponseMessageAssertions>(
    subject,
    assertionChain
);