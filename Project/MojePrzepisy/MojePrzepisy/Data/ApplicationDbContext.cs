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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Recipe>().HasData(
                new Recipe
                {
                    Id = 1,
                    Name = "Jajecznica ze szczypiorkiem",
                    Category = "Śniadanie",
                    Ingredients = "3 jajka, 1 łyżka masła, 2 łyżki posiekanego szczypiorku, sól i pieprz do smaku",
                    Instructions = "1. Rozgrzej masło na patelni na średnim ogniu. 2. W misce roztrzep jajka, dodaj sól i pieprz. 3. Wlej jajka na patelnię i smaż, mieszając delikatnie, aż będą miękkie i kremowe. 4. Posyp posiekanym szczypiorkiem przed podaniem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 2,
                    Name = "Spaghetti Carbonara",
                    Category = "Obiad",
                    Ingredients = "200g spaghetti, 100g pancetty, 2 jajka, 50g parmezanu, sól i pieprz do smaku",
                    Instructions = "1. Ugotuj spaghetti według instrukcji na opakowaniu. 2. Na patelni podsmaż pancettę, aż będzie chrupiąca. 3. W misce roztrzep jajka z parmezanem, solą i pieprzem. 4. Odcedź spaghetti i dodaj je do patelni z pancettą, a następnie wlej mieszankę jajeczną. Mieszaj szybko, aż sos zgęstnieje i pokryje makaron.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 3,
                    Name = "Sałatka Cezar",
                    Category = "Kolacja",
                    Ingredients = "1 główka sałaty rzymskiej, 150g kurczaka, 50g parmezanu, 100g grzanek, sos Cezar",
                    Instructions = "1. Ugrilluj kurczaka i pokrój go na kawałki. 2. Umyj i porwij sałatę rzymską. 3. W dużej misce wymieszaj sałatę, kurczaka, parmezan i grzanki. 4. Polej sosem Cezar i dokładnie wymieszaj przed podaniem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 4,
                    Name = "Pancakes",
                    Category = "Śniadanie",
                    Ingredients = "1 szklanka mąki, 1 szklanka mleka, 1 jajko, 2 łyżki cukru, 1 łyżeczka proszku do pieczenia, szczypta soli",
                    Instructions = "1. W misce wymieszaj mąkę, cukier, proszek do pieczenia i sól. 2. W osobnej misce roztrzep jajko z mlekiem. 3. Połącz mokre składniki z suchymi i mieszaj, aż powstanie gładkie ciasto. 4. Rozgrzej patelnię i smaż pancakes na złoty kolor z obu stron.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 5,
                    Name = "Gulasz wołowy",
                    Category = "Obiad",
                    Ingredients = "500g wołowiny, 2 cebule, 2 ząbki czosnku, 2 marchewki, 1 papryka, 400ml bulionu, sól i pieprz do smaku",
                    Instructions = "1. Pokrój wołowinę na kawałki i obsmaż na patelni. 2. Dodaj pokrojoną cebulę i czosnek, smaż aż będą miękkie. 3. Dodaj pokrojone marchewki i paprykę, smaż przez kilka minut. 4. Wlej bulion, dopraw solą i pieprzem, a następnie gotuj na małym ogniu przez około 1-1.5 godziny, aż mięso będzie miękkie.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 6,
                    Name = "Zupa pomidorowa",
                    Category = "Obiad",
                    Ingredients = "500g pomidorów, 1 cebula, 2 ząbki czosnku, 500ml bulionu, sól i pieprz do smaku",
                    Instructions = "1. Pokrój cebulę i czosnek, a następnie podsmaż je w garnku. 2. Dodaj pokrojone pomidory i smaż przez kilka minut. 3. Wlej bulion, dopraw solą i pieprzem, a następnie gotuj na małym ogniu przez około 20-30 minut. 4. Zblenduj zupę na gładką konsystencję przed podaniem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 7,
                    Name = "Sałatka grecka",
                    Category = "Kolacja",
                    Ingredients = "1 ogórek, 2 pomidory, 1 czerwona cebula, 100g sera feta, 50g oliwek, oliwa z oliwek, sól i pieprz do smaku",
                    Instructions = "1. Pokrój ogórek, pomidory i cebulę. 2. W misce wymieszaj warzywa z pokrojoną fetą i oliwkami. 3. Skrop sałatkę oliwą z oliwek i dopraw solą oraz pieprzem przed podaniem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 8,
                    Name = "Omlet z warzywami",
                    Category = "Śniadanie",
                    Ingredients = "3 jajka, 1/2 papryki, 1/2 cebuli, 1/2 cukinii, sól i pieprz do smaku",
                    Instructions = "1. Pokrój paprykę, cebulę i cukinię. 2. Na patelni podsmaż warzywa, aż będą miękkie. 3. W misce roztrzep jajka z solą i pieprzem, a następnie wlej je na patelnię z warzywami. 4. Smaż na średnim ogniu, aż omlet będzie gotowy.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 9,
                    Name = "Krem z dyni",
                    Category = "Obiad",
                    Ingredients = "500g dyni, 1 cebula, 2 ząbki czosnku, 500ml bulionu, sól i pieprz do smaku",
                    Instructions = "1. Pokrój cebulę i czosnek, a następnie podsmaż je w garnku. 2. Dodaj pokrojoną dynię i smaż przez kilka minut. 3. Wlej bulion, dopraw solą i pieprzem, a następnie gotuj na małym ogniu przez około 20-30 minut. 4. Zblenduj zupę na gładką konsystencję przed podaniem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 10,
                    Name = "Sałatka z tuńczykiem",
                    Category = "Kolacja",
                    Ingredients = "1 puszka tuńczyka, 1 ogórek, 1 pomidor, 1/2 cebuli, oliwa z oliwek, sól i pieprz do smaku",
                    Instructions = "1. Odsącz tuńczyka z zalewy. 2. Pokrój ogórek, pomidor i cebulę. 3. W misce wymieszaj warzywa z tuńczykiem. 4. Skrop sałatkę oliwą z oliwek i dopraw solą oraz pieprzem przed podaniem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 11,
                    Name = "Naleśniki z dżemem",
                    Category = "Śniadanie",
                    Ingredients = "1 szklanka mąki, 1 szklanka mleka, 1 jajko, szczypta soli, dżem do smarowania",
                    Instructions = "1. W misce wymieszaj mąkę, mleko, jajko i sól, aż powstanie gładkie ciasto. 2. Rozgrzej patelnię i smaż naleśniki na złoty kolor z obu stron. 3. Podawaj z ulubionym dżemem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 12,
                    Name = "Gulasz z indyka",
                    Category = "Obiad",
                    Ingredients = "500g mięsa z indyka, 2 cebule, 2 ząbki czosnku, 2 marchewki, 1 papryka, 400ml bulionu, sól i pieprz do smaku",
                    Instructions = "1. Pokrój mięso z indyka na kawałki i obsmaż na patelni. 2. Dodaj pokrojoną cebulę i czosnek, smaż aż będą miękkie. 3. Dodaj pokrojone marchewki i paprykę, smaż przez kilka minut. 4. Wlej bulion, dopraw solą i pieprzem, a następnie gotuj na małym ogniu przez około 1-1.5 godziny, aż mięso będzie miękkie.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 13,
                    Name = "Zupa ogórkowa",
                    Category = "Obiad",
                    Ingredients = "500g ogórków kiszonych, 1 cebula, 2 ząbki czosnku, 500ml bulionu, sól i pieprz do smaku",
                    Instructions = "1. Pokrój cebulę i czosnek, a następnie podsmaż je w garnku. 2. Dodaj pokrojone ogórki kiszone i smaż przez kilka minut. 3. Wlej bulion, dopraw solą i pieprzem, a następnie gotuj na małym ogniu przez około 20-30 minut. 4. Zblenduj zupę na gładką konsystencję przed podaniem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 14,
                    Name = "Sałatka z kurczakiem",
                    Category = "Kolacja",
                    Ingredients = "150g kurczaka, 1 ogórek, 1 pomidor, 1/2 cebuli, oliwa z oliwek, sól i pieprz do smaku",
                    Instructions = "1. Ugrilluj kurczaka i pokrój go na kawałki. 2. Pokrój ogórek, pomidor i cebulę. 3. W misce wymieszaj warzywa z kurczakiem. 4. Skrop sałatkę oliwą z oliwek i dopraw solą oraz pieprzem przed podaniem.",
                    IsUserAdded = false,
                    IsFavorite = false
                },
                new Recipe
                {
                    Id = 15,
                    Name = "Pasta z awokado",
                    Category = "Kolacja",
                    Ingredients = "1 dojrzałe awokado, 1 ząbek czosnku, sok z 1 limonki, sól i pieprz do smaku",
                    Instructions = "1. Przekrój awokado na pół, usuń pestkę i wydrąż miąższ. 2. W misce rozgnieć miąższ awokado widelcem. 3. Dodaj przeciśnięty przez praskę czosnek, sok z limonki, sól i pieprz. 4. Dokładnie wymieszaj i podawaj jako dip lub smarowidło.",
                    IsUserAdded = false,
                    IsFavorite = false
                }
            );
        }
    }
}