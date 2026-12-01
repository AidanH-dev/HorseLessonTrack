using System;

namespace HorseLessonTrack
{
    public class Horse
    {
        private string name;
        private string breed;
        private int age;

        public Horse(string name, string breed, int age)
        {
            Name = name;
            Breed = breed;
            Age = age;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Horse name can't be empty.");
                }
                name = value.Trim();
            }
        }

        public string Breed
        {
            get { return breed; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    breed = "Unknown";
                }
                else
                {
                    breed = value.Trim();
                }
            }
        }

        // horse has to be a reasonable age.
        public int Age
        {
            get { return age; }
            set
            {
                if (value < 2 || value > 40)
                {
                    throw new ArgumentException("Horse age must be between 2 and 40.");
                }
                age = value;
            }
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
