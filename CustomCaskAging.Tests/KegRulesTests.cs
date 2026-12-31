using System.Linq;
using Xunit;

namespace CustomCaskAging.Tests;

public class KegRulesTests
{
    [Fact]
    public void EveryBaseGameRuleHasItsOwnSetting()
    {
        ModConfig config = new()
        {
            KegWineMultiplier = 2f,
            KegJuiceMultiplier = 3f,
            KegBeerMultiplier = 4f,
            KegPaleAleMultiplier = 5f,
            KegMeadMultiplier = 6f,
            KegGreenTeaMultiplier = 7f,
            KegCoffeeMultiplier = 8f,
            KegVinegarMultiplier = 9f
        };

        Assert.Equal(2f, config.GetEffectiveKegMultiplier("Default_Wine"));
        Assert.Equal(3f, config.GetEffectiveKegMultiplier("Default_Juice"));
        Assert.Equal(4f, config.GetEffectiveKegMultiplier("Default_Wheat"));
        Assert.Equal(5f, config.GetEffectiveKegMultiplier("Default_Hops"));
        Assert.Equal(6f, config.GetEffectiveKegMultiplier("Default_Honey"));
        Assert.Equal(7f, config.GetEffectiveKegMultiplier("Default_TeaLeaves"));
        Assert.Equal(8f, config.GetEffectiveKegMultiplier("Default_CoffeeBeans"));
        Assert.Equal(9f, config.GetEffectiveKegMultiplier("Default_Rice"));
    }

    [Fact]
    public void CaskAndKegSettingsAreSeparate()
    {
        ModConfig config = new() { WineMultiplier = 2f, KegWineMultiplier = 3f };

        Assert.Equal(2f, config.GetEffectiveMultiplier("Wine"));
        Assert.Equal(3f, config.GetEffectiveKegMultiplier("Default_Wine"));
        Assert.Null(config.GetEffectiveMultiplier("Default_Wine"));
        Assert.Null(config.GetEffectiveKegMultiplier("Wine"));
    }

    [Fact]
    public void GetEffectiveKegMultiplier_StaysInTheAcceptedRange()
    {
        ModConfig config = new() { KegWineMultiplier = 0f, KegJuiceMultiplier = 5000f };

        Assert.Equal(ModConfig.MinMultiplier, config.GetEffectiveKegMultiplier("Default_Wine"));
        Assert.Equal(ModConfig.MaxMultiplier, config.GetEffectiveKegMultiplier("Default_Juice"));
    }

    [Fact]
    public void Reset_RestoresTheDefaultForEveryKegRule()
    {
        ModConfig config = new()
        {
            KegWineMultiplier = 5f,
            KegJuiceMultiplier = 5f,
            KegBeerMultiplier = 5f,
            KegPaleAleMultiplier = 5f,
            KegMeadMultiplier = 5f,
            KegGreenTeaMultiplier = 5f,
            KegCoffeeMultiplier = 5f,
            KegVinegarMultiplier = 5f
        };

        config.Reset();

        Assert.All(KegRules.BaseGameRuleIds, id => Assert.Equal(ModConfig.DefaultMultiplier, config.GetConfiguredKegMultiplier(id)));
    }

    [Theory]
    [InlineData(10000, 1f, 10000)]
    [InlineData(10000, 2f, 5000)]
    [InlineData(10000, 0.25f, 40000)]
    [InlineData(120, 10f, 12)]
    [InlineData(1, 10f, 1)]
    public void ScaleMinutes_DividesByTheSpeed(int minutes, float multiplier, int expected)
    {
        Assert.Equal(expected, KegRules.ScaleMinutes(minutes, multiplier));
    }

    [Theory]
    [InlineData(5000, 1f, 2f, 2500)]
    [InlineData(2500, 2f, 1f, 5000)]
    [InlineData(2500, 2f, 4f, 1250)]
    [InlineData(1, 1f, 10f, 1)]
    public void RescaleMinutes_KeepsTheShareWhichIsLeft(int remaining, float oldSpeed, float newSpeed, int expected)
    {
        Assert.Equal(expected, KegRules.RescaleMinutes(remaining, oldSpeed, newSpeed));
    }

    [Fact]
    public void ParseSpeed_ReadsWhatFormatSpeedWrites()
    {
        Assert.Equal(2.25f, KegRules.ParseSpeed(KegRules.FormatSpeed(2.25f)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("fast")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("Infinity")]
    public void ParseSpeed_UsesTheBaseSpeedForAnythingUnusable(string? text)
    {
        Assert.Equal(1f, KegRules.ParseSpeed(text));
    }
}
