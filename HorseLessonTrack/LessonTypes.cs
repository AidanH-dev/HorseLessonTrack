using System;
using System.Collections.Generic;

namespace HorseLessonTrack
{
    public class FlatworkLesson : Lesson
    {
        public FlatworkLesson(DateTime date, double hours, Horse horse, List<string> skills, string notes)
            : base(date, hours, horse, skills, notes)
        {
        }

        public override string LessonType
        {
            get { return "Flatwork"; }
        }

        public override string GetDescription()
        {
            return Date.ToShortDateString() + " - Flatwork on " + Horse.Name +
                   ", " + Hours + " hr (" + FormatSkills() + ")";
        }
    }

    public class JumpingLesson : Lesson
    {
        private double jumpHeight;

        public JumpingLesson(DateTime date, double hours, Horse horse, List<string> skills, string notes, double jumpHeight)
            : base(date, hours, horse, skills, notes)
        {
            JumpHeight = jumpHeight;
        }

        public double JumpHeight
        {
            get { return jumpHeight; }
            set
            {
                if (value < 0 || value > 5)
                {
                    throw new ArgumentException("Jump height must be between 0 and 5 feet.");
                }
                jumpHeight = value;
            }
        }

        public override string LessonType
        {
            get { return "Jumping"; }
        }

        public override string GetDescription()
        {
            return Date.ToShortDateString() + " - Jumping on " + Horse.Name +
                   ", " + JumpHeight + " ft, " + Hours + " hr (" + FormatSkills() + ")";
        }
    }

    public class TrailRide : Lesson
    {
        private string trailName;
        private double distance;

        public TrailRide(DateTime date, double hours, Horse horse, List<string> skills, string notes, string trailName, double distance)
            : base(date, hours, horse, skills, notes)
        {
            TrailName = trailName;
            Distance = distance;
        }

        public string TrailName
        {
            get { return trailName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    trailName = "Unnamed trail";
                }
                else
                {
                    trailName = value.Trim();
                }
            }
        }

        public double Distance
        {
            get { return distance; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Distance can't be negative.");
                }
                distance = value;
            }
        }

        public override string LessonType
        {
            get { return "Trail Ride"; }
        }

        public override string GetDescription()
        {
            return Date.ToShortDateString() + " - Trail Ride on " + Horse.Name +
                   ", " + TrailName + " " + Distance + " mi, " + Hours + " hr";
        }
    }
}
