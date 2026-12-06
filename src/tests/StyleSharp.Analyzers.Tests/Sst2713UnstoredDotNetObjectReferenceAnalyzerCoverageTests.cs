// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using VerifyReference = StyleSharp.Analyzers.Tests.CSharpAnalyzerVerifier<StyleSharp.Analyzers.Sst2713UnstoredDotNetObjectReferenceAnalyzer>;

namespace StyleSharp.Analyzers.Tests;

/// <summary>Coverage tests for SST2713, which reports an unstored <c>DotNetObjectReference.Create(...)</c> call.</summary>
public class Sst2713UnstoredDotNetObjectReferenceAnalyzerCoverageTests
{
    /// <summary>An in-source stub of the interop callback reference and its factory.</summary>
    private const string InteropStub = """
                                       namespace Microsoft.JSInterop
                                       {
                                           public sealed class DotNetObjectReference<TValue> : System.IDisposable
                                               where TValue : class
                                           {
                                               internal DotNetObjectReference() { }

                                               public void Dispose() { }
                                           }

                                           public static class DotNetObjectReference
                                           {
                                               public static DotNetObjectReference<TValue> Create<TValue>(TValue value)
                                                   where TValue : class => new DotNetObjectReference<TValue>();
                                           }
                                       }
                                       """;

    /// <summary>Verifies a namespace-qualified factory call is reported.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task QualifiedFactoryReceiverIsReportedAsync()
    {
        const string Source = """
                              public class Widget
                              {
                                  public void Register()
                                  {
                                      {|SST2713:Microsoft.JSInterop.DotNetObjectReference.Create(this)|};
                                  }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies a qualified receiver that does not end in the factory type name is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task QualifiedReceiverWithOtherNameIsSilentAsync()
    {
        const string Source = """
                              public class Factory
                              {
                                  public object Create(object value) => value;
                              }

                              public class Widget
                              {
                                  private Factory Maker { get; } = new Factory();

                                  public void Register()
                                  {
                                      this.Maker.Create(this);
                                  }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Verifies a receiver that is neither a simple nor a qualified name is ignored.</summary>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Test]
    public async Task ReceiverThatIsAnExpressionIsSilentAsync()
    {
        const string Source = """
                              public class Factory
                              {
                                  public object Create(object value) => value;
                              }

                              public class Widget
                              {
                                  public void Register()
                                  {
                                      new Factory().Create(this);
                                      _ = new Wrapper(Microsoft.JSInterop.DotNetObjectReference.Create(this));
                                  }

                                  private sealed class Wrapper
                                  {
                                      public Wrapper(object value) => _ = value;
                                  }
                              }
                              """;
        await VerifyAsync(Source);
    }

    /// <summary>Runs the analyzer against the source plus the interop stub.</summary>
    /// <param name="source">The source with diagnostic markup.</param>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    private static async Task VerifyAsync(string source)
    {
        var test = new VerifyReference.Test { TestCode = source };
        test.TestState.Sources.Add(("InteropStub.cs", InteropStub));
        await test.RunAsync(CancellationToken.None);
    }
}
