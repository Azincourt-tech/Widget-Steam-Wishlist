using SteamWishlistWidget.Models;
using SteamWishlistWidget.Tests.Fakes;
using SteamWishlistWidget.ViewModels;

namespace SteamWishlistWidget.Tests.ViewModels;

public class GameDetailsViewModelTests
{
    private readonly FakeSteamApiClient _steam = new();
    private readonly FakeStoreLauncher _launcher = new();

    private GameDetailsViewModel Create() =>
        new(new GameDeal(42, "Jogo", "R$ 10", "R$ 20", 50, 1000, "capa"), "english", "US", _steam, _launcher);

    [Fact]
    public async Task Gallery_WrapsAndKeepsTheSelectedGame()
    {
        (int, string, string)? query = null;
        _steam.Details = (id, language, country, _) =>
        {
            query = (id, language, country);
            return Task.FromResult(new GameDetails { Images = ["header", "foto 1", "foto 2"] });
        };
        var vm = Create();
        Assert.Null(query);
        await vm.LoadCommand.ExecuteAsync(null);

        Assert.Equal((42, "english", "US"), query);
        Assert.Equal("header", vm.CurrentImage);
        vm.PreviousImageCommand.Execute(null);
        Assert.Equal("foto 2", vm.CurrentImage);
        vm.NextImageCommand.Execute(null);
        Assert.Equal("header", vm.CurrentImage);
        vm.SelectedImageIndex = 1;
        Assert.Equal("foto 1", vm.CurrentImage);
        vm.OpenStoreCommand.Execute(null);
        Assert.Equal([42], _launcher.Opened);
    }

    [Fact]
    public async Task Failure_KeepsStoreAndCoverAvailable_AndAllowsRetry()
    {
        var vm = Create();
        _steam.Details = (_, _, _, _) => throw new TimeoutException();
        await vm.LoadCommand.ExecuteAsync(null);
        Assert.True(vm.HasError);
        Assert.False(vm.IsLoading);
        vm.OpenStoreCommand.Execute(null);
        Assert.Equal([42], _launcher.Opened);

        _steam.Details = (_, _, _, _) => Task.FromResult(new GameDetails { Developer = "Estúdio" });
        await vm.LoadCommand.ExecuteAsync(null);
        Assert.False(vm.HasError);
        Assert.Equal("Estúdio", vm.Byline);
        Assert.False(vm.HasGallery);
        Assert.Equal("capa", vm.CurrentImage);
        Assert.False(vm.HasOfferNote);
    }

    [Fact]
    public async Task PartialResponse_KeepsAvailableContentAndAllowsImmediateRetry()
    {
        var vm = Create();
        var partial = new GameDetails { IsPartial = true, Description = "Aventura" };
        _steam.Details = (_, _, _, _) => Task.FromResult(partial);
        await vm.LoadCommand.ExecuteAsync(null);
        Assert.Same(partial, vm.Details);
        Assert.True(vm.HasError);
        Assert.True(vm.LoadCommand.CanExecute(null));

        _steam.Details = (_, _, _, _) => Task.FromResult(partial with { IsPartial = false, Languages = "Português" });
        await vm.LoadCommand.ExecuteAsync(null);
        Assert.False(vm.HasError);
        Assert.Equal("Português", vm.Details?.Languages);
    }

    [Fact]
    public async Task ClosingWindow_DiscardsLateResultWithoutShowingAnError()
    {
        var pending = new TaskCompletionSource<GameDetails>();
        _steam.Details = (_, _, _, _) => pending.Task;
        var vm = Create();
        var load = vm.LoadCommand.ExecuteAsync(null);
        Assert.True(vm.IsLoading);
        vm.LoadCommand.Cancel();
        pending.SetResult(new GameDetails { Description = "Resultado atrasado" });
        await load;
        Assert.False(vm.HasError);
        Assert.False(vm.IsLoading);
        Assert.False(vm.HasDetails);
    }

    [Theory]
    [InlineData(1000, 1, true)]
    [InlineData(2000, 1, false)]
    [InlineData(1000, -1, false)]
    public async Task Offer_OnlyShowsSavingsForCurrentDeal(int price, int days, bool valid)
    {
        var vm = Create();
        _steam.Details = (_, _, _, _) => Task.FromResult(new GameDetails
        {
            Savings = "R$ 10", DiscountEndsAt = DateTimeOffset.UtcNow.AddDays(days),
            FinalCents = price, DiscountPct = 50,
        });
        await vm.LoadCommand.ExecuteAsync(null);
        Assert.Equal(valid, vm.OfferNote.Contains("R$ 10"));
        Assert.Equal(valid, vm.OfferNote.Contains("Até"));
    }
}
