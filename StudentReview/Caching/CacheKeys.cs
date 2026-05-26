namespace StudentReview.Caching
{
    public static class CacheKeys
    {
        public const string Prefix = "SR_";
        public const string Dashboard = "dashboard_data";
        public const string ClassesList = "classes_list";
        public const string TermsList = "terms_list";
        public const string SubjectsList = "subjects_list";
        public const string StudentsList = "students_list";

        public const string ClassesPagePrefix = "classes_page_";
        public const string StudentsPagePrefix = "students_page_";
        public const string SubjectsPagePrefix = "subjects_page_";
        public const string TermsPagePrefix = "terms_page_";
        public const string ResultsPagePrefix = "results_page_";

        public const string ClassPrefix = "class_";
        public const string StudentPrefix = "student_";
        public const string SubjectPrefix = "subject_";
        public const string TermPrefix = "term_";
        public const string ResultPrefix = "result_";

        public static string Student(Guid id) => $"{StudentPrefix}{id}";
        public static string Subject(Guid id) => $"{SubjectPrefix}{id}";
        public static string Class(Guid id) => $"{ClassPrefix}{id}";
        public static string Term(Guid id) => $"{TermPrefix}{id}";
        public static string Result(Guid id) => $"{ResultPrefix}{id}";
    }
}