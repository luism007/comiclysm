using Comiclysm.Api.Models;
using Comiclysm.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Comiclysm.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync (ComiclysmDbContext context)
    {
        if (await context.Stores.AnyAsync())
        {
            return;
        }

        // Creating Stores
        var comiclysmStore = new Store
        {
            Name = "Comiclysm",
            Slug = "comiclysm",
            Description = "Your friendly neighborhood comic book shop!"
        };

        var heroComics = new Store
        {
            Name = "Hero Comics",
            Slug = "hero-comics",
            Description = "Comics and collectibles."
        };

        var kryptonCollective = new Store
        {
            Name = "Krypton Collective",
            Slug = "krypton-collective",
            Description = "Find what you want, in a galaxy not so far away!"
        };

        var empireComics = new Store
        {
            Name = "Empire Comics",
            Slug = "empire-comics",
            Description = "We got the droids youre looking for ;) ."
        };

        context.Stores.AddRange(
            comiclysmStore,
            heroComics,
            kryptonCollective,
            empireComics
        );


        // Creating Comic Series

        var absoluteBatman = new ComicSeries
        {
            Title = "Absolute Batman",
            Publisher = "DC Comics"
        };

        var infernalHulk = new ComicSeries
        {
            Title = "Infernal Hulk",
            Publisher = "Marvel Comics"
        };

        var actionComics = new ComicSeries
        {
            Title = "Action Comics",
            Publisher = "DC Comics"
        };

        context.ComicSeries.AddRange(
            absoluteBatman,
            infernalHulk,
            actionComics
            );

        // Creating Comic Issues
        var absoluteBatmanIssue = new ComicIssue
        {
            ComicSeries = absoluteBatman,
            IssueNumber = 1
        };
        var infernalHulkIssue = new ComicIssue
        {
            ComicSeries = infernalHulk,
            IssueNumber = 1
        };
        var actionComicsIssue = new ComicIssue
        {
            ComicSeries = actionComics,
            IssueNumber = 1104
        };

        context.ComicIssues.AddRange(
            absoluteBatmanIssue,
            infernalHulkIssue,
            actionComicsIssue
        );


        // Creating Products
        var absoluteBatmanSingleIssue = new Product
        {
            Name = "Absolute Batman #1",
            Type = ProductType.SingleIssue,
            RetailPrice = 4.99m,
            PublicationDetails = new PublicationDetails
            {
                Publisher = "DC Comics",
                Writer = "Scott Snyder",
                Artist = "Nick Dragotta",
                ComicIssue = absoluteBatmanIssue,
                VariantName = "Cover A"
            }
        };

        var absoluteBatmanSingleIssueVariantB = new Product
        {
            Name = "Absolute Batman #1 Variant B",
            Type = ProductType.SingleIssue,
            RetailPrice = 4.99m,
            PublicationDetails = new PublicationDetails
            {
                Publisher = "DC Comics",
                Writer = "Scott Snyder",
                Artist = "Nick Dragotta",
                ComicIssue = absoluteBatmanIssue,
                VariantName = "Variant B"
            }
        };

        var actionComicsSingleIssue = new Product
        {
            Name = "Action Comics #1104",
            Type = ProductType.SingleIssue,
            RetailPrice = 4.99m,
            PublicationDetails = new PublicationDetails
            {
                Publisher = "DC Comics",
                Writer = "Mark Waid",
                Artist = "Patricio Delpeche",
                ComicIssue = actionComicsIssue,
                VariantName = "Cover A"
            }
        };

        var infernalHulkSingleIssue = new Product
        {
            Name = "Infernal Hulk #1",
            Type = ProductType.SingleIssue,
            RetailPrice = 4.99m,
            PublicationDetails = new PublicationDetails
            {
                Publisher = "Marvel Comics",
                Writer = "Phillip Kennedy Johnson",
                ComicIssue = infernalHulkIssue
            }
        };

        var supermanWarWorld = new Product
        {
            Name = "Superman: The Warworld Saga",
            Type = ProductType.DeluxeEdition,
            RetailPrice = 49.99m,
            PublicationDetails = new PublicationDetails
            {
                Publisher = "DC Comics",
                Writer = "Phillip Kennedy Johnson",
                Artist = "Riccardo Federici"
            }
        };

        var wolverinOmnibus = new Product
        {
            Name = "Wolverine: Sabretooth War Omnibus",
            Type = ProductType.Omnibus,
            RetailPrice = 125.00m,
            PublicationDetails = new PublicationDetails
            {
                Publisher = "Marvel Comics",
                Writer = "Benjamin Percy",
                Artist = "Cory Smith"
            }
        };

        var marvelLegendsWolverine = new Product
        {
            Name = "Marvel Legends Wolverine",
            Type = ProductType.ActionFigure,
            RetailPrice = 24.99m
        };

        var comicBag = new Product
        {
            Name = "Comic Bag",
            Type = ProductType.Supplies,
            RetailPrice = 0.25m
        };

        var comicBoard = new Product
        {
            Name = "Comic Board",
            Type = ProductType.Supplies,
            RetailPrice = 0.75m
        };


        context.Products.AddRange(
            absoluteBatmanSingleIssue,
            absoluteBatmanSingleIssueVariantB,
            actionComicsSingleIssue,
            infernalHulkSingleIssue,
            supermanWarWorld,
            wolverinOmnibus,
            marvelLegendsWolverine,
            comicBag,
            comicBoard
        );

        // Comiclysm Inventory
        context.InventoryItems.AddRange(
            CreateInventory(comiclysmStore, absoluteBatmanSingleIssue, 20, 4.99m),
            CreateInventory(comiclysmStore, absoluteBatmanSingleIssueVariantB, 12, 4.99m),
            CreateInventory(comiclysmStore, infernalHulkSingleIssue, 20, 4.99m),
            CreateInventory(comiclysmStore, actionComicsSingleIssue, 20, 4.99m),
            CreateInventory(comiclysmStore, supermanWarWorld, 5, 49.99m),
            CreateInventory(comiclysmStore, wolverinOmnibus, 2, 124.99m),
            CreateInventory(comiclysmStore, marvelLegendsWolverine, 8, 24.99m),
            CreateInventory(comiclysmStore, comicBag, 20, .25m),
            CreateInventory(comiclysmStore, comicBoard, 20, .75m)
        );

        // Hero Comics Inventory
        context.InventoryItems.AddRange(
            CreateInventory(heroComics, absoluteBatmanSingleIssue, 10, 4.99m),
            CreateInventory(heroComics, absoluteBatmanSingleIssueVariantB, 2, 4.99m),
            CreateInventory(heroComics, infernalHulkSingleIssue, 12, 4.99m),
            CreateInventory(heroComics, actionComicsSingleIssue, 5, 4.99m),
            CreateInventory(heroComics, supermanWarWorld, 1, 55.99m),
            CreateInventory(heroComics, wolverinOmnibus, 5, 124.99m),
            CreateInventory(heroComics, marvelLegendsWolverine, 3, 27.99m),
            CreateInventory(heroComics, comicBag, 20, .25m),
            CreateInventory(heroComics, comicBoard, 20, .75m)
        );

        // Krypton Collective Inventory
        context.InventoryItems.AddRange(
            CreateInventory(kryptonCollective, absoluteBatmanSingleIssue, 10, 4.99m),
            CreateInventory(kryptonCollective, absoluteBatmanSingleIssueVariantB, 6, 4.99m),
            CreateInventory(kryptonCollective, infernalHulkSingleIssue, 22, 4.99m),
            CreateInventory(kryptonCollective, actionComicsSingleIssue, 20, 4.99m),
            CreateInventory(kryptonCollective, supermanWarWorld, 5, 49.99m),
            CreateInventory(kryptonCollective, wolverinOmnibus, 2, 124.99m),
            CreateInventory(kryptonCollective, marvelLegendsWolverine, 4, 25.99m),
            CreateInventory(kryptonCollective, comicBag, 20, .25m),
            CreateInventory(kryptonCollective, comicBoard, 20, .75m)
        );
        // Empire Comics Inventory
        context.InventoryItems.AddRange(
            CreateInventory(empireComics, absoluteBatmanSingleIssue, 10, 4.99m),
            CreateInventory(empireComics, absoluteBatmanSingleIssueVariantB, 6, 4.99m),
            CreateInventory(empireComics, infernalHulkSingleIssue, 22, 4.99m),
            CreateInventory(empireComics, actionComicsSingleIssue, 20, 4.99m),
            CreateInventory(empireComics, supermanWarWorld, 5, 49.99m),
            CreateInventory(empireComics, wolverinOmnibus, 2, 124.99m),
            CreateInventory(empireComics, marvelLegendsWolverine, 4, 25.99m),
            CreateInventory(empireComics, comicBag, 20, .25m),
            CreateInventory(empireComics, comicBoard, 20, .75m)
        );

        await context.SaveChangesAsync();
    }

    private static InventoryItem CreateInventory (
        Store store,
        Product product,
        int quantity,
        decimal salePrice
    )
    {
        return new InventoryItem
        {
            Store = store,
            Product = product,
            QuantityOnHand = quantity,
            QuantityReserved = 0,
            SalePrice = salePrice,
            ReorderThreshold = 3
        };
    }
}