// Copyright (C) 2026 Davicloud
// SPDX-License-Identifier: GPL-3.0-or-later
// Part of DDT, the Davicloud Deployment Toolkit. Additional terms under GPL section 7 apply, see NOTICE.

using Xunit;

namespace DDT.Core.Tests;

public sealed class ReleaseVersionTests
{
    [Theory]
    [InlineData("26.1.412")]
    [InlineData("v26.1.412")]
    [InlineData("26.1.412-pre")]
    [InlineData("26.1.412+5bc1d1c1")]
    [InlineData("v26.1.412-pre+5bc1d1c1")]
    public void AReleaseIsReadWithOrWithoutTagAndSuffix(string text)
    {
        Assert.True(ReleaseVersion.TryParse(text, out ReleaseVersion version));
        Assert.Equal(new ReleaseVersion(26, 1, 412), version);
        Assert.Equal("26.1.412", version.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("unknown")]
    [InlineData("26.1")]
    [InlineData("26.1.412.0")]
    [InlineData("26.1.-4")]
    [InlineData("26.x.412")]
    public void AnythingElseIsNoRelease(string? text) => Assert.False(ReleaseVersion.TryParse(text, out _));

    [Fact]
    public void ReleasesAreOrderedByTheirThreeNumbers()
    {
        ReleaseVersion[] sorted = [.. new[] { new ReleaseVersion(26, 2, 1), new ReleaseVersion(26, 1, 500), new ReleaseVersion(27, 1, 1), new ReleaseVersion(26, 1, 412) }.Order()];

        Assert.Equal([new(26, 1, 412), new(26, 1, 500), new(26, 2, 1), new(27, 1, 1)], sorted);
        Assert.True(new ReleaseVersion(26, 1, 9) < new ReleaseVersion(26, 1, 10));
    }

    [Fact]
    public void ABuildSuffixDoesNotMakeAnotherRelease()
    {
        Assert.True(ReleaseVersion.TryParse("26.1.412-pre", out ReleaseVersion pre));
        Assert.True(ReleaseVersion.TryParse("26.1.412+abc", out ReleaseVersion commit));

        Assert.Equal(pre, commit);
    }
}
