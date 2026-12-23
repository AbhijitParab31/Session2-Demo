namespace LeaveManager.Tests;

// About this file: characterisation tests from specs/002-public-holidays.
// Task T1 pinned what the code did BEFORE the change: 25 to 29 Jan 2027 was 5 days, and Tuesday 26 Jan
// (a public holiday) alone was 1 day. Task T2 changed them to the numbers the spec asks for.
public sealed class PublicHolidayCharacterisationTests : IDisposable
{
    private readonly TestData _data = new();

    public void Dispose() => _data.Dispose();

    [Fact]
    public void Week_with_26_January()
    {
        Assert.Equal(4, _data.Service().CountDays(new(2027, 1, 25), new(2027, 1, 29)));
    }

    [Fact]
    public void Week_with_no_public_holiday()
    {
        Assert.Equal(6, _data.Service().CountDays(new(2027, 1, 11), new(2027, 1, 18)));
    }

    [Fact]
    public void Republic_Day_alone()
    {
        Assert.Equal(0, _data.Service().CountDays(new(2027, 1, 26), new(2027, 1, 26)));
    }
}
