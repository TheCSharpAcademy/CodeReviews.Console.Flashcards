using Flashcards.Kunikazu723;
using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.DataSeeders;
using Flashcards.Kunikazu723.UserInterface;
using Flashcards.Kunikazu723.UserInterface.SubMenus;
using Flashcards.Kunikazu723.UserInterface.SubMenus.Selectors;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

string connectionString = config.GetConnectionString("DefaultConnection") 
    ?? throw new ArgumentException("Connection string is null");

var tableBuilder = new TableBuilder(connectionString);
tableBuilder.CreateTables();

var stacksDao = new StacksDao(connectionString);
var flashcardsDao = new FlashcardsDao(connectionString);
var studySessionsDao = new StudySessionsDao(connectionString);
var reportsDao = new ReportsDao(connectionString);

var databaseSeeder = new Seeder(stacksDao, flashcardsDao, studySessionsDao);

databaseSeeder.SeedIfEmpty(config["SeedDatabase"]?.ToLower() == "true");

var stackSelector = new StackSelector(stacksDao);

var reportsMenu = new ReportsMenu(reportsDao);
var stacksMenu = new StacksMenu(stacksDao);
var flashcardsMenu = new FlashcardsMenu(flashcardsDao, stackSelector);
var studyMenu = new StudyMenu(studySessionsDao, stackSelector, flashcardsDao, reportsMenu);

var mainMenu = new MainMenu(stacksMenu, flashcardsMenu, studyMenu);
mainMenu.Run();