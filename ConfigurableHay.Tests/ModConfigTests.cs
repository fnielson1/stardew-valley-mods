using Xunit;

namespace ConfigurableHay.Tests;

public class ModConfigTests
{
    [Theory]
    [InlineData("47", 0.5)]
    [InlineData("53", 0.75)]
    [InlineData("66", 1.0)]
    public void Default_MatchesTheBaseGamesScytheChances(string itemId, double expected)
    {
        Assert.Equal(expected, new ModConfig().GetScytheChance(itemId, -1));
    }

    [Fact]
    public void Default_MatchesTheBaseGamesAmountsAndWheat()
    {
        ModConfig config = new();

        Assert.Equal(1, config.GetGrassHay(1));
        Assert.Equal(2, config.GetGrassHay(2));
        Assert.Equal(0.4, config.GetJunimoWheatChance());
        Assert.Equal(1, config.GetJunimoWheatAmount());
    }

    [Fact]
    public void GetScytheChance_UsesEachScythesOwnSetting()
    {
        ModConfig config = new() { BasicScytheHayChance = 10, GoldenScytheHayChance = 20, IridiumScytheHayChance = 30 };

        Assert.Equal(0.1, config.GetScytheChance("47", 0.5));
        Assert.Equal(0.2, config.GetScytheChance("53", 0.75));
        Assert.Equal(0.3, config.GetScytheChance("66", 1));
    }

    [Theory]
    [InlineData("SomeMod.Scythe")]
    [InlineData(null)]
    public void GetScytheChance_KeepsTheBaseGamesChanceForOtherScythes(string? itemId)
    {
        ModConfig config = new() { BasicScytheHayChance = 100 };

        Assert.Equal(0.5, config.GetScytheChance(itemId, 0.5));
    }

    [Theory]
    [InlineData(-5, 0.0)]
    [InlineData(500, 1.0)]
    public void Chances_StayInRange(int configured, double expected)
    {
        ModConfig config = new() { JunimoWheatHayChance = configured, BasicScytheHayChance = configured };

        Assert.Equal(expected, config.GetJunimoWheatChance());
        Assert.Equal(expected, config.GetScytheChance("47", 0.5));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(500, ModConfig.MaxHay)]
    public void Amounts_StayInRange(int configured, int expected)
    {
        ModConfig config = new() { HayPerCut = configured, BlueGrassHayPerCut = configured, JunimoWheatHayAmount = configured };

        Assert.Equal(expected, config.GetGrassHay(1));
        Assert.Equal(expected, config.GetGrassHay(2));
        Assert.Equal(expected, config.GetJunimoWheatAmount());
    }

    [Fact]
    public void Reset_RestoresEveryDefault()
    {
        ModConfig config = new()
        {
            BasicScytheHayChance = 1,
            GoldenScytheHayChance = 1,
            IridiumScytheHayChance = 1,
            HayPerCut = 9,
            BlueGrassHayPerCut = 9,
            JunimoWheatHayChance = 1,
            JunimoWheatHayAmount = 9
        };

        config.Reset();

        foreach (var property in typeof(ModConfig).GetProperties())
            Assert.Equal(property.GetValue(new ModConfig()), property.GetValue(config));
    }
}
