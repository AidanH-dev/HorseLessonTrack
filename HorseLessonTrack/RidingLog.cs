using System;
using System.Collections.Generic;

namespace HorseLessonTrack
{
    public class RidingLog
    {
        private Rider rider;
        private List<Horse> horses = new List<Horse>();

        public RidingLog(string riderName)
        {
            rider = new Rider(riderName);
        }

        public Rider Rider
        {
            get { return rider; }
        }

        public IReadOnlyList<Horse> Horses
        {
            get { return horses; }
        }

        public void AddHorse(Horse horse)
        {
            if (FindHorse(horse.Name) != null)
            {
                throw new ArgumentException("You already have a horse named " + horse.Name + ".");
            }
            horses.Add(horse);
        }

        public void LogLesson(Lesson lesson)
        {
            rider.AddLesson(lesson);
        }

        public List<Lesson> GetLessonsByHorse(Horse horse)
        {
            List<Lesson> results = new List<Lesson>();
            foreach (Lesson lesson in rider.Lessons)
            {
                if (lesson.Horse == horse)
                {
                    results.Add(lesson);
                }
            }
            return results;
        }

        public List<Lesson> GetLessonsByType(string lessonType)
        {
            List<Lesson> results = new List<Lesson>();
            foreach (Lesson lesson in rider.Lessons)
            {
                if (lesson.LessonType == lessonType)
                {
                    results.Add(lesson);
                }
            }
            return results;
        }

        public Horse GetFavoriteHorse()
        {
            Horse favorite = null;
            int mostLessons = 0;

            foreach (Horse horse in horses)
            {
                int count = GetLessonsByHorse(horse).Count;
                if (count > mostLessons)
                {
                    mostLessons = count;
                    favorite = horse;
                }
            }
            return favorite;
        }

        public Dictionary<string, int> GetSkillCounts()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach (Lesson lesson in rider.Lessons)
            {
                foreach (string skill in lesson.Skills)
                {
                    string key = skill.ToLower();
                    if (counts.ContainsKey(key))
                    {
                        counts[key]++;
                    }
                    else
                    {
                        counts[key] = 1;
                    }
                }
            }
            return counts;
        }

        private Horse FindHorse(string name)
        {
            foreach (Horse horse in horses)
            {
                if (horse.Name.ToLower() == name.Trim().ToLower())
                {
                    return horse;
                }
            }
            return null;
        }
    }
}
