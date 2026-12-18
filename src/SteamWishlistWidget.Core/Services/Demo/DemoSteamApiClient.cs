using SteamWishlistWidget.Constants;
using SteamWishlistWidget.Models;
using SteamWishlistWidget.Services.Abstractions;

namespace SteamWishlistWidget.Services.Demo;

/// <summary>
/// Steam de mentira para o modo demonstração (--demo): lista fixa de jogos de exemplo, com preços fictícios.
/// Serve para capturas de tela e para testar a interface sem uma conta Steam.
/// </summary>
public sealed class DemoSteamApiClient : ISteamApiClient
{
    /// <summary>SteamID fictício (formato válido, não pertence a ninguém).</summary>
    public const string DemoSteamId = "76561190000000001";

    // Os metadados são locais e ilustrativos. Só as imagens vêm da CDN da Steam.
    private static readonly (GameDeal Deal, GameDetails Details)[] Games =
    [
        Game(1174180, "Red Dead Redemption 2", 7497, 29990, new GameDetails
        {
            Developer = "Rockstar Games",
            ReleaseDate = "5 dez. 2019",
            Description = "Arthur Morgan e sua gangue atravessam o oeste americano em busca de um último refúgio. Explore cidades e montanhas a cavalo e decida a quem permanecer leal.",
            Reviews = "93% de avaliações positivas",
            Tags = ["Mundo aberto", "Faroeste", "Aventura"],
            ControllerSupport = "Suporte parcial a controle",
            Features = ["Um jogador", "Cooperativo online", "51 conquistas Steam"],
            Languages = "Português do Brasil e mais 12 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows 10 (64 bits)\nProcessador: Core i5-2500K ou FX-6300\nMemória: 8 GB\nVídeo: GTX 770 ou Radeon R9 280\nEspaço livre: 150 GB",
            },
        },
            "header.jpg",
            "ss_66b553f4c209476d3e4ce25fa4714002cc914c4f.600x338.jpg",
            "ss_bac60bacbf5da8945103648c08d27d5e202444ca.600x338.jpg",
            "ss_668dafe477743f8b50b818d5bbfcec669e9ba93e.600x338.jpg"),
        Game(1091500, "Cyberpunk 2077", 5997, 19990, new GameDetails
        {
            Developer = "CD PROJEKT RED",
            ReleaseDate = "9 dez. 2020",
            Description = "Nas ruas de Night City, V busca uma saída para o enigma de um implante experimental. Escolha suas habilidades e o rumo da história.",
            Reviews = "86% de avaliações positivas",
            Tags = ["RPG", "Ficção científica", "Mundo aberto"],
            ControllerSupport = "Suporte total a controle",
            Features = ["Um jogador", "57 conquistas Steam", "Nuvem Steam"],
            Languages = "Português do Brasil e mais 18 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows 10 (64 bits)\nProcessador: Core i7-6700 ou Ryzen 5 1600\nMemória: 12 GB\nVídeo: GTX 1060 ou RX 580\nEspaço livre: 70 GB em SSD",
                ["macOS"] = "Sistema: macOS 26.4\nProcessador: Apple M1\nMemória: 16 GB\nEspaço livre: 80 GB",
            },
        },
            "e9047d8ec47ae3d94bb8b464fb0fc9e9972b4ac7/header.jpg",
            "ss_2f649b68d579bf87011487d29bc4ccbfdd97d34f.600x338.jpg",
            "900f9bda156599fcd235f08ffb64667f9baa1afe/ss_900f9bda156599fcd235f08ffb64667f9baa1afe.600x338.jpg",
            "f678ed77c2fe7060ac9c64e32e1472e3ec3ab7dc/ss_f678ed77c2fe7060ac9c64e32e1472e3ec3ab7dc.600x338.jpg"),
        Game(1145360, "Hades", 3699, 7399, new GameDetails
        {
            Developer = "Supergiant Games",
            ReleaseDate = "17 set. 2020",
            Description = "Lute para escapar do reino dos mortos. Cada tentativa rende novas combinações de poderes, armas e encontros com os deuses do Olimpo.",
            Reviews = "98% de avaliações positivas",
            Tags = ["Roguelike", "Ação", "Mitologia"],
            ControllerSupport = "Suporte total a controle",
            Features = ["Um jogador", "49 conquistas Steam", "Nuvem Steam"],
            Languages = "Português do Brasil e mais 10 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows 7 SP1\nProcessador: Dois núcleos a 2,4 GHz\nMemória: 4 GB\nVídeo: 1 GB de VRAM, DirectX 10\nEspaço livre: 15 GB",
                ["macOS"] = "Sistema: macOS 10.13.6\nProcessador: Dois núcleos a 2,4 GHz\nMemória: 4 GB\nVídeo: Intel HD 5000 com Metal\nEspaço livre: 15 GB",
            },
        },
            "header.jpg",
            "ss_c0fed447426b69981cf1721756acf75369801b31.600x338.jpg",
            "ss_fa48b583bfd1423561c6efdd6690b30acd85887c.600x338.jpg",
            "ss_68300459a8c3daacb2ec687adcdbf4442fcc4f47.600x338.jpg"),
        Game(413150, "Stardew Valley", 1999, 2499, new GameDetails
        {
            Developer = "ConcernedApe",
            ReleaseDate = "26 fev. 2016",
            Description = "Você herdou a antiga fazenda do seu avô. Plante, pesque e conheça os moradores do vale enquanto transforma o terreno abandonado em um novo lar.",
            Reviews = "98% de avaliações positivas",
            Tags = ["Simulador rural", "RPG", "Relaxante"],
            ControllerSupport = "Suporte total a controle",
            Features = ["Um jogador", "Cooperativo online, em rede local ou tela dividida", "49 conquistas Steam", "Nuvem Steam", "Remote Play Together"],
            Languages = "Português do Brasil e mais 11 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows Vista\nProcessador: 2 GHz\nMemória: 2 GB\nVídeo: 256 MB, Shader Model 3.0\nEspaço livre: 500 MB",
                ["macOS"] = "Sistema: OS X 10.10\nProcessador: 2 GHz\nMemória: 2 GB\nVídeo: 256 MB, OpenGL 2\nEspaço livre: 500 MB",
                ["Linux"] = "Sistema: Ubuntu 12.04 LTS\nProcessador: 2 GHz\nMemória: 2 GB\nVídeo: 256 MB, OpenGL 2\nEspaço livre: 500 MB",
            },
        },
            "header.jpg",
            "ss_b887651a93b0525739049eb4194f633de2df75be.600x338.jpg",
            "ss_9ac899fe2cda15d48b0549bba77ef8c4a090a71c.600x338.jpg",
            "ss_4fa0866709ede3753fdf2745349b528d5e8c4054.600x338.jpg"),
        Game(105600, "Terraria", 1999, null, new GameDetails
        {
            Developer = "Re-Logic",
            ReleaseDate = "16 mai. 2011",
            Description = "Construa abrigos, encontre tesouros e explore cavernas em um mundo que muda a cada nova aventura.",
            Reviews = "97% de avaliações positivas",
            Tags = ["Construção", "Exploração", "Sandbox"],
            ControllerSupport = "Suporte total a controle",
            Features = ["Um jogador", "Cooperativo online", "137 conquistas Steam", "Nuvem Steam", "Oficina Steam"],
            Languages = "Português do Brasil e mais 11 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows XP\nProcessador: 2 GHz\nMemória: 2,5 GB\nVídeo: 128 MB, Shader Model 2.0\nEspaço livre: 200 MB",
                ["macOS"] = "Sistema: OS X 10.9.5\nProcessador: 2 GHz\nMemória: 2,5 GB\nVídeo: 128 MB, OpenGL 3\nEspaço livre: 200 MB",
                ["Linux"] = "Sistema: Ubuntu 14.04 LTS\nProcessador: 2 GHz\nMemória: 2,5 GB\nVídeo: 128 MB, OpenGL 3\nEspaço livre: 200 MB",
            },
        },
            "header.jpg",
            "ss_8c03886f214d2108cafca13845533eaa3d87d83f.600x338.jpg",
            "ss_ae168a00ab08104ba266dc30232654d4b3c919e5.600x338.jpg",
            "ss_9edd98caaf9357c2f40758f354475a56e356e8b0.600x338.jpg"),
        Game(367520, "Hollow Knight", 2799, null, new GameDetails
        {
            Developer = "Team Cherry",
            ReleaseDate = "24 fev. 2017",
            Description = "Explore o reino subterrâneo de Hallownest. Descubra rotas escondidas, faça aliados e desvende os segredos de uma civilização esquecida.",
            Reviews = "97% de avaliações positivas",
            Tags = ["Metroidvania", "Plataforma", "Exploração"],
            ControllerSupport = "Suporte total a controle",
            Features = ["Um jogador", "63 conquistas Steam", "Nuvem Steam"],
            Languages = "Português do Brasil e mais 10 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows 10 21H1\nProcessador: Core i3-3240 ou FX-4300\nMemória: 4 GB\nVídeo: GTX 560 Ti ou HD 7750\nEspaço livre: 9 GB",
                ["macOS"] = "Sistema: macOS Big Sur 11\nProcessador: Core i3\nMemória: 4 GB\nVídeo: GPU compatível com Metal\nEspaço livre: 9 GB",
                ["Linux"] = "Sistema: Ubuntu 22.04\nProcessador: Core i3-3240 ou FX-4300\nMemória: 4 GB\nVídeo: GTX 560 Ti ou HD 7750\nEspaço livre: 9 GB",
            },
        },
            "3c3489495136b26b34f8a9543c7f5645b99d388c/header.jpg",
            "ss_5384f9f8b96a0b9934b2bc35a4058376211636d2.600x338.jpg",
            "ss_d5b6edd94e77ba6db31c44d8a3c09d807ab27751.600x338.jpg",
            "ss_a81e4231cc8d55f58b51a4a938898af46503cae5.600x338.jpg"),
        Game(646570, "Slay the Spire", 4699, null, new GameDetails
        {
            Developer = "Mega Crit",
            ReleaseDate = "23 jan. 2019",
            Description = "Escolha um personagem e monte um baralho durante a subida da torre. Cada carta e relíquia pode mudar a estratégia da próxima batalha.",
            Reviews = "96% de avaliações positivas",
            Tags = ["Cartas", "Estratégia", "Roguelike"],
            ControllerSupport = "Suporte total a controle",
            Features = ["Um jogador", "46 conquistas Steam", "Nuvem Steam", "Oficina Steam"],
            Languages = "Português do Brasil e mais 16 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows XP\nProcessador: 2 GHz\nMemória: 2 GB\nVídeo: 1 GB de VRAM, OpenGL 3\nEspaço livre: 1 GB",
                ["macOS"] = "Sistema: OS X 10.14\nProcessador: 2 GHz\nMemória: 2 GB\nVídeo: 1 GB de VRAM, OpenGL 3\nEspaço livre: 1 GB",
                ["Linux"] = "Sistema: Ubuntu 14.04 LTS\nProcessador: 2 GHz\nMemória: 2 GB\nVídeo: 1 GB de VRAM, OpenGL 3\nEspaço livre: 1 GB",
            },
        },
            "header.jpg",
            "ss_c171816f7ecd35b5b46d2fa27532f4c5b8ca3cc5.600x338.jpg",
            "ss_01aa3e7759e457bfbf2422f31c325d7b3ba8a6eb.600x338.jpg",
            "ss_b757436d08ba08292796bfed9c60e7cc99d5f2c3.600x338.jpg"),
        Game(292030, "The Witcher 3: Wild Hunt", 12999, null, new GameDetails
        {
            Developer = "CD PROJEKT RED",
            ReleaseDate = "18 mai. 2015",
            Description = "Siga as pistas deixadas por Ciri enquanto Geralt viaja por aldeias, florestas e ilhas. Cada contrato traz novas escolhas.",
            Reviews = "95% de avaliações positivas",
            Tags = ["RPG", "Fantasia", "Mundo aberto"],
            ControllerSupport = "Suporte parcial a controle",
            Features = ["Um jogador", "78 conquistas Steam", "Nuvem Steam", "Oficina Steam"],
            Languages = "Português do Brasil e mais 17 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows 11 (64 bits)\nProcessador: Core i5-8400 ou Ryzen 5 2600\nMemória: 12 GB\nVídeo: GTX 1660 ou RX 5500 XT\nEspaço livre: 60 GB em SSD",
            },
        },
            "4b5b1ba5061b8a992cc69ac58b4245434edb4296/header.jpg",
            "f7f564ecedd09b3e503b071a637aeefdedbeedd8/ss_f7f564ecedd09b3e503b071a637aeefdedbeedd8.600x338.jpg",
            "0a38e4d0d57f15934772dbe09b322d08132d5518/ss_0a38e4d0d57f15934772dbe09b322d08132d5518.600x338.jpg",
            "19c03c2b997d3a393fc629fd42f55ddb4a3d8dd0/ss_19c03c2b997d3a393fc629fd42f55ddb4a3d8dd0.600x338.jpg"),
        Game(1086940, "Baldur's Gate 3", 19999, null, new GameDetails
        {
            Developer = "Larian Studios",
            ReleaseDate = "3 ago. 2023",
            Description = "Reúna seu grupo e explore os Reinos Esquecidos. Resolva conflitos com estratégia, criatividade ou uma boa jogada de dados.",
            Reviews = "96% de avaliações positivas",
            Tags = ["RPG", "Turnos", "Fantasia"],
            ControllerSupport = "Suporte total a controle",
            Features = ["Um jogador", "Cooperativo online", "54 conquistas Steam", "Nuvem Steam", "Remote Play Together"],
            Languages = "Português do Brasil e mais 14 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows 10 (64 bits)\nProcessador: Core i5-4690 ou FX-8350\nMemória: 8 GB\nVídeo: GTX 970 ou RX 480\nEspaço livre: 150 GB em SSD",
                ["macOS"] = "Sistema: macOS 14.7.1\nProcessador: Apple M1\nMemória: 8 GB\nVídeo: Apple M1\nEspaço livre: 150 GB em SSD",
            },
        },
            "48a2fcbda8565bb45025e98fd8ebde8a7203f6a0/header.jpg",
            "ss_c73bc54415178c07fef85f54ee26621728c77504.600x338.jpg",
            "ss_73d93bea842b93914d966622104dcb8c0f42972b.600x338.jpg",
            "ss_cf936d31061b58e98e0c646aee00e6030c410cda.600x338.jpg"),
        Game(1245620, "ELDEN RING", 22990, null, new GameDetails
        {
            Developer = "FromSoftware, Inc.",
            ReleaseDate = "24 fev. 2022",
            Description = "Percorra as Terras Intermédias em busca dos fragmentos do Anel Prístino. Combine armas e magia para criar seu próprio estilo de combate.",
            Reviews = "94% de avaliações positivas",
            Tags = ["RPG de ação", "Fantasia", "Mundo aberto"],
            ControllerSupport = "Suporte total a controle",
            Features = ["Um jogador", "Cooperativo online", "42 conquistas Steam", "Nuvem Steam"],
            Languages = "Português do Brasil e mais 14 idiomas",
            Requirements = new Dictionary<string, string>
            {
                ["Windows"] = "Sistema: Windows 10\nProcessador: Core i5-8400 ou Ryzen 3 3300X\nMemória: 12 GB\nVídeo: GTX 1060 ou RX 580\nEspaço livre: 60 GB",
            },
        },
            "header.jpg",
            "ss_943bf6fe62352757d9070c1d33e50b92fe8539f1.600x338.jpg",
            "ss_dcdac9e4b26ac0ee5248bfd2967d764fd00cdb42.600x338.jpg",
            "ss_3c41384a24d86dddd58a8f61db77f9dc0bfda8b5.600x338.jpg"),
    ];

    public Task<string> ResolveSteamIdAsync(string input, CancellationToken ct = default) =>
        Task.FromResult(DemoSteamId);

    public async Task<List<GameDeal>> GetWishlistDealsAsync(AppSettings settings, CancellationToken ct = default)
    {
        // Pequena espera para a mensagem de carregamento aparecer como no uso real.
        await Task.Delay(300, ct);
        return WishlistSorter.Sort(Games.Select(game => game.Deal), settings.OnlyDiscounted, settings.MaxPriceCents);
    }

    public async Task<GameDetails> GetGameDetailsAsync(int appId, string language, string countryCode, CancellationToken ct = default)
    {
        await Task.Delay(200, ct);
        return Games.Single(game => game.Deal.AppId == appId).Details;
    }

    private static (GameDeal Deal, GameDetails Details) Game(
        int appId, string name, long finalCents, long? originalCents, GameDetails details, params string[] files)
    {
        var assets = $"{SteamEndpoints.AssetBase}steam/apps/{appId}/";
        var discount = originalCents is long original ? (int)Math.Round(100 - finalCents * 100.0 / original) : 0;
        var deal = new GameDeal(
            appId,
            name,
            FormatBrl(finalCents),
            originalCents is long o ? FormatBrl(o) : null,
            discount,
            finalCents,
            assets + "capsule_231x87.jpg");

        return (deal, details with
        {
            Platforms = string.Join(" · ", details.Requirements.Keys),
            Images = files.Select(file => assets + file).ToArray(),
            FinalCents = deal.FinalCents,
            DiscountPct = deal.DiscountPct,
            Savings = originalCents is long previous ? FormatBrl(previous - finalCents) : null,
            DiscountEndsAt = deal.IsDiscounted ? DateTimeOffset.UtcNow.AddDays(3) : null,
        });
    }

    private static string FormatBrl(long cents) => $"R${cents / 100},{cents % 100:00}";
}
