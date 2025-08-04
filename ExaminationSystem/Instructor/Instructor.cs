using ExaminationSystem.Subject;

namespace ExaminationSystem.Instructor
{
    internal class Instructorr
    {
        #region Attributes or Properties
        public int Id;
        public string Name;
        public Subjectt[]? Subjects;
        #endregion

        #region Constructors
        public Instructorr(int id, string name)
        {
            Id = id;
            Name = name;
        }
        #endregion

        #region Methods
        public void SetSubjects(Subjectt[] subjectArray)
        {
            Subjects = subjectArray;
        } 
        #endregion

    }
}
