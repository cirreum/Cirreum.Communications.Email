namespace Cirreum.Communications.Email.Tests;

public sealed class EmailAddressTests {

	[Theory]
	[InlineData("Ann", "Ann <ann@example.com>")]
	[InlineData(" ", "ann@example.com")]
	[InlineData(null, "ann@example.com")]
	public void ToString_IncludesTheNameWhenThereIsOne(string? name, string expected) {
		new EmailAddress("ann@example.com", name).ToString().Should().Be(expected);
	}

	[Fact]
	public void ToString_IsEmptyForADefaultAddress() {
		default(EmailAddress).ToString().Should().BeEmpty();
	}

	[Theory]
	[InlineData("ann@example.com", true)]
	[InlineData("ann@EXAMPLE.com", true)]
	[InlineData(null, false)]
	[InlineData("", false)]
	[InlineData("not-an-address", false)]
	[InlineData(" ann@example.com", false)]
	[InlineData("Ann <ann@example.com>", false)]
	[InlineData("ann@example.com,bob@example.com", false)]
	[InlineData("ann@example.com\r\nBcc: bob@example.com", false)]
	public void IsValidEmailAddress_AcceptsOnlyABareAddress(string? address, bool expected) {
		EmailAddress.IsValidEmailAddress(address).Should().Be(expected);
	}

}
