using System;
using System.Collections.Generic;

namespace HorseLessonTrack
{
    public abstract class Lesson
    {
        private DateTime date;
        private double hours;
        private Horse horse;
        private List<string> skills;
        private string notes;

        protected Lesson(DateTime date, double hours, Horse horse, List<string> skills, string notes)
        {
            Date = date;
            Hours = hours;
            Horse = horse;
            this.skills = skills ?? new List<string>();
            Notes = notes;
        }

        public DateTime Date
        {
            get { return date; }
            set
            {
                if (value.Date > DateTime.Today)
                {
                    throw new ArgumentException("Lesson date can't be in the future.");
                }
                date = value.Date;
            }
        }

        public double Hours
        {
            get { return hours; }
            set
            {
                if (value <= 0 || value > 8)
                {
                    throw new ArgumentException("Lesson hours must be more than 0 and no more than 8.");
                }
                hours = value;
            }
        }

        public Horse Horse
        {
            get { return horse; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Please pick a horse for the lesson.");
                }
                horse = value;
            }
        }

        public IReadOnlyList<string> Skills
        {
            get { return skills; }
        }

        public string Notes
        {
            get { return notes; }
            set { notes = value ?? ""; }
        }

        public abstract string LessonType { get; }

        public abstract string GetDescription();

        protected string FormatSkills()
        {
            if (skills.Count == 0)
            {
                return "no skills listed";
            }
            return string.Join(", ", skills);
        }

        public override string ToString()
        {
            return GetDescription();
        }
    }
}
