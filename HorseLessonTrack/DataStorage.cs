using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace HorseLessonTrack
{
    public static class DataStorage
    {
        private static readonly string filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "RidingLogData.json");

        public static string FilePath
        {
            get { return filePath; }
        }

        public class SavedHorse
        {
            public string Name { get; set; } = "";
            public string Breed { get; set; } = "";
            public int Age { get; set; }
        }

        public class SavedLesson
        {
            public string Type { get; set; } = "";
            public DateTime Date { get; set; }
            public double Hours { get; set; }
            public string HorseName { get; set; } = "";
            public List<string> Skills { get; set; } = new List<string>();
            public string Notes { get; set; } = "";

            public double JumpHeight { get; set; }
            public string TrailName { get; set; } = "";
            public double Distance { get; set; }
        }

        public class SavedData
        {
            public string RiderName { get; set; } = "Me";
            public List<SavedHorse> Horses { get; set; } = new List<SavedHorse>();
            public List<SavedLesson> Lessons { get; set; } = new List<SavedLesson>();
        }

        public static void Save(RidingLog log)
        {
            SavedData data = new SavedData();
            data.RiderName = log.Rider.Name;

            foreach (Horse horse in log.Horses)
            {
                SavedHorse savedHorse = new SavedHorse();
                savedHorse.Name = horse.Name;
                savedHorse.Breed = horse.Breed;
                savedHorse.Age = horse.Age;
                data.Horses.Add(savedHorse);
            }

            foreach (Lesson lesson in log.Rider.Lessons)
            {
                SavedLesson savedLesson = new SavedLesson();
                savedLesson.Type = lesson.LessonType;
                savedLesson.Date = lesson.Date;
                savedLesson.Hours = lesson.Hours;
                savedLesson.HorseName = lesson.Horse.Name;
                savedLesson.Skills = new List<string>(lesson.Skills);
                savedLesson.Notes = lesson.Notes;

                if (lesson is JumpingLesson jumping)
                {
                    savedLesson.JumpHeight = jumping.JumpHeight;
                }
                else if (lesson is TrailRide trail)
                {
                    savedLesson.TrailName = trail.TrailName;
                    savedLesson.Distance = trail.Distance;
                }

                data.Lessons.Add(savedLesson);
            }

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true; 
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json);
        }

        public static RidingLog Load()
        {
            if (!File.Exists(filePath))
            {
                return new RidingLog("Me");
            }

            string json = File.ReadAllText(filePath);
            SavedData? data = JsonSerializer.Deserialize<SavedData>(json);
            if (data == null)
            {
                return new RidingLog("Me");
            }

            RidingLog log = new RidingLog(data.RiderName);

            Dictionary<string, Horse> horsesByName = new Dictionary<string, Horse>();
            foreach (SavedHorse savedHorse in data.Horses)
            {
                Horse horse = new Horse(savedHorse.Name, savedHorse.Breed, savedHorse.Age);
                log.AddHorse(horse);
                horsesByName[horse.Name] = horse;
            }

            foreach (SavedLesson saved in data.Lessons)
            {
                if (!horsesByName.ContainsKey(saved.HorseName))
                {
                    continue; 
                }
                Horse horse = horsesByName[saved.HorseName];

                Lesson lesson;
                if (saved.Type == "Jumping")
                {
                    lesson = new JumpingLesson(saved.Date, saved.Hours, horse, saved.Skills, saved.Notes, saved.JumpHeight);
                }
                else if (saved.Type == "Trail Ride")
                {
                    lesson = new TrailRide(saved.Date, saved.Hours, horse, saved.Skills, saved.Notes, saved.TrailName, saved.Distance);
                }
                else
                {
                    lesson = new FlatworkLesson(saved.Date, saved.Hours, horse, saved.Skills, saved.Notes);
                }

                log.LogLesson(lesson);
            }

            return log;
        }
    }
}
