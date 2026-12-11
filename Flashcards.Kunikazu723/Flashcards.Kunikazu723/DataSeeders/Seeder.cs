using Flashcards.Kunikazu723.DAOs;
using Flashcards.Kunikazu723.Models;
using System.Diagnostics;
using System.Security.Cryptography;

namespace Flashcards.Kunikazu723.DataSeeders
{
    public class Seeder
    {
        private readonly StacksDao _stacksDao;
        private readonly FlashcardsDao _flashcardsDao;
        private readonly StudySessionsDao _studySessionsDao;
        public Seeder(StacksDao stacksDao, FlashcardsDao flashcardsDao, StudySessionsDao studySessionDao)
        {
            _stacksDao = stacksDao;
            _flashcardsDao = flashcardsDao;
            _studySessionsDao = studySessionDao;
        }
        private IReadOnlyDictionary<string, (string Front, string Back)[]> stacksWithFlashcards = new Dictionary<string, (string Front, string Back)[]>()
        {
            ["Physics Formulas"] = [("F = ?", "m * a"), ("P (pressure) = ?", "F / A"), ("V (volt) = ?", "I * R"), ("Velocity = ?", "dS/dt"), ("Acceleration = ?", "dV/dt"),],
            ["SQL Commands"] =
            [
                ("Read rows from a table", "SELECT"),
                ("Filter rows by a condition", "WHERE"),
                ("Add a new row", "INSERT INTO"),
                ("Change existing rows", "UPDATE"),
                ("Remove rows", "DELETE"),
                ("Combine rows from two tables", "JOIN"),
            ],

            ["Network Ports"] =
            [
                ("HTTP", "80"),
                ("HTTPS", "443"),
                ("SSH", "22"),
                ("FTP", "21"),
                ("DNS", "53"),
                ("SMTP", "25"),
            ],

            ["Binary and Hex"] =
            [
                ("1010 (binary) in decimal", "10"),
                ("15 (decimal) in binary", "1111"),
                ("8 (decimal) in binary", "1000"),
                ("0xFF in decimal", "255"),
                ("16 (decimal) in hex", "0x10"),
            ],

            ["Derivatives"] =
            [
                ("d/dx of x^n", "n * x^(n-1)"),
                ("d/dx of sin(x)", "cos(x)"),
                ("d/dx of cos(x)", "-sin(x)"),
                ("d/dx of e^x", "e^x"),
                ("d/dx of ln(x)", "1/x"),
            ],
        };

        public void SeedIfEmpty(bool doSeedDatabase)
        {
            if (!doSeedDatabase || _stacksDao.GetStackCount() > 0)
                return;
            
            List<string> stackNames = stacksWithFlashcards.Keys.ToList();
            foreach (string stackName in stackNames)
            {
                int insertedStackId = _stacksDao.InsertItem(new Stack { Name = stackName });
                var flashcardsToInsert = GenerateFlashcards(insertedStackId, stackName);
                int flashcardsRowsAffected = _flashcardsDao.InsertMany(flashcardsToInsert);
            }

            var studySessionsToInsert = GenerateStudySessions();
            _studySessionsDao .InsertMany(studySessionsToInsert);
            return;
        }

        private List<StudySession> GenerateStudySessions()
        {
            var stacks = _stacksDao.GetAllItems();
            var startDate = new DateTime(2023, 12, 01);
            var rng = new Random();
            var studySessions = new List<StudySession>();
            for (int i = 0; i < 100; i++)
            {
                var nextDate = startDate.AddDays(rng.Next(30));
                if (nextDate.Year > 2026)
                {
                    nextDate = nextDate.AddYears(2026 - nextDate.Year);
                }
                var studySession = new StudySession()
                {
                    Score = rng.Next(101),
                    StackId = stacks[rng.Next(stacks.Count)].Id,
                    CreatedAt = nextDate,
                };
                startDate = nextDate;

                studySessions.Add(studySession);
            }
            return studySessions;
        }

        private List<Flashcard> GenerateFlashcards(int insertedStackId, string stackName)
        {
            List<Flashcard> flashcardsToInsert = [];
            foreach ((string FlashcardFront, string FlashcardBack) in stacksWithFlashcards[stackName])
            {
                flashcardsToInsert.Add(new Flashcard
                {
                    Front = FlashcardFront,
                    Back = FlashcardBack,
                    StackId = insertedStackId
                });
            }
            return flashcardsToInsert;
        }
    }
}
