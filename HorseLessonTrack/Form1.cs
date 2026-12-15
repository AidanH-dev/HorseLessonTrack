using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HorseLessonTrack
{
    public partial class Form1 : Form
    {
        private RidingLog log;

        public Form1()
        {
            InitializeComponent();

            try
            {
                log = DataStorage.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't load your saved data, so starting with an empty log.\n\n" + ex.Message,
                    "Load problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                log = new RidingLog("Me");
            }

            cboLessonType.Items.AddRange(new string[] { "Flatwork", "Jumping", "Trail Ride" });
            cboLessonType.SelectedIndex = 0;

            cboFilterType.Items.AddRange(new string[] { "All Types", "Flatwork", "Jumping", "Trail Ride" });
            cboFilterType.SelectedIndex = 0;

            btnAddHorse.Click += btnAddHorse_Click;
            btnAddLesson.Click += btnAddLesson_Click;
            cboLessonType.SelectedIndexChanged += cboLessonType_SelectedIndexChanged;
            cboFilterHorse.SelectedIndexChanged += Filter_Changed;
            cboFilterType.SelectedIndexChanged += Filter_Changed;

            UpdateExtraFields();
            RefreshHorseLists();
            RefreshDisplay();
        }

        private void btnAddHorse_Click(object sender, EventArgs e)
        {
            try
            {
                Horse horse = new Horse(txtHorseName.Text, txtBreed.Text, (int)numAge.Value);
                log.AddHorse(horse);
                SaveData();

                txtHorseName.Clear();
                txtBreed.Clear();
                numAge.Value = 0;

                RefreshHorseLists();
                cboHorse.SelectedItem = horse; 
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Can't add horse", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddLesson_Click(object sender, EventArgs e)
        {
            try
            {
                Horse horse = cboHorse.SelectedItem as Horse;
                DateTime date = dtpDate.Value;
                double hours = (double)numHours.Value;
                List<string> skills = ParseSkills(txtSkills.Text);
                string notes = txtNotes.Text;
                string type = cboLessonType.SelectedItem.ToString();

                Lesson lesson;
                if (type == "Jumping")
                {
                    lesson = new JumpingLesson(date, hours, horse, skills, notes, (double)numJumpHeight.Value);
                }
                else if (type == "Trail Ride")
                {
                    lesson = new TrailRide(date, hours, horse, skills, notes, txtTrailName.Text, (double)numDistance.Value);
                }
                else
                {
                    lesson = new FlatworkLesson(date, hours, horse, skills, notes);
                }

                log.LogLesson(lesson);
                SaveData();

                txtSkills.Clear();
                txtNotes.Clear();
                txtTrailName.Clear();

                RefreshDisplay();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Can't add lesson", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cboLessonType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateExtraFields();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            RefreshDisplay();
        }

        private void SaveData()
        {
            try
            {
                DataStorage.Save(log);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't save your data.\n\n" + ex.Message,
                    "Save problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateExtraFields()
        {
            string type = cboLessonType.SelectedItem.ToString();
            bool isJumping = type == "Jumping";
            bool isTrail = type == "Trail Ride";

            lblJumpHeight.Visible = isJumping;
            numJumpHeight.Visible = isJumping;

            lblTrailName.Visible = isTrail;
            txtTrailName.Visible = isTrail;
            lblDistance.Visible = isTrail;
            numDistance.Visible = isTrail;
        }

        private List<string> ParseSkills(string text)
        {
            List<string> skills = new List<string>();
            foreach (string part in text.Split(','))
            {
                string skill = part.Trim();
                if (skill != "")
                {
                    skills.Add(skill);
                }
            }
            return skills;
        }

        private void RefreshHorseLists()
        {
            object oldFilter = cboFilterHorse.SelectedItem;

            cboHorse.Items.Clear();
            cboFilterHorse.Items.Clear();
            cboFilterHorse.Items.Add("All Horses");

            foreach (Horse horse in log.Horses)
            {
                cboHorse.Items.Add(horse);
                cboFilterHorse.Items.Add(horse);
            }

            if (oldFilter != null && cboFilterHorse.Items.Contains(oldFilter))
            {
                cboFilterHorse.SelectedItem = oldFilter;
            }
            else
            {
                cboFilterHorse.SelectedIndex = 0;
            }
        }

        private void RefreshDisplay()
        {
            List<Lesson> lessons;
            Horse filterHorse = cboFilterHorse.SelectedItem as Horse;
            if (filterHorse != null)
            {
                lessons = log.GetLessonsByHorse(filterHorse);
            }
            else
            {
                lessons = new List<Lesson>(log.Rider.Lessons);
            }

            string filterType = cboFilterType.SelectedItem.ToString();
            if (filterType != "All Types")
            {
                List<Lesson> matching = new List<Lesson>();
                foreach (Lesson lesson in lessons)
                {
                    if (lesson.LessonType == filterType)
                    {
                        matching.Add(lesson);
                    }
                }
                lessons = matching;
            }

            lessons.Sort((a, b) => b.Date.CompareTo(a.Date));

            lstLessons.Items.Clear();
            foreach (Lesson lesson in lessons)
            {
                lstLessons.Items.Add(lesson);
            }
            if (lessons.Count == 0)
            {
                lstLessons.Items.Add("No lessons to show yet.");
            }

            UpdateStats();
        }


        private void UpdateStats()
        {
            lblTotalHours.Text = "Total Hours: " + log.Rider.TotalHours;
            lblLevel.Text = "Experience Level: " + log.Rider.ExperienceLevel;

            Horse favorite = log.GetFavoriteHorse();
            if (favorite == null)
            {
                lblFavoriteHorse.Text = "Favorite Horse: none yet";
            }
            else
            {
                int rides = log.GetLessonsByHorse(favorite).Count;
                lblFavoriteHorse.Text = "Favorite Horse: " + favorite.Name + " (" + rides + " rides)";
            }

            string topSkill = "none yet";
            int topCount = 0;
            foreach (KeyValuePair<string, int> pair in log.GetSkillCounts())
            {
                if (pair.Value > topCount)
                {
                    topSkill = pair.Key;
                    topCount = pair.Value;
                }
            }
            if (topCount > 0)
            {
                topSkill = topSkill + " (" + topCount + ")";
            }
            lblTopSkill.Text = "Most Practiced Skill: " + topSkill;
        }
    }
}
