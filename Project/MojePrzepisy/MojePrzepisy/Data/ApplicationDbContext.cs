using Microsoft.EntityFrameworkCore;
using MojePrzepisy.Models;

namespace MojePrzepisy.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Śniadanie" },
                new Category { Id = 2, Name = "Obiad" },
                new Category { Id = 3, Name = "Kolacja" }
            );

        
            modelBuilder.Entity<Recipe>().HasData(
                new Recipe
                {
                    Id = 1,
                    Name = "Jajecznica ze szczypiorkiem",
                    CategoryId = 1, 
                    Ingredients = "3 jajka, 1 łyżka masła, 2 łyżki posiekanego szczypiorku, sól i pieprz do smaku",
                    Instructions = "1. Rozgrzej masło na patelni na średnim ogniu. 2. W misce roztrzep jajka, dodaj sól i pieprz. 3. Wlej jajka na patelnię и smaż...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 2,
                    Name = "Spaghetti Carbonara",
                    CategoryId = 2, 
                    Ingredients = "200g spaghetti, 100g pancetty, 2 jajka, 50g parmezanu...",
                    Instructions = "1. Ugotuj spaghetti według instrukcji...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 3,
                    Name = "Sałatka Cezar",
                    CategoryId = 3, 
                    Ingredients = "1 główka sałaty rzymskiej, 150g kurczaka...",
                    Instructions = "1. Ugrilluj kurczaka...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 4,
                    Name = "Pancakes",
                    CategoryId = 1, 
                    Ingredients = "1 szklanka mąki, 1 szklanka mleka...",
                    Instructions = "1. W misce wymieszaj...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 5,
                    Name = "Gulasz wołowy",
                    CategoryId = 2, 
                    Ingredients = "500g wołowiny, 2 cebule...",
                    Instructions = "1. Pokrój wołowinę...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 6,
                    Name = "Zupa pomidorowa",
                    CategoryId = 2,
                    Ingredients = "500g pomidorów...",
                    Instructions = "1. Pokrój cebulę...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 7,
                    Name = "Sałatka grecka",
                    CategoryId = 3, 
                    Ingredients = "1 ogórek, 2 pomidory...",
                    Instructions = "1. Pokrój ogórek...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 8,
                    Name = "Omlet z warzywami",
                    CategoryId = 1, 
                    Ingredients = "3 jajka, 1/2 papryki...",
                    Instructions = "1. Pokrój paprykę...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 9,
                    Name = "Krem z dyni",
                    CategoryId = 2, 
                    Ingredients = "500g dyni...",
                    Instructions = "1. Pokrój cebulę...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 10,
                    Name = "Sałatka z tuńczykiem",
                    CategoryId = 3, 
                    Ingredients = "1 puszka tuńczyka...",
                    Instructions = "1. Odsącz tuńczyka...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 11,
                    Name = "Naleśniki z dżemem",
                    CategoryId = 1, 
                    Ingredients = "1 szklanka mąki, 1 szklanka mleka...",
                    Instructions = "1. W misce wymieszaj...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 12,
                    Name = "Gulasz z indyka",
                    CategoryId = 2,
                    Ingredients = "500g mięsa z indyka...",
                    Instructions = "1. Pokrój mięso...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 13,
                    Name = "Zupa ogórkowa",
                    CategoryId = 2,
                    Ingredients = "500g ogórków kiszonych...",
                    Instructions = "1. Pokrój cebulę...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 14,
                    Name = "Sałatka z kurczakiem",
                    CategoryId = 3, 
                    Ingredients = "150g kurczaka...",
                    Instructions = "1. Ugrilluj kurczaka...",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 15,
                    Name = "Pasta z awokado",
                    CategoryId = 3, 
                    Ingredients = "1 dojrzałe awokado...",
                    Instructions = "1. Przekrój awokado...",
                    IsUserAdded = false,
                    IsFavorite = false
                }
            );
        }
    }
}