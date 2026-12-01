using System;
using System.Collections.Generic;

namespace HorseLessonTrack
{
    public class Rider
    {
        private string name;
        private List<Lesson> lessons = new List<Lesson>();

        public Rider(string name)
        {
            Name = name;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    name = "Rider";
                }
                else
                {
                    name = value.Trim();
                }
            }
        }

        public IReadOnlyList<Lesson> Lessons
        {
            get { return lessons; }
        }

        public double TotalHours
        {
            get
            {
                double total = 0;
                foreach (Lesson lesson in lessons)
                {
                    total += lesson.Hours;
                }
                return total;
            }
        }

        public string ExperienceLevel
        {
            get
            {
                double hours = TotalHours;
                if (hours < 25)
                {
                    return "Beginner";
                }
                else if (hours < 100)
                {
                    return "Intermediate";
                }
                else
                {
                    return "Advanced";
                }
            }
        }

        public void AddLesson(Lesson lesson)
        {
            if (lesson == null)
            {
                throw new ArgumentException("Lesson can't be empty.");
            }
            lessons.Add(lesson);
        }
    }
}
